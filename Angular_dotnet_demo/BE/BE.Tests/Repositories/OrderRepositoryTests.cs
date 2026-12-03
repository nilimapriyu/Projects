using BE.Common;
using BE.Database;
using BE.Entities;
using BE.Repositories;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace BE.Tests.Repositories;

[TestFixture]
public class OrderRepositoryTests
{
    private ZwigyDbContext _context;
    private OrderRepository _repository;

    [SetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<ZwigyDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ZwigyDbContext(options);
        _repository = new OrderRepository(_context);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    private async Task<(UserEntity customer, RestaurantEntity restaurant, UserEntity rider, MenuItemEntity item)> SeedPrerequisitesAsync()
    {
        var customer = new UserEntity { Id = Guid.NewGuid(), Name = "Customer", Email = "c@test.com", PasswordHash = "h", Role = UserRole.User };
        var hotelOwner = new UserEntity { Id = Guid.NewGuid(), Name = "HotelOwner", Email = "h@test.com", PasswordHash = "h", Role = UserRole.Hotel };
        var rider = new UserEntity { Id = Guid.NewGuid(), Name = "Rider", Email = "r@test.com", PasswordHash = "h", Role = UserRole.DeliveryPartner };
        var restaurant = new RestaurantEntity { Id = Guid.NewGuid(), OwnerId = hotelOwner.Id, Owner = hotelOwner, Name = "Spice Hub", Address = "Road 1", CuisineType = "Indian", IsApproved = true };
        var item = new MenuItemEntity { Id = Guid.NewGuid(), RestaurantId = restaurant.Id, Name = "Curry", Price = 200, IsAvailable = true };

        _context.Users.AddRange(customer, hotelOwner, rider);
        _context.Restaurants.Add(restaurant);
        _context.MenuItems.Add(item);
        await _context.SaveChangesAsync();

        return (customer, restaurant, rider, item);
    }

    [Test]
    public async Task CreateAsync_And_GetByIdAsync_WorksWithFullNavigationProperties()
    {
        // Arrange
        var (customer, restaurant, rider, menuItem) = await SeedPrerequisitesAsync();

        var order = new OrderEntity
        {
            Id = Guid.NewGuid(),
            CustomerId = customer.Id,
            RestaurantId = restaurant.Id,
            DeliveryPartnerId = rider.Id,
            Status = OrderStatus.Placed,
            TotalAmount = 400.00m,
            DeliveryAddress = "Flat 101",
            CreatedAt = DateTime.UtcNow,
            Items = new List<OrderItemEntity>
            {
                new OrderItemEntity
                {
                    Id = Guid.NewGuid(),
                    MenuItemId = menuItem.Id,
                    Quantity = 2,
                    Price = 200.00m
                }
            }
        };

        // Act
        var created = await _repository.CreateAsync(order);
        var retrieved = await _repository.GetByIdAsync(order.Id);

        // Assert
        Assert.That(retrieved, Is.Not.Null);
        Assert.That(retrieved!.Customer, Is.Not.Null);
        Assert.That(retrieved.Customer!.Name, Is.EqualTo("Customer"));
        Assert.That(retrieved.Restaurant, Is.Not.Null);
        Assert.That(retrieved.Restaurant!.Name, Is.EqualTo("Spice Hub"));
        Assert.That(retrieved.DeliveryPartner, Is.Not.Null);
        Assert.That(retrieved.DeliveryPartner!.Name, Is.EqualTo("Rider"));
        Assert.That(retrieved.Items.Count, Is.EqualTo(1));
        Assert.That(retrieved.Items.First().MenuItem, Is.Not.Null);
        Assert.That(retrieved.Items.First().MenuItem!.Name, Is.EqualTo("Curry"));
    }

    [Test]
    public async Task GetByIdAsync_WhenNotFound_ReturnsNull()
    {
        // Act
        var result = await _repository.GetByIdAsync(Guid.NewGuid());

        // Assert
        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task GetByCustomerIdAsync_FiltersCorrectly()
    {
        // Arrange
        var (customer, restaurant, _, _) = await SeedPrerequisitesAsync();
        var otherCustomerId = Guid.NewGuid();

        _context.Orders.AddRange(
            new OrderEntity { Id = Guid.NewGuid(), CustomerId = customer.Id, RestaurantId = restaurant.Id, Status = OrderStatus.Placed, TotalAmount = 100, DeliveryAddress = "A", CreatedAt = DateTime.UtcNow.AddMinutes(-5) },
            new OrderEntity { Id = Guid.NewGuid(), CustomerId = customer.Id, RestaurantId = restaurant.Id, Status = OrderStatus.Delivered, TotalAmount = 200, DeliveryAddress = "B", CreatedAt = DateTime.UtcNow },
            new OrderEntity { Id = Guid.NewGuid(), CustomerId = otherCustomerId, RestaurantId = restaurant.Id, Status = OrderStatus.Placed, TotalAmount = 300, DeliveryAddress = "C", CreatedAt = DateTime.UtcNow }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = (await _repository.GetByCustomerIdAsync(customer.Id)).ToList();

        // Assert
        Assert.That(result.Count, Is.EqualTo(2));
        Assert.That(result[0].TotalAmount, Is.EqualTo(200)); // Ordered by CreatedAt descending
        Assert.That(result[1].TotalAmount, Is.EqualTo(100));
    }

    [Test]
    public async Task GetByRestaurantIdAsync_FiltersCorrectly()
    {
        // Arrange
        var (customer, restaurant, _, _) = await SeedPrerequisitesAsync();
        var otherRestId = Guid.NewGuid();

        _context.Orders.AddRange(
            new OrderEntity { Id = Guid.NewGuid(), CustomerId = customer.Id, RestaurantId = restaurant.Id, Status = OrderStatus.Placed, TotalAmount = 100, DeliveryAddress = "A", CreatedAt = DateTime.UtcNow },
            new OrderEntity { Id = Guid.NewGuid(), CustomerId = customer.Id, RestaurantId = otherRestId, Status = OrderStatus.Placed, TotalAmount = 200, DeliveryAddress = "B", CreatedAt = DateTime.UtcNow }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = (await _repository.GetByRestaurantIdAsync(restaurant.Id)).ToList();

        // Assert
        Assert.That(result.Count, Is.EqualTo(1));
        Assert.That(result[0].RestaurantId, Is.EqualTo(restaurant.Id));
    }

    [Test]
    public async Task GetPendingDeliveriesAsync_ReturnsOnlyUnassignedPlacedOrPreparingOrders()
    {
        // Arrange
        var (customer, restaurant, rider, _) = await SeedPrerequisitesAsync();

        _context.Orders.AddRange(
            new OrderEntity { Id = Guid.NewGuid(), CustomerId = customer.Id, RestaurantId = restaurant.Id, Status = OrderStatus.Placed, DeliveryPartnerId = null, TotalAmount = 100, DeliveryAddress = "A", CreatedAt = DateTime.UtcNow },
            new OrderEntity { Id = Guid.NewGuid(), CustomerId = customer.Id, RestaurantId = restaurant.Id, Status = OrderStatus.Preparing, DeliveryPartnerId = null, TotalAmount = 150, DeliveryAddress = "B", CreatedAt = DateTime.UtcNow },
            new OrderEntity { Id = Guid.NewGuid(), CustomerId = customer.Id, RestaurantId = restaurant.Id, Status = OrderStatus.Preparing, DeliveryPartnerId = rider.Id, TotalAmount = 200, DeliveryAddress = "C", CreatedAt = DateTime.UtcNow }, // Already assigned
            new OrderEntity { Id = Guid.NewGuid(), CustomerId = customer.Id, RestaurantId = restaurant.Id, Status = OrderStatus.Delivered, DeliveryPartnerId = null, TotalAmount = 300, DeliveryAddress = "D", CreatedAt = DateTime.UtcNow } // Delivered
        );
        await _context.SaveChangesAsync();

        // Act
        var result = (await _repository.GetPendingDeliveriesAsync()).ToList();

        // Assert
        Assert.That(result.Count, Is.EqualTo(2));
    }

    [Test]
    public async Task GetByDeliveryPartnerIdAsync_FiltersCorrectly()
    {
        // Arrange
        var (customer, restaurant, rider, _) = await SeedPrerequisitesAsync();

        _context.Orders.AddRange(
            new OrderEntity { Id = Guid.NewGuid(), CustomerId = customer.Id, RestaurantId = restaurant.Id, DeliveryPartnerId = rider.Id, Status = OrderStatus.OutForDelivery, TotalAmount = 100, DeliveryAddress = "A", CreatedAt = DateTime.UtcNow },
            new OrderEntity { Id = Guid.NewGuid(), CustomerId = customer.Id, RestaurantId = restaurant.Id, DeliveryPartnerId = null, Status = OrderStatus.Placed, TotalAmount = 200, DeliveryAddress = "B", CreatedAt = DateTime.UtcNow }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = (await _repository.GetByDeliveryPartnerIdAsync(rider.Id)).ToList();

        // Assert
        Assert.That(result.Count, Is.EqualTo(1));
        Assert.That(result[0].DeliveryPartnerId, Is.EqualTo(rider.Id));
    }

    [Test]
    public async Task UpdateAsync_WhenFound_UpdatesFieldsAndSaves()
    {
        // Arrange
        var (customer, restaurant, _, _) = await SeedPrerequisitesAsync();
        var order = new OrderEntity
        {
            Id = Guid.NewGuid(),
            CustomerId = customer.Id,
            RestaurantId = restaurant.Id,
            Status = OrderStatus.Placed,
            TotalAmount = 100,
            DeliveryAddress = "Old Address",
            CreatedAt = DateTime.UtcNow
        };
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        var newRestaurantId = Guid.NewGuid();
        var updatedOrder = new OrderEntity
        {
            Id = order.Id,
            DeliveryAddress = "New Address",
            RestaurantId = newRestaurantId
        };

        // Act
        var result = await _repository.UpdateAsync(updatedOrder);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result!.DeliveryAddress, Is.EqualTo("New Address"));
        Assert.That(result.RestaurantId, Is.EqualTo(newRestaurantId));
    }

    [Test]
    public async Task UpdateAsync_WhenNotFound_ReturnsNull()
    {
        // Act
        var result = await _repository.UpdateAsync(new OrderEntity { Id = Guid.NewGuid(), DeliveryAddress = "None" });

        // Assert
        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task GetPagedOrdersAsync_ReturnsPagedItemsAndTotalCount()
    {
        // Arrange
        var (customer, restaurant, _, _) = await SeedPrerequisitesAsync();

        for (int i = 1; i <= 5; i++)
        {
            _context.Orders.Add(new OrderEntity
            {
                Id = Guid.NewGuid(),
                CustomerId = customer.Id,
                RestaurantId = restaurant.Id,
                Status = OrderStatus.Placed,
                TotalAmount = i * 50,
                DeliveryAddress = $"Addr {i}",
                CreatedAt = DateTime.UtcNow.AddMinutes(i)
            });
        }
        await _context.SaveChangesAsync();

        // Act (Page 2, PageSize 2)
        var (items, totalCount) = await _repository.GetPagedOrdersAsync(pageNumber: 2, pageSize: 2);

        // Assert
        Assert.That(totalCount, Is.EqualTo(5));
        Assert.That(items.Count(), Is.EqualTo(2));
    }

    [Test]
    public async Task GetAllAsync_ReturnsAllOrders()
    {
        // Arrange
        var (customer, restaurant, _, _) = await SeedPrerequisitesAsync();
        _context.Orders.AddRange(
            new OrderEntity { Id = Guid.NewGuid(), CustomerId = customer.Id, RestaurantId = restaurant.Id, Status = OrderStatus.Placed, TotalAmount = 100, DeliveryAddress = "A", CreatedAt = DateTime.UtcNow },
            new OrderEntity { Id = Guid.NewGuid(), CustomerId = customer.Id, RestaurantId = restaurant.Id, Status = OrderStatus.Placed, TotalAmount = 200, DeliveryAddress = "B", CreatedAt = DateTime.UtcNow }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = (await _repository.GetAllAsync()).ToList();

        // Assert
        Assert.That(result.Count, Is.EqualTo(2));
    }
}
