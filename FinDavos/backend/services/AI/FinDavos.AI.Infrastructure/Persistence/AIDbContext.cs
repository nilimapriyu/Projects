using FinDavos.AI.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FinDavos.AI.Infrastructure.Persistence;

public class AIDbContext(DbContextOptions<AIDbContext> options) : DbContext(options)
{
    public DbSet<AIConversationHistory> AIConversationHistory => Set<AIConversationHistory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AIConversationHistory>(entity =>
        {
            entity.ToTable("AIConversationHistory");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.UserSubjectId).HasMaxLength(128).IsRequired();
            entity.Property(c => c.Role).HasMaxLength(32).IsRequired();
            entity.Property(c => c.Prompt).IsRequired();
            entity.Property(c => c.Response).IsRequired();
            entity.HasIndex(c => new { c.UserSubjectId, c.SessionId }).HasDatabaseName("IX_AIConversationHistory_UserId_SessionId");
            entity.HasQueryFilter(c => !c.IsDeleted);
        });
    }
}
