using FinDavos.Reporting.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FinDavos.Reporting.Infrastructure.Persistence;

public class ReportingDbContext(DbContextOptions<ReportingDbContext> options) : DbContext(options)
{
    public DbSet<Folder> Folders => Set<Folder>();
    public DbSet<FolderPermission> FolderPermissions => Set<FolderPermission>();
    public DbSet<Report> Reports => Set<Report>();
    public DbSet<ReportConfiguration> ReportConfigurations => Set<ReportConfiguration>();
    public DbSet<ReportExecutionHistory> ReportExecutionHistory => Set<ReportExecutionHistory>();
    public DbSet<HospitalRecord> Hospitals => Set<HospitalRecord>();
    public DbSet<DoctorRecord> Doctors => Set<DoctorRecord>();
    public DbSet<MedicalRecord> MedicalRecords => Set<MedicalRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Folder>(entity =>
        {
            entity.ToTable("Folders");
            entity.HasKey(f => f.Id);
            entity.Property(f => f.Name).HasMaxLength(120).IsRequired();
            entity.Property(f => f.OwnerSubjectId).HasMaxLength(128).IsRequired();
            entity.HasIndex(f => f.ParentFolderId).HasDatabaseName("IX_Folders_ParentFolderId");
            entity.HasIndex(f => f.OwnerSubjectId).HasDatabaseName("IX_Folders_OwnerSubjectId");
            entity.HasOne(f => f.ParentFolder).WithMany(f => f.SubFolders).HasForeignKey(f => f.ParentFolderId).OnDelete(DeleteBehavior.Restrict);
            entity.HasQueryFilter(f => !f.IsDeleted);
        });

        modelBuilder.Entity<FolderPermission>(entity =>
        {
            entity.ToTable("FolderPermissions");
            entity.HasKey(fp => fp.Id);
            entity.Property(fp => fp.UserSubjectId).HasMaxLength(128).IsRequired();
            entity.HasIndex(fp => new { fp.FolderId, fp.UserSubjectId }).IsUnique().HasDatabaseName("UQ_FolderPermissions_Folder_User");
            entity.HasOne(fp => fp.Folder).WithMany(f => f.Permissions).HasForeignKey(fp => fp.FolderId).OnDelete(DeleteBehavior.Cascade);
            entity.HasQueryFilter(fp => !fp.IsDeleted);
        });

        modelBuilder.Entity<Report>(entity =>
        {
            entity.ToTable("Reports");
            entity.HasKey(r => r.Id);
            entity.Property(r => r.Title).HasMaxLength(200).IsRequired();
            entity.Property(r => r.Description).HasMaxLength(1000);
            entity.Property(r => r.OwnerSubjectId).HasMaxLength(128).IsRequired();
            entity.HasIndex(r => r.FolderId).HasDatabaseName("IX_Reports_FolderId");
            entity.HasIndex(r => r.OwnerSubjectId).HasDatabaseName("IX_Reports_OwnerSubjectId");
            entity.HasOne(r => r.Folder).WithMany(f => f.Reports).HasForeignKey(r => r.FolderId).OnDelete(DeleteBehavior.Restrict);
            entity.HasQueryFilter(r => !r.IsDeleted);
        });

        modelBuilder.Entity<ReportConfiguration>(entity =>
        {
            entity.ToTable("ReportConfigurations");
            entity.HasKey(rc => rc.Id);
            entity.Property(rc => rc.LayoutJson).IsRequired();
            entity.HasIndex(rc => new { rc.ReportId, rc.Version }).HasDatabaseName("IX_ReportConfigurations_ReportId_Version");
            entity.HasOne(rc => rc.Report).WithMany(r => r.Configurations).HasForeignKey(rc => rc.ReportId).OnDelete(DeleteBehavior.Cascade);
            entity.HasQueryFilter(rc => !rc.IsDeleted);
        });

        modelBuilder.Entity<ReportExecutionHistory>(entity =>
        {
            entity.ToTable("ReportExecutionHistory");
            entity.HasKey(eh => eh.Id);
            entity.Property(eh => eh.ExecutedBySubjectId).HasMaxLength(128).IsRequired();
            entity.Property(eh => eh.ExportFormat).HasMaxLength(20);
            entity.HasIndex(eh => new { eh.ReportId, eh.ExecutedAt }).HasDatabaseName("IX_ReportExecutionHistory_ReportId_ExecutedAt");
            entity.HasOne(eh => eh.Report).WithMany(r => r.ExecutionHistory).HasForeignKey(eh => eh.ReportId).OnDelete(DeleteBehavior.Cascade);
            entity.HasQueryFilter(eh => !eh.IsDeleted);
        });

        modelBuilder.Entity<HospitalRecord>(entity =>
        {
            entity.ToTable("Hospitals");
            entity.HasKey(h => h.Id);
            entity.Property(h => h.HospitalCode).HasMaxLength(32).IsRequired();
            entity.Property(h => h.Name).HasMaxLength(160).IsRequired();
            entity.Property(h => h.City).HasMaxLength(100).IsRequired();
            entity.Property(h => h.Department).HasMaxLength(100).IsRequired();
            entity.Property(h => h.MonthlyOperatingCost).HasColumnType("decimal(18,2)");
            entity.HasIndex(h => h.HospitalCode).IsUnique().HasDatabaseName("UQ_Hospitals_HospitalCode");
            entity.HasQueryFilter(h => !h.IsDeleted);
        });

        modelBuilder.Entity<DoctorRecord>(entity =>
        {
            entity.ToTable("Doctors");
            entity.HasKey(d => d.Id);
            entity.Property(d => d.LicenseNumber).HasMaxLength(64).IsRequired();
            entity.Property(d => d.FullName).HasMaxLength(150).IsRequired();
            entity.Property(d => d.Specialization).HasMaxLength(100).IsRequired();
            entity.Property(d => d.Department).HasMaxLength(100).IsRequired();
            entity.HasIndex(d => d.LicenseNumber).IsUnique().HasDatabaseName("UQ_Doctors_LicenseNumber");
            entity.HasOne(d => d.Hospital).WithMany(h => h.Doctors).HasForeignKey(d => d.HospitalRecordId).OnDelete(DeleteBehavior.Restrict);
            entity.HasQueryFilter(d => !d.IsDeleted);
        });

        modelBuilder.Entity<MedicalRecord>(entity =>
        {
            entity.ToTable("MedicalRecords");
            entity.HasKey(m => m.Id);
            entity.Property(m => m.PatientMrn).HasMaxLength(64).IsRequired();
            entity.Property(m => m.PatientName).HasMaxLength(150).IsRequired();
            entity.Property(m => m.Diagnosis).HasMaxLength(250).IsRequired();
            entity.Property(m => m.TreatmentPlan).HasMaxLength(500).IsRequired();
            entity.Property(m => m.VisitType).HasMaxLength(32).IsRequired();
            entity.Property(m => m.Status).HasMaxLength(32).IsRequired();
            entity.Property(m => m.BillingAmount).HasColumnType("decimal(18,2)");
            entity.HasIndex(m => m.PatientMrn).HasDatabaseName("IX_MedicalRecords_PatientMrn");
            entity.HasOne(m => m.Hospital).WithMany(h => h.MedicalRecords).HasForeignKey(m => m.HospitalRecordId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(m => m.Doctor).WithMany(d => d.MedicalRecords).HasForeignKey(m => m.DoctorRecordId).OnDelete(DeleteBehavior.SetNull);
            entity.HasQueryFilter(m => !m.IsDeleted);
        });
    }
}
