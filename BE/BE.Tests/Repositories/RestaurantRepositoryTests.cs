using BE.Common;
using BE.Database;
using BE.Entities;
using BE.Repositories;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace BE.Tests.Repositories;

[TestFixture]
public class RestaurantRepositoryTests
{
    private ZwigyDbContext _context;
    private RestaurantRepository _repository;

    [SetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<ZwigyDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ZwigyDbContext(options);
        _repository = new RestaurantRepository(_context);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [Test]
    public async Task CreateAsync_SavesAndReturnsRestaurant()
    {
        // Arrange
        var restaurant = new RestaurantEntity
        {
            Id = Guid.NewGuid(),
            OwnerId = Guid.NewGuid(),
            Name = "Taste of India",
            Address = "123 Main St",
            CuisineType = "Indian",
            IsApproved = false,
            CreatedAt = DateTime.UtcNow
        };

        // Act
        var result = await _repository.CreateAsync(restaurant);

        // Assert
        Assert.That(result, Is.SameAs(restaurant));
        var inDb = await _context.Restaurants.FindAsync(restaurant.Id);
        Assert.That(inDb, Is.Not.Null);
        Assert.That(inDb!.Name, Is.EqualTo("Taste of India"));
    }

    [Test]
    public async Task GetByIdAsync_WhenFound_IncludesOwner()
    {
        // Arrange
        var owner = new UserEntity
        {
            Id = Guid.NewGuid(),
            Name = "Owner Bob",
            Email = "bob@example.com",
            PasswordHash = "h",
            Role = UserRole.Hotel
        };
        var restaurant = new RestaurantEntity
        {
            Id = Guid.NewGuid(),
            OwnerId = owner.Id,
            Owner = owner,
            Name = "Bob's Burgers",
            Address = "456 Side St",
            CuisineType = "American",
            IsApproved = true
        };

        _context.Users.Add(owner);
        _context.Restaurants.Add(restaurant);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByIdAsync(restaurant.Id);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Name, Is.EqualTo("Bob's Burgers"));
        Assert.That(result.Owner, Is.Not.Null);
        Assert.That(result.Owner!.Name, Is.EqualTo("Owner Bob"));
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
    public async Task GetByOwnerIdAsync_WhenFound_ReturnsRestaurant()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var restaurant = new RestaurantEntity
        {
            Id = Guid.NewGuid(),
            OwnerId = ownerId,
            Name = "Cafe Delite",
            Address = "789 Park Ave",
            CuisineType = "Cafe",
            IsApproved = true
        };
        _context.Restaurants.Add(restaurant);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByOwnerIdAsync(ownerId);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Name, Is.EqualTo("Cafe Delite"));
    }

    [Test]
    public async Task GetAllAsync_WhenIncludePendingIsFalse_ReturnsOnlyApproved()
    {
        // Arrange
        var owner = new UserEntity { Id = Guid.NewGuid(), Name = "Owner", Email = "o@test.com", PasswordHash = "h", Role = UserRole.Hotel };
        _context.Users.Add(owner);

        _context.Restaurants.AddRange(
            new RestaurantEntity { Id = Guid.NewGuid(), OwnerId = owner.Id, Owner = owner, Name = "Approved 1", Address = "A", CuisineType = "C", IsApproved = true, CreatedAt = DateTime.UtcNow },
            new RestaurantEntity { Id = Guid.NewGuid(), OwnerId = owner.Id, Owner = owner, Name = "Pending 1", Address = "B", CuisineType = "C", IsApproved = false, CreatedAt = DateTime.UtcNow }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = (await _repository.GetAllAsync(includePending: false)).ToList();

        // Assert
        Assert.That(result.Count, Is.EqualTo(1));
        Assert.That(result[0].Name, Is.EqualTo("Approved 1"));
    }

    [Test]
    public async Task GetAllAsync_WhenIncludePendingIsTrue_ReturnsAll()
    {
        // Arrange
        var owner = new UserEntity { Id = Guid.NewGuid(), Name = "Owner", Email = "o@test.com", PasswordHash = "h", Role = UserRole.Hotel };
        _context.Users.Add(owner);

        _context.Restaurants.AddRange(
            new RestaurantEntity { Id = Guid.NewGuid(), OwnerId = owner.Id, Owner = owner, Name = "Approved 1", Address = "A", CuisineType = "C", IsApproved = true, CreatedAt = DateTime.UtcNow },
            new RestaurantEntity { Id = Guid.NewGuid(), OwnerId = owner.Id, Owner = owner, Name = "Pending 1", Address = "B", CuisineType = "C", IsApproved = false, CreatedAt = DateTime.UtcNow }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = (await _repository.GetAllAsync(includePending: true)).ToList();

        // Assert
        Assert.That(result.Count, Is.EqualTo(2));
    }

    [Test]
    public async Task UpdateApprovalStatusAsync_WhenFound_UpdatesStatus()
    {
        // Arrange
        var restaurant = new RestaurantEntity
        {
            Id = Guid.NewGuid(),
            OwnerId = Guid.NewGuid(),
            Name = "Pending Restro",
            Address = "1 Road",
            CuisineType = "Fast Food",
            IsApproved = false
        };
        _context.Restaurants.Add(restaurant);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.UpdateApprovalStatusAsync(restaurant.Id, true);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result!.IsApproved, Is.True);
        var inDb = await _context.Restaurants.FindAsync(restaurant.Id);
        Assert.That(inDb!.IsApproved, Is.True);
    }

    [Test]
    public async Task UpdateApprovalStatusAsync_WhenNotFound_ReturnsNull()
    {
        // Act
        var result = await _repository.UpdateApprovalStatusAsync(Guid.NewGuid(), true);

        // Assert
        Assert.That(result, Is.Null);
    }
}
