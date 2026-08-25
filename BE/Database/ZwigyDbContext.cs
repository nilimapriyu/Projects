using BE.Entities;
using Microsoft.EntityFrameworkCore;

namespace BE.Database;

public class ZwigyDbContext : DbContext
{
    public ZwigyDbContext(DbContextOptions<ZwigyDbContext> options) : base(options)
    {
    }

    public DbSet<UserEntity> Users { get; set; } = null!;
    public DbSet<RestaurantEntity> Restaurants { get; set; } = null!;
    public DbSet<MenuItemEntity> MenuItems { get; set; } = null!;
    public DbSet<OrderEntity> Orders { get; set; } = null!;
    public DbSet<OrderItemEntity> OrderItems { get; set; } = null!;
    public DbSet<DeliveryProfileEntity> DeliveryProfiles { get; set; } = null!;
    // High-throughput event log — written via SqlBulkCopy from Kafka consumer, not EF SaveChanges()
    public DbSet<OrderEventLogEntity> OrderEventLogs { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<UserEntity>()
            .Property(u => u.Role)
            .HasConversion<string>();

        modelBuilder.Entity<OrderEntity>()
            .Property(o => o.Status)
            .HasConversion<string>();

        // Configure relations and cascades
        modelBuilder.Entity<RestaurantEntity>()
            .HasOne(r => r.Owner)
            .WithMany()
            .HasForeignKey(r => r.OwnerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MenuItemEntity>()
            .HasOne(m => m.Restaurant)
            .WithMany()
            .HasForeignKey(m => m.RestaurantId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrderEntity>()
            .HasOne(o => o.Customer)
            .WithMany()
            .HasForeignKey(o => o.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<OrderEntity>()
            .HasOne(o => o.Restaurant)
            .WithMany()
            .HasForeignKey(o => o.RestaurantId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<OrderEntity>()
            .HasOne(o => o.DeliveryPartner)
            .WithMany()
            .HasForeignKey(o => o.DeliveryPartnerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<OrderItemEntity>()
            .HasOne(oi => oi.Order)
            .WithMany(o => o.Items)
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrderItemEntity>()
            .HasOne(oi => oi.MenuItem)
            .WithMany()
            .HasForeignKey(oi => oi.MenuItemId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DeliveryProfileEntity>()
            .HasOne(dp => dp.DeliveryPartner)
            .WithMany()
            .HasForeignKey(dp => dp.DeliveryPartnerId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
