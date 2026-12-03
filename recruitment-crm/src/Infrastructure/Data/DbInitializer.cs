using Microsoft.EntityFrameworkCore;
using RecruitmentCrm.Application.Common;
using RecruitmentCrm.Domain.Entities;
using RecruitmentCrm.Domain.Enums;
using JobApplication = RecruitmentCrm.Domain.Entities.Application;

namespace RecruitmentCrm.Infrastructure.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(ApplicationDbContext context, IPasswordHasher passwordHasher)
    {
        await context.Database.EnsureCreatedAsync();

        try
        {
            if (!context.Database.IsSqlite())
            {
                await context.Database.ExecuteSqlRawAsync(@"
                IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Users') AND name = 'ClientId')
                BEGIN
                    ALTER TABLE [Users] ADD [ClientId] uniqueidentifier NULL;
                END
                IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Users') AND name = 'CandidateId')
                BEGIN
                    ALTER TABLE [Users] ADD [CandidateId] uniqueidentifier NULL;
                END

                -- Phase 1: Jobs Multi-opening & Loop limit columns
                IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Jobs') AND name = 'RejectionCount')
                BEGIN
                    ALTER TABLE [Jobs] ADD [RejectionCount] int NOT NULL DEFAULT 0;
                END
                IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Jobs') AND name = 'RequiresRequirementReview')
                BEGIN
                    ALTER TABLE [Jobs] ADD [RequiresRequirementReview] bit NOT NULL DEFAULT 0;
                END

                -- Phase 1: Offers MaxRevisionLimit
                IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Offers') AND name = 'MaxRevisionLimit')
                BEGIN
                    ALTER TABLE [Offers] ADD [MaxRevisionLimit] int NOT NULL DEFAULT 3;
                END

                -- Phase 1: Placements Guarantee & Invoicing columns
                IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Placements') AND name = 'GuaranteeStatus')
                BEGIN
                    ALTER TABLE [Placements] ADD [GuaranteeStatus] int NOT NULL DEFAULT 1;
                END
                IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Placements') AND name = 'InvoiceStatus')
                BEGIN
                    ALTER TABLE [Placements] ADD [InvoiceStatus] int NOT NULL DEFAULT 1;
                END
                IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Placements') AND name = 'CandidateLeftDateUtc')
                BEGIN
                    ALTER TABLE [Placements] ADD [CandidateLeftDateUtc] datetime2 NULL;
                END
                IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Placements') AND name = 'CandidateExitReason')
                BEGIN
                    ALTER TABLE [Placements] ADD [CandidateExitReason] nvarchar(max) NULL;
                END
                IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Placements') AND name = 'ReplacementJobId')
                BEGIN
                    ALTER TABLE [Placements] ADD [ReplacementJobId] uniqueidentifier NULL;
                END

                -- Phase 1: GuaranteeClaims table
                IF OBJECT_ID('GuaranteeClaims', 'U') IS NULL
                BEGIN
                    CREATE TABLE [GuaranteeClaims] (
                        [Id] uniqueidentifier NOT NULL PRIMARY KEY,
                        [OrganizationId] uniqueidentifier NOT NULL,
                        [PlacementId] uniqueidentifier NOT NULL,
                        [ClaimType] int NOT NULL DEFAULT 1,
                        [ClaimStatus] nvarchar(50) NOT NULL DEFAULT 'Initiated',
                        [OriginalJoiningDateUtc] datetime2 NOT NULL,
                        [ExitDateUtc] datetime2 NOT NULL,
                        [DaysEmployed] int NOT NULL,
                        [CreditNoteAmount] decimal(18,2) NULL,
                        [ReplacementJobId] uniqueidentifier NULL,
                        [ReplacementApplicationId] uniqueidentifier NULL,
                        [ResolutionNotes] nvarchar(max) NULL,
                        [IsDeleted] bit NOT NULL DEFAULT 0,
                        [CreatedAtUtc] datetime2 NOT NULL DEFAULT GETUTCDATE(),
                        [UpdatedAtUtc] datetime2 NULL,
                        [DeletedAtUtc] datetime2 NULL,
                        CONSTRAINT [FK_GuaranteeClaims_Placements] FOREIGN KEY ([PlacementId]) REFERENCES [Placements]([Id])
                    );
                END
                ELSE
                BEGIN
                    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('GuaranteeClaims') AND name = 'UpdatedAtUtc')
                    BEGIN
                        ALTER TABLE [GuaranteeClaims] ADD [UpdatedAtUtc] datetime2 NULL;
                    END
                    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('GuaranteeClaims') AND name = 'DeletedAtUtc')
                    BEGIN
                        ALTER TABLE [GuaranteeClaims] ADD [DeletedAtUtc] datetime2 NULL;
                    END
                END

                -- Phase 2: Applications DPDP Consent, Screening, SLA & View Tracking
                IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Applications') AND name = 'ConsentGranted')
                BEGIN
                    ALTER TABLE [Applications] ADD [ConsentGranted] bit NOT NULL DEFAULT 0;
                END
                IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Applications') AND name = 'ConsentGrantedAtUtc')
                BEGIN
                    ALTER TABLE [Applications] ADD [ConsentGrantedAtUtc] datetime2 NULL;
                END
                IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Applications') AND name = 'ConsentIpAddress')
                BEGIN
                    ALTER TABLE [Applications] ADD [ConsentIpAddress] nvarchar(64) NULL;
                END
                IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Applications') AND name = 'ConsentChannel')
                BEGIN
                    ALTER TABLE [Applications] ADD [ConsentChannel] nvarchar(50) NULL;
                END
                IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Applications') AND name = 'TelephonicScreeningPassed')
                BEGIN
                    ALTER TABLE [Applications] ADD [TelephonicScreeningPassed] bit NULL;
                END
                IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Applications') AND name = 'TelephonicScreeningNotes')
                BEGIN
                    ALTER TABLE [Applications] ADD [TelephonicScreeningNotes] nvarchar(max) NULL;
                END
                IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Applications') AND name = 'TelephonicScreenedAtUtc')
                BEGIN
                    ALTER TABLE [Applications] ADD [TelephonicScreenedAtUtc] datetime2 NULL;
                END
                IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Applications') AND name = 'ClientSubmissionDateUtc')
                BEGIN
                    ALTER TABLE [Applications] ADD [ClientSubmissionDateUtc] datetime2 NULL;
                END
                IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Applications') AND name = 'LastClientActivityDateUtc')
                BEGIN
                    ALTER TABLE [Applications] ADD [LastClientActivityDateUtc] datetime2 NULL;
                END
                IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Applications') AND name = 'SlaStatus')
                BEGIN
                    ALTER TABLE [Applications] ADD [SlaStatus] int NOT NULL DEFAULT 1;
                END
                IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Applications') AND name = 'ProfileViewCount')
                BEGIN
                    ALTER TABLE [Applications] ADD [ProfileViewCount] int NOT NULL DEFAULT 0;
                END

                -- Phase 2: Offers Admin Approval Workflow
                IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Offers') AND name = 'RequiresAdminApproval')
                BEGIN
                    ALTER TABLE [Offers] ADD [RequiresAdminApproval] bit NOT NULL DEFAULT 1;
                END
                IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Offers') AND name = 'IsAdminApproved')
                BEGIN
                    ALTER TABLE [Offers] ADD [IsAdminApproved] bit NOT NULL DEFAULT 0;
                END
                IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Offers') AND name = 'AdminApprovedByUserId')
                BEGIN
                    ALTER TABLE [Offers] ADD [AdminApprovedByUserId] uniqueidentifier NULL;
                END
                IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Offers') AND name = 'AdminApprovalDateUtc')
                BEGIN
                    ALTER TABLE [Offers] ADD [AdminApprovalDateUtc] datetime2 NULL;
                END
                IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Offers') AND name = 'AdminRejectionReason')
                BEGIN
                    ALTER TABLE [Offers] ADD [AdminRejectionReason] nvarchar(max) NULL;
                END

                -- Phase 2: Placements Invoice Due Date
                IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Placements') AND name = 'InvoiceDueDateUtc')
                BEGIN
                    ALTER TABLE [Placements] ADD [InvoiceDueDateUtc] datetime2 NULL;
                END

                -- Phase 2: ProfileViewLogs table
                IF OBJECT_ID('ProfileViewLogs', 'U') IS NULL
                BEGIN
                    CREATE TABLE [ProfileViewLogs] (
                        [Id] uniqueidentifier NOT NULL PRIMARY KEY,
                        [OrganizationId] uniqueidentifier NOT NULL,
                        [ApplicationId] uniqueidentifier NOT NULL,
                        [CandidateId] uniqueidentifier NOT NULL,
                        [ViewedByUserId] uniqueidentifier NOT NULL,
                        [ViewerRole] nvarchar(50) NOT NULL,
                        [ViewedAtUtc] datetime2 NOT NULL DEFAULT GETUTCDATE(),
                        [ViewerIpAddress] nvarchar(64) NOT NULL,
                        [WatermarkToken] nvarchar(128) NOT NULL,
                        [IsDeleted] bit NOT NULL DEFAULT 0,
                        [CreatedAtUtc] datetime2 NOT NULL DEFAULT GETUTCDATE(),
                        [UpdatedAtUtc] datetime2 NULL,
                        [DeletedAtUtc] datetime2 NULL,
                        CONSTRAINT [FK_ProfileViewLogs_Applications] FOREIGN KEY ([ApplicationId]) REFERENCES [Applications]([Id])
                    );
                END
            ");
            }
        }
        catch { /* Ignore if sqlite or column exists */ }

        var existingOrgs = await context.Organizations.IgnoreQueryFilters().ToListAsync();
        var existingUsers = await context.Users.IgnoreQueryFilters().ToListAsync();

        // 1. Organization 1: Apex Global Recruitment
        var org1Id = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var org = existingOrgs.FirstOrDefault(o => o.Id == org1Id);
        if (org == null)
        {
            org = new Organization
            {
                Id = org1Id,
                Name = "Apex Global Recruitment Ltd",
                Code = "APEX-GLOBAL",
                BaseCurrency = "USD",
                DefaultTimeZoneId = "Asia/Kolkata",
                IsActive = true
            };
            context.Organizations.Add(org);
            await context.SaveChangesAsync();
        }

        // 2. Organization 2: Vertex Search Partners (for Multi-Tenant Isolation verification)
        var org2Id = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var org2 = existingOrgs.FirstOrDefault(o => o.Id == org2Id);
        if (org2 == null)
        {
            org2 = new Organization
            {
                Id = org2Id,
                Name = "Vertex Search Partners Ltd",
                Code = "VERTEX-SEARCH",
                BaseCurrency = "USD",
                DefaultTimeZoneId = "America/New_York",
                IsActive = true
            };
            context.Organizations.Add(org2);
            await context.SaveChangesAsync();
        }

        // Master Data: Countries & Exchange Rates
        if (!await context.Countries.AnyAsync())
        {
            var countries = new List<Country>
            {
                new() { Code = "IN", Name = "India", DefaultCurrency = "INR", PhonePrefix = "+91" },
                new() { Code = "US", Name = "United States", DefaultCurrency = "USD", PhonePrefix = "+1" },
                new() { Code = "GB", Name = "United Kingdom", DefaultCurrency = "GBP", PhonePrefix = "+44" },
                new() { Code = "AE", Name = "United Arab Emirates", DefaultCurrency = "AED", PhonePrefix = "+971" }
            };
            context.Countries.AddRange(countries);

            var exchangeRates = new List<ExchangeRate>
            {
                new() { FromCurrency = "USD", ToCurrency = "INR", Rate = 83.50m },
                new() { FromCurrency = "GBP", ToCurrency = "INR", Rate = 106.20m },
                new() { FromCurrency = "AED", ToCurrency = "INR", Rate = 22.75m }
            };
            context.ExchangeRates.AddRange(exchangeRates);
            await context.SaveChangesAsync();
        }

        // Master Skills
        var skillNetCore = await context.Skills.FirstOrDefaultAsync(s => s.Name == ".NET Core");
        if (skillNetCore == null)
        {
            skillNetCore = new Skill { Id = Guid.NewGuid(), Name = ".NET Core", Category = "Backend" };
            var skillSql = new Skill { Id = Guid.NewGuid(), Name = "SQL Server", Category = "Database" };
            var skillAngular = new Skill { Id = Guid.NewGuid(), Name = "Angular", Category = "Frontend" };
            var skillTypeScript = new Skill { Id = Guid.NewGuid(), Name = "TypeScript", Category = "Frontend" };
            var skillAzure = new Skill { Id = Guid.NewGuid(), Name = "Azure", Category = "Cloud" };
            var skillDocker = new Skill { Id = Guid.NewGuid(), Name = "Docker", Category = "DevOps" };

            context.Skills.AddRange(skillNetCore, skillSql, skillAngular, skillTypeScript, skillAzure, skillDocker);

            var aliases = new List<SkillAlias>
            {
                new() { SkillId = skillNetCore.Id, Alias = "ASP.NET Core" },
                new() { SkillId = skillNetCore.Id, Alias = "dotnet core" },
                new() { SkillId = skillNetCore.Id, Alias = "C# .NET" },
                new() { SkillId = skillSql.Id, Alias = "MSSQL" },
                new() { SkillId = skillSql.Id, Alias = "T-SQL" },
                new() { SkillId = skillAngular.Id, Alias = "Angular 14+" },
                new() { SkillId = skillTypeScript.Id, Alias = "TS" }
            };
            context.SkillAliases.AddRange(aliases);
            await context.SaveChangesAsync();
        }

        var skillSqlRef = await context.Skills.FirstOrDefaultAsync(s => s.Name == "SQL Server");
        var skillAngularRef = await context.Skills.FirstOrDefaultAsync(s => s.Name == "Angular");
        var skillTsRef = await context.Skills.FirstOrDefaultAsync(s => s.Name == "TypeScript");
        var skillAzureRef = await context.Skills.FirstOrDefaultAsync(s => s.Name == "Azure");

        // Client & Contract for Org 1 (Apex Global)
        var clientTcs = await context.Clients.IgnoreQueryFilters().FirstOrDefaultAsync(c => c.OrganizationId == org1Id && c.Code == "TCS");
        if (clientTcs == null)
        {
            clientTcs = new Client
            {
                Id = Guid.NewGuid(),
                OrganizationId = org1Id,
                Name = "Tata Consultancy Services (TCS)",
                Code = "TCS",
                Industry = "Information Technology",
                CountryCode = "IN",
                City = "Pune",
                BillingAddress = "Sahyadri Park, Hinjawadi Phase 3, Pune",
                DefaultFeePercentage = 15.0m,
                DefaultPaymentTermsDays = 30,
                ReplacementGuaranteeDays = 90
            };
            context.Clients.Add(clientTcs);

            var clientContact = new ClientContact
            {
                Id = Guid.NewGuid(),
                OrganizationId = org1Id,
                ClientId = clientTcs.Id,
                FullName = "Sandeep Kulkarni",
                Email = "sandeep.k@tcs-partner.com",
                PhoneE164 = "+919822001122",
                Designation = "Talent Acquisition Director",
                IsPrimary = true
            };
            context.ClientContacts.Add(clientContact);

            var contract = new ClientContract
            {
                Id = Guid.NewGuid(),
                OrganizationId = org1Id,
                ClientId = clientTcs.Id,
                ContractNumber = "TCS-MSA-2026-088",
                FeePercentage = 15.0m,
                PaymentTermsDays = 30,
                ReplacementGuaranteeDays = 90,
                CurrencyCode = "INR",
                ValidFromUtc = DateTime.UtcNow.AddMonths(-6),
                ValidToUtc = DateTime.UtcNow.AddMonths(18),
                Status = "Active"
            };
            context.ClientContracts.Add(contract);
            await context.SaveChangesAsync();
        }

        // Client for Org 2 (Vertex Search)
        var clientInfosys = await context.Clients.IgnoreQueryFilters().FirstOrDefaultAsync(c => c.OrganizationId == org2Id && c.Code == "INFY");
        if (clientInfosys == null)
        {
            clientInfosys = new Client
            {
                Id = Guid.NewGuid(),
                OrganizationId = org2Id,
                Name = "Infosys Digital Solutions",
                Code = "INFY",
                Industry = "Cloud Transformation",
                CountryCode = "US",
                City = "New York",
                BillingAddress = "Rockefeller Plaza, New York, NY",
                DefaultFeePercentage = 20.0m,
                DefaultPaymentTermsDays = 45,
                ReplacementGuaranteeDays = 90
            };
            context.Clients.Add(clientInfosys);
            await context.SaveChangesAsync();
        }

        // Candidates for Org 1
        var rahul = await context.Candidates.IgnoreQueryFilters().FirstOrDefaultAsync(c => c.OrganizationId == org1Id && c.Email == "rahul.verma@example.com");
        if (rahul == null)
        {
            rahul = new Candidate
            {
                Id = Guid.NewGuid(),
                OrganizationId = org1Id,
                FullName = "Rahul Verma",
                Email = "rahul.verma@example.com",
                NormalizedEmailHash = "rahul_verma_hash_1",
                PhoneE164 = "+919811002233",
                NormalizedPhoneHash = "rahul_phone_hash_1",
                TotalExperienceYears = 5.0m,
                CurrentLocationCity = "Pune",
                CurrentLocationCountry = "India",
                WillingToRelocate = false,
                CurrentCurrencyCode = "INR",
                CurrentSalary = 1400000.00m,
                ExpectedCurrencyCode = "INR",
                ExpectedSalary = 1800000.00m,
                ExpectedSalaryNormalized = 21556.00m,
                NoticePeriodDays = 60,
                Nationality = "Indian",
                VisaStatus = VisaStatus.Citizen,
                RequiresVisaSponsorship = false,
                RawResumeText = "Rahul Verma. 5 years experience in ASP.NET Core, SQL Server, Angular and TypeScript. Based in Pune.",
                Source = "LinkedIn",
                ConsentGiven = true,
                ConsentTimestampUtc = DateTime.UtcNow.AddDays(-10)
            };

            var amit = new Candidate
            {
                Id = Guid.NewGuid(),
                OrganizationId = org1Id,
                FullName = "Amit Patel",
                Email = "amit.patel@example.com",
                NormalizedEmailHash = "amit_patel_hash_2",
                PhoneE164 = "+919811002234",
                NormalizedPhoneHash = "amit_phone_hash_2",
                TotalExperienceYears = 6.0m,
                CurrentLocationCity = "Pune",
                CurrentLocationCountry = "India",
                WillingToRelocate = false,
                CurrentCurrencyCode = "INR",
                CurrentSalary = 2000000.00m,
                ExpectedCurrencyCode = "INR",
                ExpectedSalary = 2400000.00m,
                ExpectedSalaryNormalized = 28742.00m,
                NoticePeriodDays = 15,
                Nationality = "Indian",
                VisaStatus = VisaStatus.Citizen,
                RequiresVisaSponsorship = false,
                RawResumeText = "Amit Patel. 6 years experience in dotnet core, MSSQL, Angular and TypeScript. Immediate joiner in Pune.",
                Source = "Referral",
                ConsentGiven = true,
                ConsentTimestampUtc = DateTime.UtcNow.AddDays(-5)
            };

            var priya = new Candidate
            {
                Id = Guid.NewGuid(),
                OrganizationId = org1Id,
                FullName = "Priya Nair",
                Email = "priya.nair@example.com",
                NormalizedEmailHash = "priya_nair_hash_3",
                PhoneE164 = "+919811002235",
                NormalizedPhoneHash = "priya_phone_hash_3",
                TotalExperienceYears = 4.0m,
                CurrentLocationCity = "Pune",
                CurrentLocationCountry = "India",
                WillingToRelocate = false,
                CurrentCurrencyCode = "INR",
                CurrentSalary = 1600000.00m,
                ExpectedCurrencyCode = "INR",
                ExpectedSalary = 2100000.00m,
                ExpectedSalaryNormalized = 25149.00m,
                NoticePeriodDays = 45,
                Nationality = "Indian",
                VisaStatus = VisaStatus.Citizen,
                RequiresVisaSponsorship = false,
                RawResumeText = "Priya Nair. 4 years experience in .NET Core, SQL Server, Angular. Pune based.",
                Source = "Portal",
                ConsentGiven = true,
                ConsentTimestampUtc = DateTime.UtcNow.AddDays(-7)
            };

            context.Candidates.AddRange(rahul, amit, priya);

            if (skillNetCore != null && skillSqlRef != null && skillAngularRef != null && skillTsRef != null)
            {
                context.CandidateSkills.AddRange(
                    new CandidateSkill { OrganizationId = org1Id, CandidateId = rahul.Id, SkillId = skillNetCore.Id },
                    new CandidateSkill { OrganizationId = org1Id, CandidateId = rahul.Id, SkillId = skillSqlRef.Id },
                    new CandidateSkill { OrganizationId = org1Id, CandidateId = rahul.Id, SkillId = skillAngularRef.Id },
                    new CandidateSkill { OrganizationId = org1Id, CandidateId = rahul.Id, SkillId = skillTsRef.Id },
                    new CandidateSkill { OrganizationId = org1Id, CandidateId = amit.Id, SkillId = skillNetCore.Id },
                    new CandidateSkill { OrganizationId = org1Id, CandidateId = amit.Id, SkillId = skillSqlRef.Id },
                    new CandidateSkill { OrganizationId = org1Id, CandidateId = amit.Id, SkillId = skillAngularRef.Id },
                    new CandidateSkill { OrganizationId = org1Id, CandidateId = amit.Id, SkillId = skillTsRef.Id },
                    new CandidateSkill { OrganizationId = org1Id, CandidateId = priya.Id, SkillId = skillNetCore.Id },
                    new CandidateSkill { OrganizationId = org1Id, CandidateId = priya.Id, SkillId = skillSqlRef.Id },
                    new CandidateSkill { OrganizationId = org1Id, CandidateId = priya.Id, SkillId = skillAngularRef.Id }
                );
            }
            await context.SaveChangesAsync();
        }

        // Candidates for Org 2 (Vertex Search - Multi-Tenant Isolation proof)
        var candidateVikram = await context.Candidates.IgnoreQueryFilters().FirstOrDefaultAsync(c => c.OrganizationId == org2Id && c.Email == "vikram.cloud@vertex-talent.com");
        if (candidateVikram == null)
        {
            candidateVikram = new Candidate
            {
                Id = Guid.NewGuid(),
                OrganizationId = org2Id,
                FullName = "Vikram Singhania",
                Email = "vikram.cloud@vertex-talent.com",
                NormalizedEmailHash = "vikram_singhania_hash_1",
                PhoneE164 = "+12025550199",
                NormalizedPhoneHash = "vikram_phone_hash_1",
                TotalExperienceYears = 9.0m,
                CurrentLocationCity = "New York",
                CurrentLocationCountry = "US",
                WillingToRelocate = true,
                CurrentCurrencyCode = "USD",
                CurrentSalary = 135000.00m,
                ExpectedCurrencyCode = "USD",
                ExpectedSalary = 150000.00m,
                ExpectedSalaryNormalized = 150000.00m,
                NoticePeriodDays = 15,
                Nationality = "US Citizen",
                VisaStatus = VisaStatus.Citizen,
                RequiresVisaSponsorship = false,
                RawResumeText = "Vikram Singhania. 9 years experience in Cloud Native Architecture, Kubernetes, AWS & Azure.",
                Source = "Executive Search",
                ConsentGiven = true,
                ConsentTimestampUtc = DateTime.UtcNow.AddDays(-2)
            };
            context.Candidates.Add(candidateVikram);
            await context.SaveChangesAsync();
        }

        // Jobs for Org 1 (Apex Global)
        var jobNet = await context.Jobs.IgnoreQueryFilters().FirstOrDefaultAsync(j => j.OrganizationId == org1Id && j.ClientId == clientTcs.Id);
        if (jobNet == null)
        {
            jobNet = new Job
            {
                Id = Guid.NewGuid(),
                OrganizationId = org1Id,
                ClientId = clientTcs.Id,
                Title = "Senior .NET Core Engineer",
                Description = "Seeking experienced .NET developers for enterprise cloud-native migration.",
                Department = "Financial Services Unit",
                MinExperienceYears = 4.0m,
                MaxExperienceYears = 6.0m,
                OpeningsCount = 5,
                FilledCount = 0,
                LocationCity = "Pune",
                LocationCountry = "India",
                IsRemote = false,
                TargetNoticePeriodDays = 30,
                CurrencyCode = "INR",
                MinBudget = 1500000.00m,
                MaxBudget = 2000000.00m,
                MinBudgetNormalized = 18000.00m,
                MaxBudgetNormalized = 24000.00m,
                Status = JobStatus.Open
            };
            context.Jobs.Add(jobNet);
            await context.SaveChangesAsync();

            if (skillNetCore != null && skillSqlRef != null && skillAngularRef != null && skillTsRef != null && skillAzureRef != null)
            {
                context.JobSkills.AddRange(
                    new JobSkill { OrganizationId = org1Id, JobId = jobNet.Id, SkillId = skillNetCore.Id, IsMustHave = true, MinYearsRequired = 4.0m },
                    new JobSkill { OrganizationId = org1Id, JobId = jobNet.Id, SkillId = skillSqlRef.Id, IsMustHave = true, MinYearsRequired = 3.0m },
                    new JobSkill { OrganizationId = org1Id, JobId = jobNet.Id, SkillId = skillAngularRef.Id, IsMustHave = true, MinYearsRequired = 2.0m },
                    new JobSkill { OrganizationId = org1Id, JobId = jobNet.Id, SkillId = skillTsRef.Id, IsMustHave = true, MinYearsRequired = 2.0m },
                    new JobSkill { OrganizationId = org1Id, JobId = jobNet.Id, SkillId = skillAzureRef.Id, IsMustHave = false, MinYearsRequired = 1.0m }
                );
                await context.SaveChangesAsync();
            }
        }

        // Jobs for Org 2 (Vertex Search)
        var jobCloud = await context.Jobs.IgnoreQueryFilters().FirstOrDefaultAsync(j => j.OrganizationId == org2Id && j.ClientId == clientInfosys.Id);
        if (jobCloud == null)
        {
            jobCloud = new Job
            {
                Id = Guid.NewGuid(),
                OrganizationId = org2Id,
                ClientId = clientInfosys.Id,
                Title = "Lead Cloud Solutions Architect",
                Description = "Drive multi-cloud migrations and enterprise architecture.",
                Department = "Enterprise Cloud",
                MinExperienceYears = 8.0m,
                MaxExperienceYears = 12.0m,
                OpeningsCount = 2,
                FilledCount = 0,
                LocationCity = "New York",
                LocationCountry = "US",
                IsRemote = true,
                TargetNoticePeriodDays = 30,
                CurrencyCode = "USD",
                MinBudget = 140000.00m,
                MaxBudget = 165000.00m,
                MinBudgetNormalized = 140000.00m,
                MaxBudgetNormalized = 165000.00m,
                Status = JobStatus.Open
            };
            context.Jobs.Add(jobCloud);
            await context.SaveChangesAsync();
        }

        // Seed All 6 Roles as requested by user
        void EnsureUser(string email, string fullName, UserRole role, Guid organizationId, string password, Guid? clientId = null, Guid? candidateId = null)
        {
            var u = existingUsers.FirstOrDefault(x => x.Email.ToLower() == email.ToLower());
            if (u == null)
            {
                u = new User
                {
                    Id = Guid.NewGuid(),
                    OrganizationId = organizationId,
                    FullName = fullName,
                    Email = email,
                    PasswordHash = passwordHasher.HashPassword(password),
                    Role = role,
                    ClientId = clientId,
                    CandidateId = candidateId,
                    TimeZoneId = "Asia/Kolkata",
                    IsActive = true
                };
                context.Users.Add(u);
                existingUsers.Add(u);
            }
            else
            {
                // Update role/linkage if needed
                u.Role = role;
                u.ClientId = clientId;
                u.CandidateId = candidateId;
                context.Users.Update(u);
            }
        }

        // 1. Super Admin (Entire platform)
        EnsureUser("superadmin@platform.com", "Vikrant Deshmukh (Super Admin)", UserRole.SuperAdmin, org1Id, "Super@123");

        // 2. Agency Admin (Apex Global)
        EnsureUser("admin@apexgrm.com", "Rajesh Mehta (Agency Admin)", UserRole.AgencyAdmin, org1Id, "Admin@123");

        // 3. Recruiter (Candidates & assigned jobs)
        EnsureUser("recruiter@apexgrm.com", "Rohit Sharma (Recruiter)", UserRole.Recruiter, org1Id, "Recruiter@123");

        // 4. Corporate HR (Own company's requirements - TCS)
        EnsureUser("corporatehr@tcs.com", "Anjali Deshpande (TCS Corporate HR)", UserRole.CorporateHr, org1Id, "Hr@123", clientId: clientTcs.Id);

        // 5. Client (Submitted candidates & feedback - TCS)
        EnsureUser("client@tcs.com", "Sandeep Kulkarni (TCS Hiring Director)", UserRole.Client, org1Id, "Client@123", clientId: clientTcs.Id);

        // 6. Candidate (Own application status & documents - Rahul Verma)
        EnsureUser("rahul.verma@example.com", "Rahul Verma (Candidate)", UserRole.Candidate, org1Id, "Candidate@123", candidateId: rahul?.Id);

        // Additional Users for Organization 2 (Vertex Search Partners - Proof of Isolation)
        EnsureUser("admin@vertexsearch.com", "Sarah Jenkins (Vertex Agency Admin)", UserRole.AgencyAdmin, org2Id, "Vertex@123");
        EnsureUser("recruiter@vertexsearch.com", "Michael Chang (Vertex Recruiter)", UserRole.Recruiter, org2Id, "Vertex@123");

        await context.SaveChangesAsync();

        // Update Job owner if recruiter exists
        var recruiterUser = existingUsers.FirstOrDefault(u => u.Email == "recruiter@apexgrm.com");
        if (recruiterUser != null && jobNet != null && jobNet.OwnerRecruiterId == null)
        {
            jobNet.OwnerRecruiterId = recruiterUser.Id;
            context.Jobs.Update(jobNet);
            await context.SaveChangesAsync();
        }

        // Seed Application for Rahul Verma if missing
        if (rahul != null && jobNet != null)
        {
            var appRahul = await context.Applications.IgnoreQueryFilters().FirstOrDefaultAsync(a => a.JobId == jobNet.Id && a.CandidateId == rahul.Id);
            if (appRahul == null)
            {
                appRahul = new JobApplication
                {
                    Id = Guid.NewGuid(),
                    OrganizationId = org1Id,
                    JobId = jobNet.Id,
                    CandidateId = rahul.Id,
                    CurrentStage = RecruitmentStage.Submission,
                    Status = ApplicationStatus.Submitted,
                    MatchScore = 95.0m
                };
                context.Applications.Add(appRahul);
                await context.SaveChangesAsync();
            }
        }
    }
}
