using System.Security.Claims;
using BE.Controllers;
using BE.Models;
using BE.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;

namespace BE.Tests.Controllers;

[TestFixture]
public class MenuControllerTests
{
    private Mock<IMenuService> _menuServiceMock;
    private Mock<IRestaurantService> _restaurantServiceMock;
    private MenuController _controller;

    [SetUp]
    public void Setup()
    {
        _menuServiceMock = new Mock<IMenuService>();
        _restaurantServiceMock = new Mock<IRestaurantService>();
        _controller = new MenuController(_menuServiceMock.Object, _restaurantServiceMock.Object);
    }

    private void SetUserContext(Guid userId, string role)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Role, role)
        };
        var identity = new ClaimsIdentity(claims, "TestAuthType");
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
        };
    }

    #region Get Tests

    [Test]
    public async Task GetByRestaurant_ReturnsOkWithList()
    {
        // Arrange
        var restaurantId = Guid.NewGuid();
        var items = new List<MenuItemDto> { new MenuItemDto { Id = Guid.NewGuid(), Name = "Burger" } };
        _menuServiceMock.Setup(s => s.GetByRestaurantIdAsync(restaurantId, false)).ReturnsAsync(items);

        // Act
        var result = await _controller.GetByRestaurant(restaurantId, false);

        // Assert
        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
        var okResult = (OkObjectResult)result.Result!;
        Assert.That(okResult.Value, Is.SameAs(items));
    }

    [Test]
    public async Task GetById_WhenNotFound_ReturnsNotFound()
    {
        // Arrange
        var id = Guid.NewGuid();
        _menuServiceMock.Setup(s => s.GetByIdAsync(id)).ReturnsAsync((MenuItemDto?)null);

        // Act
        var result = await _controller.GetById(id);

        // Assert
        Assert.That(result.Result, Is.InstanceOf<NotFoundObjectResult>());
    }

    [Test]
    public async Task GetById_WhenFound_ReturnsOkWithDto()
    {
        // Arrange
        var id = Guid.NewGuid();
        var item = new MenuItemDto { Id = id, Name = "Pizza" };
        _menuServiceMock.Setup(s => s.GetByIdAsync(id)).ReturnsAsync(item);

        // Act
        var result = await _controller.GetById(id);

        // Assert
        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
        var okResult = (OkObjectResult)result.Result!;
        Assert.That(okResult.Value, Is.SameAs(item));
    }

    #endregion

    #region Create Tests

    [Test]
    public async Task Create_WhenModelStateInvalid_ReturnsBadRequest()
    {
        // Arrange
        _controller.ModelState.AddModelError("Name", "Required");
        var result = await _controller.Create(new CreateMenuItemDto());

        // Assert
        Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
    }

    [Test]
    public async Task Create_WhenUnauthenticated_ReturnsUnauthorized()
    {
        // Arrange
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity()) }
        };

        // Act
        var result = await _controller.Create(new CreateMenuItemDto());

        // Assert
        Assert.That(result.Result, Is.InstanceOf<UnauthorizedResult>());
    }

    [Test]
    public async Task Create_WhenRestaurantNotFoundOrNotOwner_ReturnsForbid()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        SetUserContext(ownerId, "Hotel");
        var restaurantId = Guid.NewGuid();
        var createDto = new CreateMenuItemDto { RestaurantId = restaurantId, Name = "Salad" };

        var otherRestaurant = new RestaurantDto { Id = restaurantId, OwnerId = Guid.NewGuid() };
        _restaurantServiceMock.Setup(s => s.GetByIdAsync(restaurantId)).ReturnsAsync(otherRestaurant);

        // Act
        var result = await _controller.Create(createDto);

        // Assert
        Assert.That(result.Result, Is.InstanceOf<ForbidResult>());
    }

    [Test]
    public async Task Create_WhenValid_ReturnsCreatedAtAction()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        SetUserContext(ownerId, "Hotel");
        var restaurantId = Guid.NewGuid();
        var createDto = new CreateMenuItemDto { RestaurantId = restaurantId, Name = "Salad", Price = 150 };
        var restaurant = new RestaurantDto { Id = restaurantId, OwnerId = ownerId };
        var createdItem = new MenuItemDto { Id = Guid.NewGuid(), RestaurantId = restaurantId, Name = "Salad", Price = 150 };

        _restaurantServiceMock.Setup(s => s.GetByIdAsync(restaurantId)).ReturnsAsync(restaurant);
        _menuServiceMock.Setup(s => s.CreateAsync(createDto)).ReturnsAsync(createdItem);

        // Act
        var result = await _controller.Create(createDto);

        // Assert
        Assert.That(result.Result, Is.InstanceOf<CreatedAtActionResult>());
        var createdResult = (CreatedAtActionResult)result.Result!;
        Assert.That(createdResult.Value, Is.SameAs(createdItem));
    }

    #endregion

    #region Update Tests

    [Test]
    public async Task Update_WhenModelStateInvalid_ReturnsBadRequest()
    {
        // Arrange
        _controller.ModelState.AddModelError("Name", "Required");
        var result = await _controller.Update(Guid.NewGuid(), new UpdateMenuItemDto());

        // Assert
        Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
    }

    [Test]
    public async Task Update_WhenItemNotFound_ReturnsNotFound()
    {
        // Arrange
        var itemId = Guid.NewGuid();
        _menuServiceMock.Setup(s => s.GetByIdAsync(itemId)).ReturnsAsync((MenuItemDto?)null);

        // Act
        var result = await _controller.Update(itemId, new UpdateMenuItemDto());

        // Assert
        Assert.That(result.Result, Is.InstanceOf<NotFoundObjectResult>());
    }

    [Test]
    public async Task Update_WhenRestaurantOwnerMismatch_ReturnsForbid()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        SetUserContext(ownerId, "Hotel");
        var itemId = Guid.NewGuid();
        var restaurantId = Guid.NewGuid();
        var menuItem = new MenuItemDto { Id = itemId, RestaurantId = restaurantId };
        var restaurant = new RestaurantDto { Id = restaurantId, OwnerId = Guid.NewGuid() }; // Different owner

        _menuServiceMock.Setup(s => s.GetByIdAsync(itemId)).ReturnsAsync(menuItem);
        _restaurantServiceMock.Setup(s => s.GetByIdAsync(restaurantId)).ReturnsAsync(restaurant);

        // Act
        var result = await _controller.Update(itemId, new UpdateMenuItemDto { Name = "New Salad" });

        // Assert
        Assert.That(result.Result, Is.InstanceOf<ForbidResult>());
    }

    [Test]
    public async Task Update_WhenValid_ReturnsOkWithUpdatedDto()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        SetUserContext(ownerId, "Hotel");
        var itemId = Guid.NewGuid();
        var restaurantId = Guid.NewGuid();
        var menuItem = new MenuItemDto { Id = itemId, RestaurantId = restaurantId };
        var restaurant = new RestaurantDto { Id = restaurantId, OwnerId = ownerId };
        var updateDto = new UpdateMenuItemDto { Name = "New Salad", Price = 180 };
        var updatedItem = new MenuItemDto { Id = itemId, RestaurantId = restaurantId, Name = "New Salad", Price = 180 };

        _menuServiceMock.Setup(s => s.GetByIdAsync(itemId)).ReturnsAsync(menuItem);
        _restaurantServiceMock.Setup(s => s.GetByIdAsync(restaurantId)).ReturnsAsync(restaurant);
        _menuServiceMock.Setup(s => s.UpdateAsync(itemId, updateDto)).ReturnsAsync(updatedItem);

        // Act
        var result = await _controller.Update(itemId, updateDto);

        // Assert
        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
        var okResult = (OkObjectResult)result.Result!;
        Assert.That(okResult.Value, Is.SameAs(updatedItem));
    }

    #endregion

    #region Delete Tests

    [Test]
    public async Task Delete_WhenItemNotFound_ReturnsNotFound()
    {
        // Arrange
        var itemId = Guid.NewGuid();
        _menuServiceMock.Setup(s => s.GetByIdAsync(itemId)).ReturnsAsync((MenuItemDto?)null);

        // Act
        var result = await _controller.Delete(itemId);

        // Assert
        Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
    }

    [Test]
    public async Task Delete_WhenOwnerMismatch_ReturnsForbid()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        SetUserContext(ownerId, "Hotel");
        var itemId = Guid.NewGuid();
        var restaurantId = Guid.NewGuid();
        var menuItem = new MenuItemDto { Id = itemId, RestaurantId = restaurantId };
        var restaurant = new RestaurantDto { Id = restaurantId, OwnerId = Guid.NewGuid() };

        _menuServiceMock.Setup(s => s.GetByIdAsync(itemId)).ReturnsAsync(menuItem);
        _restaurantServiceMock.Setup(s => s.GetByIdAsync(restaurantId)).ReturnsAsync(restaurant);

        // Act
        var result = await _controller.Delete(itemId);

        // Assert
        Assert.That(result, Is.InstanceOf<ForbidResult>());
    }

    [Test]
    public async Task Delete_WhenValid_ReturnsOk()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        SetUserContext(ownerId, "Hotel");
        var itemId = Guid.NewGuid();
        var restaurantId = Guid.NewGuid();
        var menuItem = new MenuItemDto { Id = itemId, RestaurantId = restaurantId };
        var restaurant = new RestaurantDto { Id = restaurantId, OwnerId = ownerId };

        _menuServiceMock.Setup(s => s.GetByIdAsync(itemId)).ReturnsAsync(menuItem);
        _restaurantServiceMock.Setup(s => s.GetByIdAsync(restaurantId)).ReturnsAsync(restaurant);
        _menuServiceMock.Setup(s => s.DeleteAsync(itemId)).ReturnsAsync(true);

        // Act
        var result = await _controller.Delete(itemId);

        // Assert
        Assert.That(result, Is.InstanceOf<OkObjectResult>());
        _menuServiceMock.Verify(s => s.DeleteAsync(itemId), Times.Once);
    }

    #endregion
}
