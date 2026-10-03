using BE.Common;
using BE.Database;
using BE.Entities;
using BE.Repositories;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace BE.Tests.Repositories;

[TestFixture]
public class UserRepositoryTests
{
    private ZwigyDbContext _context;
    private UserRepository _repository;

    [SetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<ZwigyDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ZwigyDbContext(options);
        _repository = new UserRepository(_context);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [Test]
    public async Task CreateAsync_SavesUserAndReturnsUser()
    {
        // Arrange
        var user = new UserEntity
        {
            Id = Guid.NewGuid(),
            Name = "John Doe",
            Email = "john@example.com",
            PasswordHash = "hash123",
            Role = UserRole.User,
            CreatedAt = DateTime.UtcNow
        };

        // Act
        var result = await _repository.CreateAsync(user);

        // Assert
        Assert.That(result, Is.SameAs(user));
        var inDb = await _context.Users.FindAsync(user.Id);
        Assert.That(inDb, Is.Not.Null);
        Assert.That(inDb!.Name, Is.EqualTo("John Doe"));
    }

    [Test]
    public async Task GetByIdAsync_WhenExists_ReturnsUser()
    {
        // Arrange
        var user = new UserEntity
        {
            Id = Guid.NewGuid(),
            Name = "Jane Doe",
            Email = "jane@example.com",
            PasswordHash = "hash123",
            Role = UserRole.User,
            CreatedAt = DateTime.UtcNow
        };
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByIdAsync(user.Id);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Email, Is.EqualTo("jane@example.com"));
    }

    [Test]
    public async Task GetByIdAsync_WhenNotExists_ReturnsNull()
    {
        // Act
        var result = await _repository.GetByIdAsync(Guid.NewGuid());

        // Assert
        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task GetByEmailAsync_MatchesCaseInsensitiveAndTrimmed()
    {
        // Arrange
        var user = new UserEntity
        {
            Id = Guid.NewGuid(),
            Name = "Alice",
            Email = "alice@example.com",
            PasswordHash = "hash123",
            Role = UserRole.User,
            CreatedAt = DateTime.UtcNow
        };
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByEmailAsync("  ALICE@EXAMPLE.COM  ");

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Id, Is.EqualTo(user.Id));
    }

    [Test]
    public async Task UpdateAsync_UpdatesExistingUser()
    {
        // Arrange
        var user = new UserEntity
        {
            Id = Guid.NewGuid(),
            Name = "Old Name",
            Email = "old@example.com",
            PasswordHash = "hash123",
            Role = UserRole.User,
            CreatedAt = DateTime.UtcNow
        };
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Act
        user.Name = "Updated Name";
        await _repository.UpdateAsync(user);

        // Assert
        var inDb = await _context.Users.FindAsync(user.Id);
        Assert.That(inDb!.Name, Is.EqualTo("Updated Name"));
    }

    [Test]
    public async Task AddDeliveryProfileAsync_And_GetDeliveryProfileAsync_WorksCorrectly()
    {
        // Arrange
        var partnerId = Guid.NewGuid();
        var profile = new DeliveryProfileEntity
        {
            Id = Guid.NewGuid(),
            DeliveryPartnerId = partnerId,
            VehicleNumber = "MH-12-3456",
            IsAvailable = true
        };

        // Act
        await _repository.AddDeliveryProfileAsync(profile);
        var result = await _repository.GetDeliveryProfileAsync(partnerId);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result!.DeliveryPartnerId, Is.EqualTo(partnerId));
        Assert.That(result.VehicleNumber, Is.EqualTo("MH-12-3456"));
    }

    [Test]
    public async Task GetAllAsync_ReturnsAllUsers()
    {
        // Arrange
        _context.Users.AddRange(
            new UserEntity { Id = Guid.NewGuid(), Name = "U1", Email = "u1@test.com", PasswordHash = "h", Role = UserRole.User },
            new UserEntity { Id = Guid.NewGuid(), Name = "U2", Email = "u2@test.com", PasswordHash = "h", Role = UserRole.Hotel }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = (await _repository.GetAllAsync()).ToList();

        // Assert
        Assert.That(result.Count, Is.EqualTo(2));
    }
}
