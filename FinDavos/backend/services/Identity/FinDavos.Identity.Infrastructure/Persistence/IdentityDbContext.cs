using FinDavos.Identity.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FinDavos.Identity.Infrastructure.Persistence;

public class IdentityDbContext(DbContextOptions<IdentityDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<UserAccessGrant> UserAccessGrants => Set<UserAccessGrant>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(u => u.Id);
            entity.Property(u => u.OktaSubjectId).HasMaxLength(128).IsRequired();
            entity.Property(u => u.Email).HasMaxLength(256).IsRequired();
            entity.Property(u => u.FullName).HasMaxLength(150).IsRequired();
            entity.HasIndex(u => u.OktaSubjectId).IsUnique().HasDatabaseName("UQ_Users_OktaSubjectId");
            entity.HasIndex(u => u.Email).IsUnique().HasDatabaseName("UQ_Users_Email");
            entity.HasQueryFilter(u => !u.IsDeleted);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("Roles");
            entity.HasKey(r => r.Id);
            entity.Property(r => r.Name).HasMaxLength(64).IsRequired();
            entity.Property(r => r.Description).HasMaxLength(256);
            entity.HasIndex(r => r.Name).IsUnique().HasDatabaseName("UQ_Roles_Name");

            entity.HasData(
                new Role { Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), Name = "Admin", Description = "Full system administration", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Role { Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), Name = "Analyst", Description = "Create and analyze reports and datasets", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Role { Id = Guid.Parse("33333333-3333-3333-3333-333333333333"), Name = "Viewer", Description = "Read-only report and dashboard access", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Role { Id = Guid.Parse("44444444-4444-4444-4444-444444444444"), Name = "PlatformAdmin", Description = "Platform-wide identity administration", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Role { Id = Guid.Parse("55555555-5555-5555-5555-555555555555"), Name = "HospitalAdmin", Description = "Hospital administration; requires an explicit hospital access grant", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Role { Id = Guid.Parse("66666666-6666-6666-6666-666666666666"), Name = "Physician", Description = "Clinical physician access; scope is limited by access grant", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Role { Id = Guid.Parse("77777777-7777-7777-7777-777777777777"), Name = "Nurse", Description = "Nursing access; scope is limited by access grant", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Role { Id = Guid.Parse("88888888-8888-8888-8888-888888888888"), Name = "LabTechnician", Description = "Laboratory access; scope is limited by access grant", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Role { Id = Guid.Parse("99999999-9999-9999-9999-999999999999"), Name = "Radiologist", Description = "Radiology access; scope is limited by access grant", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Role { Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), Name = "Pharmacist", Description = "Pharmacy access; scope is limited by access grant", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Role { Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), Name = "BillingSpecialist", Description = "Billing access; scope is limited by access grant", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Role { Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"), Name = "Patient", Description = "Patient self-service access; must be bound to a patient identifier", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
            );
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.ToTable("UserRoles");
            entity.HasKey(ur => new { ur.UserId, ur.RoleId });
            entity.HasOne(ur => ur.User).WithMany(u => u.UserRoles).HasForeignKey(ur => ur.UserId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(ur => ur.Role).WithMany(r => r.UserRoles).HasForeignKey(ur => ur.RoleId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<UserAccessGrant>(entity =>
        {
            entity.ToTable("UserAccessGrants");
            entity.HasKey(grant => grant.Id);
            entity.Property(grant => grant.HospitalId).IsRequired();
            entity.HasOne(grant => grant.User)
                .WithMany(user => user.AccessGrants)
                .HasForeignKey(grant => grant.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(grant => grant.Role)
                .WithMany()
                .HasForeignKey(grant => grant.RoleId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<User>()
                .WithMany()
                .HasForeignKey(grant => grant.AssignedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(grant => new { grant.UserId, grant.HospitalId })
                .HasDatabaseName("IX_UserAccessGrants_UserId_HospitalId");
            entity.HasIndex(grant => grant.PatientId)
                .HasDatabaseName("IX_UserAccessGrants_PatientId");
            entity.HasIndex(grant => new
                {
                    grant.UserId,
                    grant.RoleId,
                    grant.HospitalId,
                    grant.BranchId,
                    grant.DepartmentId,
                    grant.PatientId
                })
                .IsUnique()
                .HasFilter("[RevokedAt] IS NULL")
                .HasDatabaseName("UQ_UserAccessGrants_ActiveScope");
            entity.HasOne<User>()
                .WithMany()
                .HasForeignKey(grant => grant.RevokedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.ToTable("AuditLogs");
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Action).HasMaxLength(100).IsRequired();
            entity.Property(a => a.EntityType).HasMaxLength(100).IsRequired();
            entity.Property(a => a.EntityId).HasMaxLength(100);
            entity.Property(a => a.IpAddress).HasMaxLength(64);
            entity.HasIndex(a => a.CreatedAt).HasDatabaseName("IX_AuditLogs_CreatedAt");
            entity.HasIndex(a => a.UserId).HasDatabaseName("IX_AuditLogs_UserId");
        });
    }
}
