using BE.Entities;
using BE.Models;
using BE.Repositories;
using BE.Services;
using Moq;
using NUnit.Framework;

namespace BE.Tests;

[TestFixture]
public class RestaurantServiceTests
{
    private Mock<IRestaurantRepository> _restaurantRepositoryMock;
    private RestaurantService _restaurantService;

    [SetUp]
    public void Setup()
    {
        _restaurantRepositoryMock = new Mock<IRestaurantRepository>();
        _restaurantService = new RestaurantService(_restaurantRepositoryMock.Object);
    }

    [Test]
    public async Task GetAllAsync_ReturnsMappedRestaurantDtos()
    {
        // Arrange
        var restaurants = new List<RestaurantEntity>
        {
            new RestaurantEntity
            {
                Id = Guid.NewGuid(),
                OwnerId = Guid.NewGuid(),
                Name = "Pizza Palace",
                Address = "123 Main St",
                CuisineType = "Italian",
                IsApproved = true
            },
            new RestaurantEntity
            {
                Id = Guid.NewGuid(),
                OwnerId = Guid.NewGuid(),
                Name = "Burger Hub",
                Address = "456 Side St",
                CuisineType = "American",
                IsApproved = false
            }
        };

        _restaurantRepositoryMock.Setup(repo => repo.GetAllAsync(true)).ReturnsAsync(restaurants);

        // Act
        var result = (await _restaurantService.GetAllAsync(includePending: true)).ToList();

        // Assert
        Assert.That(result.Count, Is.EqualTo(2));
        Assert.That(result[0].Name, Is.EqualTo("Pizza Palace"));
        Assert.That(result[0].CuisineType, Is.EqualTo("Italian"));
        Assert.That(result[0].IsApproved, Is.True);
        Assert.That(result[1].Name, Is.EqualTo("Burger Hub"));
        Assert.That(result[1].IsApproved, Is.False);

        _restaurantRepositoryMock.Verify(repo => repo.GetAllAsync(true), Times.Once);
    }

    [Test]
    public async Task GetByIdAsync_WhenFound_ReturnsMappedDto()
    {
        // Arrange
        var restaurantId = Guid.NewGuid();
        var entity = new RestaurantEntity
        {
            Id = restaurantId,
            OwnerId = Guid.NewGuid(),
            Name = "Spice Garden",
            Address = "789 Curry Lane",
            CuisineType = "Indian",
            IsApproved = true
        };

        _restaurantRepositoryMock.Setup(repo => repo.GetByIdAsync(restaurantId)).ReturnsAsync(entity);

        // Act
        var result = await _restaurantService.GetByIdAsync(restaurantId);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Id, Is.EqualTo(restaurantId));
        Assert.That(result.Name, Is.EqualTo("Spice Garden"));
        Assert.That(result.Address, Is.EqualTo("789 Curry Lane"));
        Assert.That(result.CuisineType, Is.EqualTo("Indian"));
        Assert.That(result.IsApproved, Is.True);
    }

    [Test]
    public async Task GetByIdAsync_WhenNotFound_ReturnsNull()
    {
        // Arrange
        var restaurantId = Guid.NewGuid();
        _restaurantRepositoryMock.Setup(repo => repo.GetByIdAsync(restaurantId)).ReturnsAsync((RestaurantEntity?)null);

        // Act
        var result = await _restaurantService.GetByIdAsync(restaurantId);

        // Assert
        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task GetByOwnerIdAsync_WhenFound_ReturnsMappedDto()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var entity = new RestaurantEntity
        {
            Id = Guid.NewGuid(),
            OwnerId = ownerId,
            Name = "Taco Heaven",
            Address = "101 Taco Way",
            CuisineType = "Mexican",
            IsApproved = true
        };

        _restaurantRepositoryMock.Setup(repo => repo.GetByOwnerIdAsync(ownerId)).ReturnsAsync(entity);

        // Act
        var result = await _restaurantService.GetByOwnerIdAsync(ownerId);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result!.OwnerId, Is.EqualTo(ownerId));
        Assert.That(result.Name, Is.EqualTo("Taco Heaven"));
    }

    [Test]
    public async Task GetByOwnerIdAsync_WhenNotFound_ReturnsNull()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        _restaurantRepositoryMock.Setup(repo => repo.GetByOwnerIdAsync(ownerId)).ReturnsAsync((RestaurantEntity?)null);

        // Act
        var result = await _restaurantService.GetByOwnerIdAsync(ownerId);

        // Assert
        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task CreateAsync_SetsInitialValuesAndReturnsDto()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var createDto = new CreateRestaurantDto
        {
            Name = "  Fresh Bites  ",
            Address = "  12 Food Street  ",
            CuisineType = "  Healthy  "
        };

        _restaurantRepositoryMock.Setup(repo => repo.CreateAsync(It.IsAny<RestaurantEntity>()))
            .ReturnsAsync((RestaurantEntity r) => r);

        // Act
        var result = await _restaurantService.CreateAsync(ownerId, createDto);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.OwnerId, Is.EqualTo(ownerId));
        Assert.That(result.Name, Is.EqualTo("Fresh Bites"));
        Assert.That(result.Address, Is.EqualTo("12 Food Street"));
        Assert.That(result.CuisineType, Is.EqualTo("Healthy"));
        Assert.That(result.IsApproved, Is.False);

        _restaurantRepositoryMock.Verify(repo => repo.CreateAsync(It.Is<RestaurantEntity>(r =>
            r.OwnerId == ownerId &&
            r.Name == "Fresh Bites" &&
            r.Address == "12 Food Street" &&
            r.CuisineType == "Healthy" &&
            !r.IsApproved
        )), Times.Once);
    }

    [Test]
    public async Task ApproveRestaurantAsync_WhenFound_ReturnsUpdatedDto()
    {
        // Arrange
        var restaurantId = Guid.NewGuid();
        var updatedEntity = new RestaurantEntity
        {
            Id = restaurantId,
            OwnerId = Guid.NewGuid(),
            Name = "Sushi Express",
            Address = "88 Sea Rd",
            CuisineType = "Japanese",
            IsApproved = true
        };

        _restaurantRepositoryMock.Setup(repo => repo.UpdateApprovalStatusAsync(restaurantId, true)).ReturnsAsync(updatedEntity);

        // Act
        var result = await _restaurantService.ApproveRestaurantAsync(restaurantId, true);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Id, Is.EqualTo(restaurantId));
        Assert.That(result.IsApproved, Is.True);
        _restaurantRepositoryMock.Verify(repo => repo.UpdateApprovalStatusAsync(restaurantId, true), Times.Once);
    }

    [Test]
    public async Task ApproveRestaurantAsync_WhenNotFound_ReturnsNull()
    {
        // Arrange
        var restaurantId = Guid.NewGuid();
        _restaurantRepositoryMock.Setup(repo => repo.UpdateApprovalStatusAsync(restaurantId, false)).ReturnsAsync((RestaurantEntity?)null);

        // Act
        var result = await _restaurantService.ApproveRestaurantAsync(restaurantId, false);

        // Assert
        Assert.That(result, Is.Null);
    }
}
