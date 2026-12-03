-- ============================================================================
-- Comprehensive Dummy Data Seed Script for RecruitmentCrmDb
-- Covers all 12 Stages, Multiple Clients, Jobs, Candidates & Activities
-- ============================================================================

USE RecruitmentCrmDb;
GO

DECLARE @OrgId UNIQUEIDENTIFIER = '11111111-1111-1111-1111-111111111111';
DECLARE @Now DATETIME2 = SYSUTCDATETIME();

-- Get Recruiter & Admin IDs
DECLARE @RecruiterId UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Users WHERE Role = 4);
DECLARE @AdminId UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Users WHERE Role = 2);

-- Master Skill IDs
DECLARE @SkillNet UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Skills WHERE Name = '.NET Core');
DECLARE @SkillSql UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Skills WHERE Name = 'SQL Server');
DECLARE @SkillAngular UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Skills WHERE Name = 'Angular');
DECLARE @SkillTS UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Skills WHERE Name = 'TypeScript');
DECLARE @SkillAzure UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Skills WHERE Name = 'Azure');
DECLARE @SkillDocker UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Skills WHERE Name = 'Docker');

-- 1. Additional Master Skills
DECLARE @SkillPython UNIQUEIDENTIFIER = NEWID();
DECLARE @SkillReact UNIQUEIDENTIFIER = NEWID();

IF NOT EXISTS (SELECT 1 FROM Skills WHERE Name = 'Python')
BEGIN
    INSERT INTO Skills (Id, Name, Category, CreatedAtUtc) VALUES (@SkillPython, 'Python', 'Backend', @Now);
    INSERT INTO Skills (Id, Name, Category, CreatedAtUtc) VALUES (@SkillReact, 'React', 'Frontend', @Now);
END

-- 2. Additional Clients
DECLARE @ClientInfosys UNIQUEIDENTIFIER = NEWID();
DECLARE @ClientCognizant UNIQUEIDENTIFIER = NEWID();
DECLARE @ClientBarclays UNIQUEIDENTIFIER = NEWID();

IF NOT EXISTS (SELECT 1 FROM Clients WHERE Code = 'INFY')
BEGIN
    INSERT INTO Clients (Id, OrganizationId, Name, Code, Industry, CountryCode, City, BillingAddress, DefaultFeePercentage, DefaultPaymentTermsDays, ReplacementGuaranteeDays, CreatedAtUtc, IsDeleted)
    VALUES 
    (@ClientInfosys, @OrgId, 'Infosys Global Tech', 'INFY', 'Information Technology', 'IN', 'Bangalore', 'Electronic City, Bangalore', 16.00, 45, 90, @Now, 0),
    (@ClientCognizant, @OrgId, 'Cognizant Technology Solutions', 'CTSH', 'Enterprise Software', 'US', 'Teaneck', 'Teaneck, New Jersey, USA', 18.00, 30, 60, @Now, 0),
    (@ClientBarclays, @OrgId, 'Barclays Global Service Centre', 'BARC', 'Banking & Finance', 'GB', 'London', 'Canary Wharf, London', 20.00, 30, 90, @Now, 0);

    -- Client Contracts
    INSERT INTO ClientContracts (Id, OrganizationId, ClientId, ContractNumber, FeePercentage, PaymentTermsDays, ReplacementGuaranteeDays, CurrencyCode, ValidFromUtc, ValidToUtc, Status, CreatedAtUtc, IsDeleted)
    VALUES
    (NEWID(), @OrgId, @ClientInfosys, 'INFY-MSA-2026', 16.00, 45, 90, 'INR', DATEADD(MONTH, -4, @Now), DATEADD(MONTH, 20, @Now), 'Active', @Now, 0),
    (NEWID(), @OrgId, @ClientCognizant, 'CTSH-US-2026', 18.00, 30, 60, 'USD', DATEADD(MONTH, -2, @Now), DATEADD(MONTH, 22, @Now), 'Active', @Now, 0),
    (NEWID(), @OrgId, @ClientBarclays, 'BARC-UK-2026', 20.00, 30, 90, 'GBP', DATEADD(MONTH, -1, @Now), DATEADD(MONTH, 24, @Now), 'Active', @Now, 0);
END

-- 3. Additional Jobs
DECLARE @JobAngular UNIQUEIDENTIFIER = NEWID();
DECLARE @JobAzure UNIQUEIDENTIFIER = NEWID();
DECLARE @JobPython UNIQUEIDENTIFIER = NEWID();

IF NOT EXISTS (SELECT 1 FROM Jobs WHERE Title LIKE '%Frontend Lead%')
BEGIN
    INSERT INTO Jobs (Id, OrganizationId, ClientId, Title, Description, Department, MinExperienceYears, MaxExperienceYears, OpeningsCount, FilledCount, LocationCity, LocationCountry, IsRemote, TargetNoticePeriodDays, CurrencyCode, MinBudget, MaxBudget, MinBudgetNormalized, MaxBudgetNormalized, Status, OwnerRecruiterId, CreatedAtUtc, IsDeleted)
    VALUES
    (@JobAngular, @OrgId, @ClientInfosys, 'Frontend Lead Architect', 'Lead architecture of enterprise Angular 17 micro-frontends.', 'Digital Experience', 6.00, 9.00, 3, 1, 'Bangalore', 'India', 0, 30, 'INR', 2200000.00, 2800000.00, 26347.00, 33532.00, 2, @RecruiterId, @Now, 0),
    (@JobAzure, @OrgId, @ClientCognizant, 'Azure Cloud Solutions Architect', 'Cloud migration and Kubernetes infrastructure design.', 'Cloud & DevOps', 7.00, 10.00, 2, 0, 'New York', 'United States', 1, 15, 'USD', 130000.00, 160000.00, 130000.00, 160000.00, 2, @RecruiterId, @Now, 0),
    (@JobPython, @OrgId, @ClientBarclays, 'Senior Python Data Engineer', 'High-frequency banking financial analytics pipeline.', 'Risk & Quantitative Analytics', 4.00, 7.00, 4, 1, 'London', 'United Kingdom', 0, 30, 'GBP', 65000.00, 85000.00, 82000.00, 107000.00, 2, @RecruiterId, @Now, 0);

    -- Job Skills
    INSERT INTO JobSkills (Id, OrganizationId, JobId, SkillId, IsMustHave, MinYearsRequired, CreatedAtUtc, IsDeleted)
    VALUES
    (NEWID(), @OrgId, @JobAngular, @SkillAngular, 1, 5.00, @Now, 0),
    (NEWID(), @OrgId, @JobAngular, @SkillTS, 1, 4.00, @Now, 0),
    (NEWID(), @OrgId, @JobAzure, @SkillAzure, 1, 6.00, @Now, 0),
    (NEWID(), @OrgId, @JobAzure, @SkillDocker, 1, 4.00, @Now, 0),
    (NEWID(), @OrgId, @JobPython, @SkillPython, 1, 4.00, @Now, 0),
    (NEWID(), @OrgId, @JobPython, @SkillSql, 1, 4.00, @Now, 0);
END

-- 4. Additional Candidates (Diverse profiles across multi-country locations)
DECLARE @CandVikram UNIQUEIDENTIFIER = NEWID();
DECLARE @CandAnanya UNIQUEIDENTIFIER = NEWID();
DECLARE @CandRohan UNIQUEIDENTIFIER = NEWID();
DECLARE @CandDavid UNIQUEIDENTIFIER = NEWID();
DECLARE @CandNeha UNIQUEIDENTIFIER = NEWID();
DECLARE @CandTariq UNIQUEIDENTIFIER = NEWID();
DECLARE @CandSneha UNIQUEIDENTIFIER = NEWID();
DECLARE @CandSameer UNIQUEIDENTIFIER = NEWID();
DECLARE @CandKunal UNIQUEIDENTIFIER = NEWID();

IF NOT EXISTS (SELECT 1 FROM Candidates WHERE Email = 'vikram.malhotra@cloudcorp.com')
BEGIN
    INSERT INTO Candidates (Id, OrganizationId, FullName, Email, NormalizedEmailHash, PhoneE164, NormalizedPhoneHash, TotalExperienceYears, CurrentLocationCity, CurrentLocationCountry, WillingToRelocate, CurrentCurrencyCode, CurrentSalary, ExpectedCurrencyCode, ExpectedSalary, ExpectedSalaryNormalized, NoticePeriodDays, Nationality, VisaStatus, RequiresVisaSponsorship, CurrentCompany, CurrentDesignation, Source, ConsentGiven, CreatedAtUtc, IsDeleted)
    VALUES
    (@CandVikram, @OrgId, 'Vikram Malhotra', 'vikram.malhotra@cloudcorp.com', 'h_vikram', '+919811223344', 'hp_vikram', 8.00, 'Bangalore', 'India', 1, 'INR', 2800000.00, 'INR', 3400000.00, 40718.00, 30, 'Indian', 1, 0, 'Wipro Digital', 'Lead Architect', 'LinkedIn', 1, @Now, 0),
    (@CandAnanya, @OrgId, 'Ananya Sen', 'ananya.sen@frontendtech.io', 'h_ananya', '+919822334455', 'hp_ananya', 7.00, 'Bangalore', 'India', 0, 'INR', 2000000.00, 'INR', 2500000.00, 29940.00, 15, 'Indian', 1, 0, 'Mindtree Ltd', 'Staff UI Engineer', 'Referral', 1, @Now, 0),
    (@CandRohan, @OrgId, 'Rohan Gupta', 'rohan.gupta@datafin.com', 'h_rohan', '+919833445566', 'hp_rohan', 5.00, 'Pune', 'India', 1, 'INR', 1500000.00, 'INR', 1900000.00, 22754.00, 45, 'Indian', 1, 0, 'Accenture India', 'Senior Data Analyst', 'Portal', 1, @Now, 0),
    (@CandDavid, @OrgId, 'David Miller', 'david.miller@nytech.com', 'h_david', '+12125550198', 'hp_david', 9.50, 'New York', 'United States', 0, 'USD', 140000.00, 'USD', 155000.00, 155000.00, 14, 'American', 1, 0, 'Bloomberg LP', 'Senior Cloud Architect', 'Direct', 1, @Now, 0),
    (@CandNeha, @OrgId, 'Neha Kulkarni', 'neha.k@punesoft.com', 'h_neha', '+919844556677', 'hp_neha', 4.50, 'Pune', 'India', 0, 'INR', 1300000.00, 'INR', 1700000.00, 20359.00, 30, 'Indian', 1, 0, 'Cybage Software', 'Senior .NET Developer', 'LinkedIn', 1, @Now, 0),
    (@CandTariq, @OrgId, 'Tariq Al-Mansoor', 'tariq.mansoor@gulftech.ae', 'h_tariq', '+971501234567', 'hp_tariq', 6.00, 'Dubai', 'United Arab Emirates', 1, 'AED', 180000.00, 'AED', 220000.00, 59891.00, 30, 'Emirati', 4, 0, 'Emirates NBD', 'Backend Engineer', 'Portal', 1, @Now, 0),
    (@CandSneha, @OrgId, 'Sneha Deshmukh', 'sneha.d@techlead.in', 'h_sneha', '+919855667788', 'hp_sneha', 5.50, 'Pune', 'India', 0, 'INR', 1600000.00, 'INR', 1950000.00, 23353.00, 15, 'Indian', 1, 0, 'Persistent Systems', 'Lead .NET Engineer', 'Referral', 1, @Now, 0),
    (@CandSameer, @OrgId, 'Sameer Joshi', 'sameer.j@devops.org', 'h_sameer', '+919866778899', 'hp_sameer', 6.50, 'Pune', 'India', 1, 'INR', 1800000.00, 'INR', 2200000.00, 26347.00, 60, 'Indian', 1, 0, 'Zensar Technologies', 'Senior Developer', 'Portal', 1, @Now, 0),
    (@CandKunal, @OrgId, 'Kunal Singhania', 'kunal.s@londonfin.co.uk', 'h_kunal', '+442071234567', 'hp_kunal', 6.00, 'London', 'United Kingdom', 0, 'GBP', 60000.00, 'GBP', 72000.00, 91000.00, 30, 'British', 1, 0, 'HSBC Tech', 'Data Engineer', 'Direct', 1, @Now, 0);

    -- Candidate Skills
    INSERT INTO CandidateSkills (Id, OrganizationId, CandidateId, SkillId, YearsOfExperience, ProficiencyLevel, CreatedAtUtc, IsDeleted)
    VALUES
    (NEWID(), @OrgId, @CandAnanya, @SkillAngular, 7.00, 'Expert', @Now, 0),
    (NEWID(), @OrgId, @CandAnanya, @SkillTS, 6.00, 'Expert', @Now, 0),
    (NEWID(), @OrgId, @CandDavid, @SkillAzure, 9.00, 'Expert', @Now, 0),
    (NEWID(), @OrgId, @CandDavid, @SkillDocker, 7.00, 'Expert', @Now, 0),
    (NEWID(), @OrgId, @CandNeha, @SkillNet, 4.50, 'Intermediate', @Now, 0),
    (NEWID(), @OrgId, @CandNeha, @SkillSql, 4.00, 'Intermediate', @Now, 0),
    (NEWID(), @OrgId, @CandSneha, @SkillNet, 5.50, 'Expert', @Now, 0),
    (NEWID(), @OrgId, @CandSneha, @SkillSql, 5.00, 'Expert', @Now, 0),
    (NEWID(), @OrgId, @CandSneha, @SkillAngular, 3.50, 'Intermediate', @Now, 0),
    (NEWID(), @OrgId, @CandKunal, @SkillPython, 6.00, 'Expert', @Now, 0),
    (NEWID(), @OrgId, @CandKunal, @SkillSql, 5.00, 'Expert', @Now, 0);
END

-- 5. Get The Main .NET Job ID
DECLARE @MainJobId UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Jobs WHERE Title LIKE '%Senior .NET%');

-- 6. Applications across all 12 stages for the Kanban Board!
IF (SELECT COUNT(*) FROM Applications) <= 3
BEGIN
    -- Stage 1: Lead → Contract
    INSERT INTO Applications (Id, OrganizationId, JobId, CandidateId, CurrentStage, Status, MatchScore, OwnerRecruiterId, CreatedAtUtc, IsDeleted)
    VALUES (NEWID(), @OrgId, @MainJobId, @CandSameer, 1, 1, 88.00, @RecruiterId, @Now, 0);

    -- Stage 2: Client Onboarding
    INSERT INTO Applications (Id, OrganizationId, JobId, CandidateId, CurrentStage, Status, MatchScore, OwnerRecruiterId, CreatedAtUtc, IsDeleted)
    VALUES (NEWID(), @OrgId, @MainJobId, @CandTariq, 2, 1, 82.50, @RecruiterId, @Now, 0);

    -- Stage 3: Job Requirement
    INSERT INTO Applications (Id, OrganizationId, JobId, CandidateId, CurrentStage, Status, MatchScore, OwnerRecruiterId, CreatedAtUtc, IsDeleted)
    VALUES (NEWID(), @OrgId, @JobAngular, @CandAnanya, 3, 1, 96.00, @RecruiterId, @Now, 0);

    -- Stage 4: Sourcing
    INSERT INTO Applications (Id, OrganizationId, JobId, CandidateId, CurrentStage, Status, MatchScore, OwnerRecruiterId, CreatedAtUtc, IsDeleted)
    VALUES (NEWID(), @OrgId, @JobAzure, @CandDavid, 4, 1, 98.00, @RecruiterId, @Now, 0);

    -- Stage 5: Parsing + Dedupe
    INSERT INTO Applications (Id, OrganizationId, JobId, CandidateId, CurrentStage, Status, MatchScore, OwnerRecruiterId, CreatedAtUtc, IsDeleted)
    VALUES (NEWID(), @OrgId, @MainJobId, @CandRohan, 5, 1, 78.00, @RecruiterId, @Now, 0);

    -- Stage 9: Offer + Negotiation
    DECLARE @AppSnehaOffer UNIQUEIDENTIFIER = NEWID();
    INSERT INTO Applications (Id, OrganizationId, JobId, CandidateId, CurrentStage, Status, MatchScore, OwnerRecruiterId, CreatedAtUtc, IsDeleted)
    VALUES (@AppSnehaOffer, @OrgId, @MainJobId, @CandSneha, 9, 6, 94.00, @RecruiterId, @Now, 0);

    INSERT INTO Offers (Id, OrganizationId, ApplicationId, OfferedCtc, CurrencyCode, OfferedCtcNormalized, JoiningDateUtc, RevisionNumber, Status, Notes, CreatedAtUtc, IsDeleted)
    VALUES (NEWID(), @OrgId, @AppSnehaOffer, 1900000.00, 'INR', 22754.00, DATEADD(DAY, 20, @Now), 1, 2, 'Offer extended. Candidate reviewing CTC structure.', @Now, 0);

    -- Stage 10: Joining + BGV
    DECLARE @AppNehaBgv UNIQUEIDENTIFIER = NEWID();
    INSERT INTO Applications (Id, OrganizationId, JobId, CandidateId, CurrentStage, Status, MatchScore, OwnerRecruiterId, CreatedAtUtc, IsDeleted)
    VALUES (@AppNehaBgv, @OrgId, @MainJobId, @CandNeha, 10, 7, 89.00, @RecruiterId, @Now, 0);

    INSERT INTO Placements (Id, OrganizationId, ApplicationId, OfferId, ActualJoiningDateUtc, BgvStatus, GuaranteeExpiryDateUtc, InvoicedAmount, CommissionAmount, IsActiveEmployee, CreatedAtUtc, IsDeleted)
    VALUES (NEWID(), @OrgId, @AppNehaBgv, NEWID(), DATEADD(DAY, 5, @Now), 3, DATEADD(DAY, 95, @Now), 255000.00, 38250.00, 1, @Now, 0);

    -- Stage 11: Closure → Invoicing
    DECLARE @AppVikramInvoiced UNIQUEIDENTIFIER = NEWID();
    INSERT INTO Applications (Id, OrganizationId, JobId, CandidateId, CurrentStage, Status, MatchScore, OwnerRecruiterId, CreatedAtUtc, IsDeleted)
    VALUES (@AppVikramInvoiced, @OrgId, @JobAngular, @CandVikram, 11, 8, 92.00, @RecruiterId, @Now, 0);

    -- Stage 12: Activity Log / Hired tracking
    INSERT INTO Applications (Id, OrganizationId, JobId, CandidateId, CurrentStage, Status, MatchScore, OwnerRecruiterId, CreatedAtUtc, IsDeleted)
    VALUES (NEWID(), @OrgId, @JobPython, @CandKunal, 12, 8, 95.00, @RecruiterId, @Now, 0);
END

-- 7. Add Diverse Real-World CRM Activities
INSERT INTO Activities (Id, OrganizationId, EntityType, EntityId, ActivityType, Title, Description, CreatedByUserId, CreatedAtUtc, IsDeleted)
VALUES
(NEWID(), @OrgId, 'Application', @MainJobId, 1, 'Technical Round 1 Cleared', 'Rahul Verma successfully cleared .NET architecture interview with high rating 4.8/5.', @RecruiterId, DATEADD(HOUR, -2, @Now), 0),
(NEWID(), @OrgId, 'Client', @ClientInfosys, 2, 'Client Review Call', 'Infosys TA team approved candidate submission profile for Frontend Lead role.', @AdminId, DATEADD(HOUR, -5, @Now), 0),
(NEWID(), @OrgId, 'Application', @MainJobId, 5, 'Stage Advanced to Offer Negotiation', 'Sneha Deshmukh moved to Offer stage after final director signoff.', @RecruiterId, DATEADD(HOUR, -8, @Now), 0),
(NEWID(), @OrgId, 'Candidate', @CandDavid, 4, 'WhatsApp Pre-Screening', 'David confirmed availability for 15-day notice period and US tax residency.', @RecruiterId, DATEADD(HOUR, -12, @Now), 0),
(NEWID(), @OrgId, 'Placement', @ClientCognizant, 9, 'Invoice Raised (TCS-INV-009)', 'Invoice raised for INR 2,55,000 against TCS placement with 90-day guarantee period.', @AdminId, DATEADD(DAY, -1, @Now), 0);

GO

