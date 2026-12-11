using FinDavos.Data.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FinDavos.Data.Infrastructure.Persistence;

public class DataDbContext(DbContextOptions<DataDbContext> options) : DbContext(options)
{
    public DbSet<Dataset> Datasets => Set<Dataset>();
    public DbSet<DatasetColumn> DatasetColumns => Set<DatasetColumn>();
    public DbSet<DataTransformation> DataTransformations => Set<DataTransformation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Dataset>(entity =>
        {
            entity.ToTable("Datasets");
            entity.HasKey(d => d.Id);
            entity.Property(d => d.Name).HasMaxLength(150).IsRequired();
            entity.Property(d => d.StoragePath).HasMaxLength(500).IsRequired();
            entity.Property(d => d.OwnerSubjectId).HasMaxLength(128).IsRequired();
            entity.HasIndex(d => d.OwnerSubjectId).HasDatabaseName("IX_Datasets_OwnerSubjectId");
            entity.HasIndex(d => d.Name).HasDatabaseName("IX_Datasets_Name");
            entity.HasQueryFilter(d => !d.IsDeleted);
        });

        modelBuilder.Entity<DatasetColumn>(entity =>
        {
            entity.ToTable("DatasetColumns");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.ColumnName).HasMaxLength(128).IsRequired();
            entity.Property(c => c.DataType).HasMaxLength(32).IsRequired();
            entity.HasIndex(c => new { c.DatasetId, c.ColumnName }).IsUnique().HasDatabaseName("UQ_DatasetColumns_Dataset_ColumnName");
            entity.HasOne(c => c.Dataset).WithMany(d => d.Columns).HasForeignKey(c => c.DatasetId).OnDelete(DeleteBehavior.Cascade);
            entity.HasQueryFilter(c => !c.IsDeleted);
        });

        modelBuilder.Entity<DataTransformation>(entity =>
        {
            entity.ToTable("DataTransformations");
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Name).HasMaxLength(150).IsRequired();
            entity.Property(t => t.PipelineJson).IsRequired();
            entity.Property(t => t.CreatedBySubjectId).HasMaxLength(128).IsRequired();
            entity.HasIndex(t => t.DatasetId).HasDatabaseName("IX_DataTransformations_DatasetId");
            entity.HasOne(t => t.Dataset).WithMany(d => d.Transformations).HasForeignKey(t => t.DatasetId).OnDelete(DeleteBehavior.Cascade);
            entity.HasQueryFilter(t => !t.IsDeleted);
        });
    }
}
