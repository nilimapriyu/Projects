using BE.Entities;
using BE.Models;
using BE.Repositories;
using BE.Services;
using Moq;
using NUnit.Framework;

namespace BE.Tests;

[TestFixture]
public class MenuServiceTests
{
    private Mock<IMenuRepository> _menuRepositoryMock;
    private MenuService _menuService;

    [SetUp]
    public void Setup()
    {
        _menuRepositoryMock = new Mock<IMenuRepository>();
        _menuService = new MenuService(_menuRepositoryMock.Object);
    }

    [Test]
    public async Task GetByRestaurantIdAsync_ReturnsMappedMenuItemDtos()
    {
        // Arrange
        var restaurantId = Guid.NewGuid();
        var menuItems = new List<MenuItemEntity>
        {
            new MenuItemEntity
            {
                Id = Guid.NewGuid(),
                RestaurantId = restaurantId,
                Name = "Margherita Pizza",
                Description = "Cheese & Tomato",
                Price = 250.00m,
                IsAvailable = true
            },
            new MenuItemEntity
            {
                Id = Guid.NewGuid(),
                RestaurantId = restaurantId,
                Name = "Garlic Bread",
                Description = "Toasted with herbs",
                Price = 120.00m,
                IsAvailable = false
            }
        };

        _menuRepositoryMock.Setup(repo => repo.GetByRestaurantIdAsync(restaurantId, false))
            .ReturnsAsync(menuItems);

        // Act
        var result = (await _menuService.GetByRestaurantIdAsync(restaurantId, onlyAvailable: false)).ToList();

        // Assert
        Assert.That(result.Count, Is.EqualTo(2));
        Assert.That(result[0].Name, Is.EqualTo("Margherita Pizza"));
        Assert.That(result[0].Price, Is.EqualTo(250.00m));
        Assert.That(result[0].IsAvailable, Is.True);
        Assert.That(result[1].Name, Is.EqualTo("Garlic Bread"));
        Assert.That(result[1].IsAvailable, Is.False);

        _menuRepositoryMock.Verify(repo => repo.GetByRestaurantIdAsync(restaurantId, false), Times.Once);
    }

    [Test]
    public async Task GetByIdAsync_WhenFound_ReturnsMappedDto()
    {
        // Arrange
        var itemId = Guid.NewGuid();
        var entity = new MenuItemEntity
        {
            Id = itemId,
            RestaurantId = Guid.NewGuid(),
            Name = "Pasta Alfredo",
            Description = "Creamy sauce",
            Price = 300.00m,
            IsAvailable = true
        };

        _menuRepositoryMock.Setup(repo => repo.GetByIdAsync(itemId)).ReturnsAsync(entity);

        // Act
        var result = await _menuService.GetByIdAsync(itemId);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Id, Is.EqualTo(itemId));
        Assert.That(result.Name, Is.EqualTo("Pasta Alfredo"));
        Assert.That(result.Description, Is.EqualTo("Creamy sauce"));
        Assert.That(result.Price, Is.EqualTo(300.00m));
        Assert.That(result.IsAvailable, Is.True);
    }

    [Test]
    public async Task GetByIdAsync_WhenNotFound_ReturnsNull()
    {
        // Arrange
        var itemId = Guid.NewGuid();
        _menuRepositoryMock.Setup(repo => repo.GetByIdAsync(itemId)).ReturnsAsync((MenuItemEntity?)null);

        // Act
        var result = await _menuService.GetByIdAsync(itemId);

        // Assert
        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task CreateAsync_SetsInitialValuesAndReturnsDto()
    {
        // Arrange
        var restaurantId = Guid.NewGuid();
        var createDto = new CreateMenuItemDto
        {
            RestaurantId = restaurantId,
            Name = "  Paneer Tikka  ",
            Description = "  Grilled cottage cheese  ",
            Price = 220.00m
        };

        _menuRepositoryMock.Setup(repo => repo.CreateAsync(It.IsAny<MenuItemEntity>()))
            .ReturnsAsync((MenuItemEntity item) => item);

        // Act
        var result = await _menuService.CreateAsync(createDto);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.RestaurantId, Is.EqualTo(restaurantId));
        Assert.That(result.Name, Is.EqualTo("Paneer Tikka"));
        Assert.That(result.Description, Is.EqualTo("Grilled cottage cheese"));
        Assert.That(result.Price, Is.EqualTo(220.00m));
        Assert.That(result.IsAvailable, Is.True);

        _menuRepositoryMock.Verify(repo => repo.CreateAsync(It.Is<MenuItemEntity>(m =>
            m.RestaurantId == restaurantId &&
            m.Name == "Paneer Tikka" &&
            m.Description == "Grilled cottage cheese" &&
            m.Price == 220.00m &&
            m.IsAvailable
        )), Times.Once);
    }

    [Test]
    public async Task UpdateAsync_WhenNotFound_ReturnsNull()
    {
        // Arrange
        var itemId = Guid.NewGuid();
        var updateDto = new UpdateMenuItemDto { Name = "Updated Name" };
        _menuRepositoryMock.Setup(repo => repo.GetByIdAsync(itemId)).ReturnsAsync((MenuItemEntity?)null);

        // Act
        var result = await _menuService.UpdateAsync(itemId, updateDto);

        // Assert
        Assert.That(result, Is.Null);
        _menuRepositoryMock.Verify(repo => repo.UpdateAsync(It.IsAny<MenuItemEntity>()), Times.Never);
    }

    [Test]
    public async Task UpdateAsync_WhenFound_UpdatesProvidedFieldsAndReturnsDto()
    {
        // Arrange
        var itemId = Guid.NewGuid();
        var existingEntity = new MenuItemEntity
        {
            Id = itemId,
            RestaurantId = Guid.NewGuid(),
            Name = "Original Name",
            Description = "Original Desc",
            Price = 100.00m,
            IsAvailable = true
        };

        var updateDto = new UpdateMenuItemDto
        {
            Name = "  Updated Name  ",
            Description = "  Updated Desc  ",
            Price = 150.00m,
            IsAvailable = false,
            Category = "  Desserts  ",
            IsVeg = false,
            ImageUrl = "  https://example.com/item.png  "
        };

        _menuRepositoryMock.Setup(repo => repo.GetByIdAsync(itemId)).ReturnsAsync(existingEntity);
        _menuRepositoryMock.Setup(repo => repo.UpdateAsync(existingEntity)).ReturnsAsync(existingEntity);

        // Act
        var result = await _menuService.UpdateAsync(itemId, updateDto);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Name, Is.EqualTo("Updated Name"));
        Assert.That(result.Description, Is.EqualTo("Updated Desc"));
        Assert.That(result.Price, Is.EqualTo(150.00m));
        Assert.That(result.IsAvailable, Is.False);
        Assert.That(result.Category, Is.EqualTo("Desserts"));
        Assert.That(result.IsVeg, Is.False);
        Assert.That(result.ImageUrl, Is.EqualTo("https://example.com/item.png"));

        _menuRepositoryMock.Verify(repo => repo.UpdateAsync(existingEntity), Times.Once);
    }

    [Test]
    public async Task DeleteAsync_CallsRepositoryAndReturnsResult()
    {
        // Arrange
        var itemId = Guid.NewGuid();
        _menuRepositoryMock.Setup(repo => repo.DeleteAsync(itemId)).ReturnsAsync(true);

        // Act
        var result = await _menuService.DeleteAsync(itemId);

        // Assert
        Assert.That(result, Is.True);
        _menuRepositoryMock.Verify(repo => repo.DeleteAsync(itemId), Times.Once);
    }
}
