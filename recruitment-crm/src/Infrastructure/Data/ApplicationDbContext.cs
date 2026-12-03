using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using RecruitmentCrm.Application.Common;
using RecruitmentCrm.Domain.Common;
using RecruitmentCrm.Domain.Entities;
using JobApplication = RecruitmentCrm.Domain.Entities.Application;

namespace RecruitmentCrm.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    private readonly ICurrentTenantService _currentTenantService;

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        ICurrentTenantService currentTenantService) : base(options)
    {
        _currentTenantService = currentTenantService;
    }

    public DbSet<Organization> Organizations => Set<Organization>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<ClientContact> ClientContacts => Set<ClientContact>();
    public DbSet<ClientContract> ClientContracts => Set<ClientContract>();
    public DbSet<Job> Jobs => Set<Job>();
    public DbSet<JobSkill> JobSkills => Set<JobSkill>();
    public DbSet<Candidate> Candidates => Set<Candidate>();
    public DbSet<CandidateSkill> CandidateSkills => Set<CandidateSkill>();
    public DbSet<JobApplication> Applications => Set<JobApplication>();
    public DbSet<ApplicationStageHistory> ApplicationStageHistories => Set<ApplicationStageHistory>();
    public DbSet<Interview> Interviews => Set<Interview>();
    public DbSet<Offer> Offers => Set<Offer>();
    public DbSet<Placement> Placements => Set<Placement>();
    public DbSet<GuaranteeClaim> GuaranteeClaims => Set<GuaranteeClaim>();
    public DbSet<Activity> Activities => Set<Activity>();
    public DbSet<Skill> Skills => Set<Skill>();
    public DbSet<SkillAlias> SkillAliases => Set<SkillAlias>();
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<ExchangeRate> ExchangeRates => Set<ExchangeRate>();
    public DbSet<ResumeParseRun> ResumeParseRuns => Set<ResumeParseRun>();
    public DbSet<MatchScore> MatchScores => Set<MatchScore>();
    public DbSet<ConsentRecord> ConsentRecords => Set<ConsentRecord>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<ProfileViewLog> ProfileViewLogs => Set<ProfileViewLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 1. Configure Decimal Precision (18,2) across all financial values
        foreach (var property in modelBuilder.Model.GetEntityTypes()
                     .SelectMany(t => t.GetProperties())
                     .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
        {
            property.SetPrecision(18);
            property.SetScale(2);
        }

        // 2. Multi-Tenant Query Filter & Soft Delete Filters
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            var clrType = entityType.ClrType;

            if (typeof(BaseTenantEntity).IsAssignableFrom(clrType))
            {
                var parameter = Expression.Parameter(clrType, "e");
                
                // e => (IsSuperAdmin || e.OrganizationId == CurrentTenantId) && !e.IsDeleted
                var tenantProperty = Expression.Property(parameter, nameof(BaseTenantEntity.OrganizationId));
                var tenantIdExpr = Expression.Property(Expression.Constant(this), nameof(CurrentTenantId));
                var tenantEqual = Expression.Equal(tenantProperty, tenantIdExpr);

                var isSuperAdminExpr = Expression.Property(Expression.Constant(this), nameof(IsSuperAdmin));
                var tenantOrSuperAdmin = Expression.OrElse(isSuperAdminExpr, tenantEqual);

                var isDeletedProp = Expression.Property(parameter, nameof(BaseTenantEntity.IsDeleted));
                var notDeleted = Expression.Equal(isDeletedProp, Expression.Constant(false));

                var combinedFilter = Expression.AndAlso(tenantOrSuperAdmin, notDeleted);
                var lambda = Expression.Lambda(combinedFilter, parameter);

                modelBuilder.Entity(clrType).HasQueryFilter(lambda);
            }
        }

        // 3. Unique Index on Applications: (OrganizationId, CandidateId, JobId)
        modelBuilder.Entity<JobApplication>()
            .HasIndex(a => new { a.OrganizationId, a.CandidateId, a.JobId })
            .IsUnique();

        // 4. Candidate Deduplication indexes
        modelBuilder.Entity<Candidate>()
            .HasIndex(c => new { c.OrganizationId, c.NormalizedEmailHash });

        modelBuilder.Entity<Candidate>()
            .HasIndex(c => new { c.OrganizationId, c.NormalizedPhoneHash });

        // 5. Job & Application relationships
        modelBuilder.Entity<JobApplication>()
            .HasOne(a => a.Job)
            .WithMany(j => j.Applications)
            .HasForeignKey(a => a.JobId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<JobApplication>()
            .HasOne(a => a.Candidate)
            .WithMany(c => c.Applications)
            .HasForeignKey(a => a.CandidateId)
            .OnDelete(DeleteBehavior.Restrict);

        // 6. Organization relationships
        modelBuilder.Entity<Organization>()
            .HasIndex(o => o.Code)
            .IsUnique();

        // 7. Prevent SQL Server multiple cascade path cycles (Error 1785)
        foreach (var foreignKey in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
        {
            foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
        }
    }

    public Guid CurrentTenantId => _currentTenantService.TenantId ?? Guid.Empty;
    public bool IsSuperAdmin => _currentTenantService.IsSuperAdmin;

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var tenantId = _currentTenantService.TenantId;

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAtUtc = now;
                if (entry.Entity is BaseTenantEntity tenantEntity && tenantEntity.OrganizationId == Guid.Empty && tenantId.HasValue)
                {
                    tenantEntity.OrganizationId = tenantId.Value;
                }
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAtUtc = now;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
