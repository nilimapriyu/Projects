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
public class RestaurantsControllerTests
{
    private Mock<IRestaurantService> _restaurantServiceMock;
    private RestaurantsController _controller;

    [SetUp]
    public void Setup()
    {
        _restaurantServiceMock = new Mock<IRestaurantService>();
        _controller = new RestaurantsController(_restaurantServiceMock.Object);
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

    #region GetAll Tests

    [Test]
    public async Task GetAll_WhenIncludePendingIsTrueAndUserIsNotAdmin_ReturnsForbid()
    {
        // Arrange
        SetUserContext(Guid.NewGuid(), "User");

        // Act
        var result = await _controller.GetAll(includePending: true);

        // Assert
        Assert.That(result.Result, Is.InstanceOf<ForbidResult>());
    }

    [Test]
    public async Task GetAll_WhenIncludePendingIsTrueAndUserIsAdmin_ReturnsOkWithList()
    {
        // Arrange
        SetUserContext(Guid.NewGuid(), "Admin");
        var list = new List<RestaurantDto> { new RestaurantDto { Id = Guid.NewGuid(), Name = "R1" } };
        _restaurantServiceMock.Setup(s => s.GetAllAsync(true)).ReturnsAsync(list);

        // Act
        var result = await _controller.GetAll(includePending: true);

        // Assert
        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
        var okResult = (OkObjectResult)result.Result!;
        Assert.That(okResult.Value, Is.SameAs(list));
    }

    [Test]
    public async Task GetAll_WhenIncludePendingIsFalse_ReturnsOkWithList()
    {
        // Arrange
        var list = new List<RestaurantDto> { new RestaurantDto { Id = Guid.NewGuid(), Name = "R1" } };
        _restaurantServiceMock.Setup(s => s.GetAllAsync(false)).ReturnsAsync(list);

        // Act
        var result = await _controller.GetAll(includePending: false);

        // Assert
        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
    }

    #endregion

    #region GetById & GetMyRestaurant Tests

    [Test]
    public async Task GetById_WhenNotFound_ReturnsNotFound()
    {
        // Arrange
        var id = Guid.NewGuid();
        _restaurantServiceMock.Setup(s => s.GetByIdAsync(id)).ReturnsAsync((RestaurantDto?)null);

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
        var dto = new RestaurantDto { Id = id, Name = "Diner" };
        _restaurantServiceMock.Setup(s => s.GetByIdAsync(id)).ReturnsAsync(dto);

        // Act
        var result = await _controller.GetById(id);

        // Assert
        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
        var okResult = (OkObjectResult)result.Result!;
        Assert.That(okResult.Value, Is.SameAs(dto));
    }

    [Test]
    public async Task GetMyRestaurant_WhenUnauthenticated_ReturnsUnauthorized()
    {
        // Arrange
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity()) }
        };

        // Act
        var result = await _controller.GetMyRestaurant();

        // Assert
        Assert.That(result.Result, Is.InstanceOf<UnauthorizedResult>());
    }

    [Test]
    public async Task GetMyRestaurant_WhenNotFound_ReturnsNotFound()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        SetUserContext(ownerId, "Hotel");
        _restaurantServiceMock.Setup(s => s.GetByOwnerIdAsync(ownerId)).ReturnsAsync((RestaurantDto?)null);

        // Act
        var result = await _controller.GetMyRestaurant();

        // Assert
        Assert.That(result.Result, Is.InstanceOf<NotFoundObjectResult>());
    }

    [Test]
    public async Task GetMyRestaurant_WhenFound_ReturnsOkWithDto()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        SetUserContext(ownerId, "Hotel");
        var dto = new RestaurantDto { Id = Guid.NewGuid(), OwnerId = ownerId, Name = "My Restro" };
        _restaurantServiceMock.Setup(s => s.GetByOwnerIdAsync(ownerId)).ReturnsAsync(dto);

        // Act
        var result = await _controller.GetMyRestaurant();

        // Assert
        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
        var okResult = (OkObjectResult)result.Result!;
        Assert.That(okResult.Value, Is.SameAs(dto));
    }

    #endregion

    #region Create & Approve Tests

    [Test]
    public async Task Create_WhenModelStateInvalid_ReturnsBadRequest()
    {
        // Arrange
        _controller.ModelState.AddModelError("Name", "Required");
        var result = await _controller.Create(new CreateRestaurantDto());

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
        var result = await _controller.Create(new CreateRestaurantDto { Name = "New Place" });

        // Assert
        Assert.That(result.Result, Is.InstanceOf<UnauthorizedResult>());
    }

    [Test]
    public async Task Create_WhenOwnerAlreadyHasRestaurant_ReturnsBadRequest()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        SetUserContext(ownerId, "Hotel");
        var existing = new RestaurantDto { Id = Guid.NewGuid(), OwnerId = ownerId };
        _restaurantServiceMock.Setup(s => s.GetByOwnerIdAsync(ownerId)).ReturnsAsync(existing);

        // Act
        var result = await _controller.Create(new CreateRestaurantDto { Name = "Second Place" });

        // Assert
        Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
    }

    [Test]
    public async Task Create_WhenValid_ReturnsCreatedAtAction()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        SetUserContext(ownerId, "Hotel");
        var createDto = new CreateRestaurantDto { Name = "Fresh Grill", Address = "12 Rd", CuisineType = "BBQ" };
        var createdDto = new RestaurantDto { Id = Guid.NewGuid(), OwnerId = ownerId, Name = "Fresh Grill" };

        _restaurantServiceMock.Setup(s => s.GetByOwnerIdAsync(ownerId)).ReturnsAsync((RestaurantDto?)null);
        _restaurantServiceMock.Setup(s => s.CreateAsync(ownerId, createDto)).ReturnsAsync(createdDto);

        // Act
        var result = await _controller.Create(createDto);

        // Assert
        Assert.That(result.Result, Is.InstanceOf<CreatedAtActionResult>());
        var createdResult = (CreatedAtActionResult)result.Result!;
        Assert.That(createdResult.Value, Is.SameAs(createdDto));
    }

    [Test]
    public async Task Approve_WhenNotFound_ReturnsNotFound()
    {
        // Arrange
        var restaurantId = Guid.NewGuid();
        _restaurantServiceMock.Setup(s => s.ApproveRestaurantAsync(restaurantId, true)).ReturnsAsync((RestaurantDto?)null);

        // Act
        var result = await _controller.Approve(restaurantId, true);

        // Assert
        Assert.That(result.Result, Is.InstanceOf<NotFoundObjectResult>());
    }

    [Test]
    public async Task Approve_WhenFound_ReturnsOkWithDto()
    {
        // Arrange
        var restaurantId = Guid.NewGuid();
        var dto = new RestaurantDto { Id = restaurantId, IsApproved = true };
        _restaurantServiceMock.Setup(s => s.ApproveRestaurantAsync(restaurantId, true)).ReturnsAsync(dto);

        // Act
        var result = await _controller.Approve(restaurantId, true);

        // Assert
        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
        var okResult = (OkObjectResult)result.Result!;
        Assert.That(okResult.Value, Is.SameAs(dto));
    }

    #endregion
}
