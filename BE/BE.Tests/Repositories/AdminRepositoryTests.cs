using BE.Common;
using BE.Database;
using BE.Entities;
using BE.Repositories;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace BE.Tests.Repositories;

[TestFixture]
public class AdminRepositoryTests
{
    private ZwigyDbContext _context;
    private AdminRepository _repository;

    [SetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<ZwigyDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ZwigyDbContext(options);
        _repository = new AdminRepository(_context);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [Test]
    public async Task GetDashboardStatsAsync_CalculatesKPIsAndAggregationsAccurately()
    {
        // Arrange
        // 1. Users
        var customer1 = new UserEntity { Id = Guid.NewGuid(), Name = "Customer 1", Email = "c1@test.com", PasswordHash = "h", Role = UserRole.User };
        var customer2 = new UserEntity { Id = Guid.NewGuid(), Name = "Customer 2", Email = "c2@test.com", PasswordHash = "h", Role = UserRole.User };
        var rider1 = new UserEntity { Id = Guid.NewGuid(), Name = "Rider 1", Email = "r1@test.com", PasswordHash = "h", Role = UserRole.DeliveryPartner };
        var owner1 = new UserEntity { Id = Guid.NewGuid(), Name = "Owner 1", Email = "o1@test.com", PasswordHash = "h", Role = UserRole.Hotel };
        _context.Users.AddRange(customer1, customer2, rider1, owner1);

        // 2. Restaurants
        var restaurant1 = new RestaurantEntity { Id = Guid.NewGuid(), OwnerId = owner1.Id, Owner = owner1, Name = "Pizza Hut", Address = "Main St", CuisineType = "Italian", IsApproved = true };
        _context.Restaurants.Add(restaurant1);

        // 3. MenuItems
        var item1 = new MenuItemEntity { Id = Guid.NewGuid(), RestaurantId = restaurant1.Id, Restaurant = restaurant1, Name = "Pan Pizza", Price = 200, IsAvailable = true };
        var item2 = new MenuItemEntity { Id = Guid.NewGuid(), RestaurantId = restaurant1.Id, Restaurant = restaurant1, Name = "Garlic Bread", Price = 100, IsAvailable = true };
        _context.MenuItems.AddRange(item1, item2);

        // 4. Orders
        var order1 = new OrderEntity
        {
            Id = Guid.NewGuid(),
            CustomerId = customer1.Id,
            Customer = customer1,
            RestaurantId = restaurant1.Id,
            Restaurant = restaurant1,
            DeliveryPartnerId = rider1.Id,
            DeliveryPartner = rider1,
            Status = OrderStatus.Delivered,
            TotalAmount = 500m,
            DeliveryAddress = "Addr 1",
            CreatedAt = DateTime.UtcNow.AddMinutes(-10),
            Items = new List<OrderItemEntity>
            {
                new OrderItemEntity { Id = Guid.NewGuid(), MenuItemId = item1.Id, MenuItem = item1, Quantity = 2, Price = 200 },
                new OrderItemEntity { Id = Guid.NewGuid(), MenuItemId = item2.Id, MenuItem = item2, Quantity = 1, Price = 100 }
            }
        };

        var cancelledOrder = new OrderEntity
        {
            Id = Guid.NewGuid(),
            CustomerId = customer2.Id,
            Customer = customer2,
            RestaurantId = restaurant1.Id,
            Restaurant = restaurant1,
            Status = OrderStatus.Cancelled,
            TotalAmount = 1000m, // Cancelled shouldn't count in revenue
            DeliveryAddress = "Addr 2",
            CreatedAt = DateTime.UtcNow
        };

        _context.Orders.AddRange(order1, cancelledOrder);
        await _context.SaveChangesAsync();

        // Act
        var stats = await _repository.GetDashboardStatsAsync();

        // Assert
        Assert.That(stats.TotalRevenue, Is.EqualTo(500m)); // Excludes cancelled
        Assert.That(stats.TotalOrders, Is.EqualTo(2));
        Assert.That(stats.TotalCustomers, Is.EqualTo(2));
        Assert.That(stats.TotalRestaurants, Is.EqualTo(1));
        Assert.That(stats.TotalRiders, Is.EqualTo(1));

        // TopSellingItems
        Assert.That(stats.TopSellingItems, Is.Not.Null);
        Assert.That(stats.TopSellingItems.Count, Is.EqualTo(2));
        Assert.That(stats.TopSellingItems[0].ItemName, Is.EqualTo("Pan Pizza"));
        Assert.That(stats.TopSellingItems[0].TotalQuantitySold, Is.EqualTo(2));

        // TopRestaurants
        Assert.That(stats.TopRestaurants, Is.Not.Null);
        Assert.That(stats.TopRestaurants.Count, Is.EqualTo(1));
        Assert.That(stats.TopRestaurants[0].RestaurantName, Is.EqualTo("Pizza Hut"));
        Assert.That(stats.TopRestaurants[0].TotalOrdersReceived, Is.EqualTo(1));
        Assert.That(stats.TopRestaurants[0].TotalEarnings, Is.EqualTo(500m));

        // RecentOrders
        Assert.That(stats.RecentOrders, Is.Not.Null);
        Assert.That(stats.RecentOrders.Count, Is.EqualTo(2));
    }
}
