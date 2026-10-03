using BE.Database;
using BE.Entities;
using BE.Repositories;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace BE.Tests.Repositories;

[TestFixture]
public class MenuRepositoryTests
{
    private ZwigyDbContext _context;
    private MenuRepository _repository;

    [SetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<ZwigyDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ZwigyDbContext(options);
        _repository = new MenuRepository(_context);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [Test]
    public async Task CreateAsync_SavesAndReturnsMenuItem()
    {
        // Arrange
        var item = new MenuItemEntity
        {
            Id = Guid.NewGuid(),
            RestaurantId = Guid.NewGuid(),
            Name = "Cheese Pizza",
            Description = "Delicious",
            Price = 300.00m,
            IsAvailable = true
        };

        // Act
        var result = await _repository.CreateAsync(item);

        // Assert
        Assert.That(result, Is.SameAs(item));
        var inDb = await _context.MenuItems.FindAsync(item.Id);
        Assert.That(inDb, Is.Not.Null);
        Assert.That(inDb!.Name, Is.EqualTo("Cheese Pizza"));
    }

    [Test]
    public async Task GetByIdAsync_WhenFound_ReturnsMenuItem()
    {
        // Arrange
        var item = new MenuItemEntity
        {
            Id = Guid.NewGuid(),
            RestaurantId = Guid.NewGuid(),
            Name = "Veg Wrap",
            Price = 120.00m,
            IsAvailable = true
        };
        _context.MenuItems.Add(item);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByIdAsync(item.Id);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Name, Is.EqualTo("Veg Wrap"));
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
    public async Task GetByRestaurantIdAsync_FiltersByRestaurantAndAvailability()
    {
        // Arrange
        var rest1 = Guid.NewGuid();
        var rest2 = Guid.NewGuid();

        _context.MenuItems.AddRange(
            new MenuItemEntity { Id = Guid.NewGuid(), RestaurantId = rest1, Name = "B item", Price = 10, IsAvailable = true },
            new MenuItemEntity { Id = Guid.NewGuid(), RestaurantId = rest1, Name = "A item", Price = 20, IsAvailable = false },
            new MenuItemEntity { Id = Guid.NewGuid(), RestaurantId = rest2, Name = "Other item", Price = 30, IsAvailable = true }
        );
        await _context.SaveChangesAsync();

        // Act: all for rest1
        var allForRest1 = (await _repository.GetByRestaurantIdAsync(rest1, onlyAvailable: false)).ToList();
        // Act: only available for rest1
        var availableForRest1 = (await _repository.GetByRestaurantIdAsync(rest1, onlyAvailable: true)).ToList();

        // Assert
        Assert.That(allForRest1.Count, Is.EqualTo(2));
        Assert.That(allForRest1[0].Name, Is.EqualTo("A item")); // Ordered by Name
        Assert.That(allForRest1[1].Name, Is.EqualTo("B item"));

        Assert.That(availableForRest1.Count, Is.EqualTo(1));
        Assert.That(availableForRest1[0].Name, Is.EqualTo("B item"));
    }

    [Test]
    public async Task UpdateAsync_ModifiesItemInDb()
    {
        // Arrange
        var item = new MenuItemEntity
        {
            Id = Guid.NewGuid(),
            RestaurantId = Guid.NewGuid(),
            Name = "Old Soup",
            Price = 80.00m,
            IsAvailable = true
        };
        _context.MenuItems.Add(item);
        await _context.SaveChangesAsync();

        // Act
        item.Name = "Hot Tomato Soup";
        item.Price = 95.00m;
        var result = await _repository.UpdateAsync(item);

        // Assert
        Assert.That(result, Is.SameAs(item));
        var inDb = await _context.MenuItems.FindAsync(item.Id);
        Assert.That(inDb!.Name, Is.EqualTo("Hot Tomato Soup"));
        Assert.That(inDb.Price, Is.EqualTo(95.00m));
    }

    [Test]
    public async Task DeleteAsync_WhenFound_RemovesAndReturnsTrue()
    {
        // Arrange
        var item = new MenuItemEntity
        {
            Id = Guid.NewGuid(),
            RestaurantId = Guid.NewGuid(),
            Name = "To Delete",
            Price = 50.00m,
            IsAvailable = true
        };
        _context.MenuItems.Add(item);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.DeleteAsync(item.Id);

        // Assert
        Assert.That(result, Is.True);
        var inDb = await _context.MenuItems.FindAsync(item.Id);
        Assert.That(inDb, Is.Null);
    }

    [Test]
    public async Task DeleteAsync_WhenNotFound_ReturnsFalse()
    {
        // Act
        var result = await _repository.DeleteAsync(Guid.NewGuid());

        // Assert
        Assert.That(result, Is.False);
    }
}
