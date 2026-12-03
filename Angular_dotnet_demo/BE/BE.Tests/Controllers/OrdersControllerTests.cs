using System.Security.Claims;
using BE.Common;
using BE.Controllers;
using BE.Models;
using BE.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;

namespace BE.Tests.Controllers;

[TestFixture]
public class OrdersControllerTests
{
    private Mock<IOrderService> _orderServiceMock;
    private Mock<IRestaurantService> _restaurantServiceMock;
    private OrdersController _controller;

    [SetUp]
    public void Setup()
    {
        _orderServiceMock = new Mock<IOrderService>();
        _restaurantServiceMock = new Mock<IRestaurantService>();
        _controller = new OrdersController(_orderServiceMock.Object, _restaurantServiceMock.Object);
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

    #region GetMyOrders Tests

    [Test]
    public async Task GetMyOrders_WhenUserRole_CallsGetByCustomerId()
    {
        // Arrange
        var userId = Guid.NewGuid();
        SetUserContext(userId, "User");
        var orders = new List<OrderDto> { new OrderDto { Id = Guid.NewGuid(), CustomerId = userId } };
        _orderServiceMock.Setup(s => s.GetByCustomerIdAsync(userId)).ReturnsAsync(orders);

        // Act
        var result = await _controller.GetMyOrders();

        // Assert
        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
        var okResult = (OkObjectResult)result.Result!;
        Assert.That(okResult.Value, Is.SameAs(orders));
    }

    [Test]
    public async Task GetMyOrders_WhenHotelRoleAndHasRestaurant_CallsGetByRestaurantId()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var restaurantId = Guid.NewGuid();
        SetUserContext(ownerId, "Hotel");

        _restaurantServiceMock.Setup(s => s.GetByOwnerIdAsync(ownerId))
            .ReturnsAsync(new RestaurantDto { Id = restaurantId, OwnerId = ownerId });

        var orders = new List<OrderDto> { new OrderDto { Id = Guid.NewGuid(), RestaurantId = restaurantId } };
        _orderServiceMock.Setup(s => s.GetByRestaurantIdAsync(restaurantId)).ReturnsAsync(orders);

        // Act
        var result = await _controller.GetMyOrders();

        // Assert
        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
        var okResult = (OkObjectResult)result.Result!;
        Assert.That(okResult.Value, Is.SameAs(orders));
    }

    [Test]
    public async Task GetMyOrders_WhenHotelRoleAndNoRestaurant_ReturnsEmptyList()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        SetUserContext(ownerId, "Hotel");
        _restaurantServiceMock.Setup(s => s.GetByOwnerIdAsync(ownerId)).ReturnsAsync((RestaurantDto?)null);

        // Act
        var result = await _controller.GetMyOrders();

        // Assert
        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
    }

    [Test]
    public async Task GetMyOrders_WhenDeliveryPartnerRole_CallsGetByDeliveryPartnerId()
    {
        // Arrange
        var partnerId = Guid.NewGuid();
        SetUserContext(partnerId, "DeliveryPartner");
        var orders = new List<OrderDto> { new OrderDto { Id = Guid.NewGuid(), DeliveryPartnerId = partnerId } };
        _orderServiceMock.Setup(s => s.GetByDeliveryPartnerIdAsync(partnerId)).ReturnsAsync(orders);

        // Act
        var result = await _controller.GetMyOrders();

        // Assert
        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
    }

    [Test]
    public async Task GetMyOrders_WhenAdminRole_CallsGetAllOrders()
    {
        // Arrange
        SetUserContext(Guid.NewGuid(), "Admin");
        var orders = new List<OrderDto> { new OrderDto { Id = Guid.NewGuid() } };
        _orderServiceMock.Setup(s => s.GetAllOrdersAsync()).ReturnsAsync(orders);

        // Act
        var result = await _controller.GetMyOrders();

        // Assert
        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
    }

    [Test]
    public async Task GetMyOrders_WhenUnknownRole_ReturnsForbid()
    {
        // Arrange
        SetUserContext(Guid.NewGuid(), "UnknownRole");

        // Act
        var result = await _controller.GetMyOrders();

        // Assert
        Assert.That(result.Result, Is.InstanceOf<ForbidResult>());
    }

    #endregion

    #region GetById Tests

    [Test]
    public async Task GetById_WhenNotFound_ReturnsNotFound()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        _orderServiceMock.Setup(s => s.GetByIdAsync(orderId)).ReturnsAsync((OrderDto?)null);

        // Act
        var result = await _controller.GetById(orderId);

        // Assert
        Assert.That(result.Result, Is.InstanceOf<NotFoundObjectResult>());
    }

    [Test]
    public async Task GetById_WhenUserRoleAndNotCustomer_ReturnsForbid()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var currentUserId = Guid.NewGuid();
        SetUserContext(currentUserId, "User");

        var order = new OrderDto { Id = orderId, CustomerId = Guid.NewGuid() };
        _orderServiceMock.Setup(s => s.GetByIdAsync(orderId)).ReturnsAsync(order);

        // Act
        var result = await _controller.GetById(orderId);

        // Assert
        Assert.That(result.Result, Is.InstanceOf<ForbidResult>());
    }

    [Test]
    public async Task GetById_WhenHotelRoleAndNotOwner_ReturnsForbid()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var currentUserId = Guid.NewGuid();
        SetUserContext(currentUserId, "Hotel");

        var order = new OrderDto { Id = orderId, RestaurantId = Guid.NewGuid() };
        _orderServiceMock.Setup(s => s.GetByIdAsync(orderId)).ReturnsAsync(order);
        _restaurantServiceMock.Setup(s => s.GetByOwnerIdAsync(currentUserId))
            .ReturnsAsync(new RestaurantDto { Id = Guid.NewGuid(), OwnerId = currentUserId });

        // Act
        var result = await _controller.GetById(orderId);

        // Assert
        Assert.That(result.Result, Is.InstanceOf<ForbidResult>());
    }

    [Test]
    public async Task GetById_WhenValidUser_ReturnsOkWithDto()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var currentUserId = Guid.NewGuid();
        SetUserContext(currentUserId, "User");

        var order = new OrderDto { Id = orderId, CustomerId = currentUserId };
        _orderServiceMock.Setup(s => s.GetByIdAsync(orderId)).ReturnsAsync(order);

        // Act
        var result = await _controller.GetById(orderId);

        // Assert
        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
        var okResult = (OkObjectResult)result.Result!;
        Assert.That(okResult.Value, Is.SameAs(order));
    }

    #endregion

    #region Create & Claim & UpdateStatus Tests

    [Test]
    public async Task Create_WhenModelStateInvalid_ReturnsBadRequest()
    {
        // Arrange
        _controller.ModelState.AddModelError("RestaurantId", "Required");
        var result = await _controller.Create(new OrderCreationDto());

        // Assert
        Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
    }

    [Test]
    public async Task Create_WhenServiceReturnsNull_ReturnsBadRequest()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        SetUserContext(customerId, "User");
        var createDto = new OrderCreationDto { RestaurantId = Guid.NewGuid() };

        _orderServiceMock.Setup(s => s.CreateAsync(customerId, createDto)).ReturnsAsync((OrderDto?)null);

        // Act
        var result = await _controller.Create(createDto);

        // Assert
        Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
    }

    [Test]
    public async Task Create_WhenValid_ReturnsCreatedAtAction()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        SetUserContext(customerId, "User");
        var createDto = new OrderCreationDto { RestaurantId = Guid.NewGuid() };
        var createdOrder = new OrderDto { Id = Guid.NewGuid(), CustomerId = customerId };

        _orderServiceMock.Setup(s => s.CreateAsync(customerId, createDto)).ReturnsAsync(createdOrder);

        // Act
        var result = await _controller.Create(createDto);

        // Assert
        Assert.That(result.Result, Is.InstanceOf<CreatedAtActionResult>());
        var createdResult = (CreatedAtActionResult)result.Result!;
        Assert.That(createdResult.Value, Is.SameAs(createdOrder));
    }

    [Test]
    public async Task ClaimOrder_WhenClaimFails_ReturnsBadRequest()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var partnerId = Guid.NewGuid();
        SetUserContext(partnerId, "DeliveryPartner");

        _orderServiceMock.Setup(s => s.ClaimOrderAsync(orderId, partnerId)).ReturnsAsync((OrderDto?)null);

        // Act
        var result = await _controller.ClaimOrder(orderId);

        // Assert
        Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
    }

    [Test]
    public async Task ClaimOrder_WhenSuccessful_ReturnsOkWithDto()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var partnerId = Guid.NewGuid();
        SetUserContext(partnerId, "DeliveryPartner");

        var order = new OrderDto { Id = orderId, DeliveryPartnerId = partnerId, Status = OrderStatus.OutForDelivery };
        _orderServiceMock.Setup(s => s.ClaimOrderAsync(orderId, partnerId)).ReturnsAsync(order);

        // Act
        var result = await _controller.ClaimOrder(orderId);

        // Assert
        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
        var okResult = (OkObjectResult)result.Result!;
        Assert.That(okResult.Value, Is.SameAs(order));
    }

    [Test]
    public async Task UpdateStatus_WhenOrderNotFound_ReturnsNotFound()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        _orderServiceMock.Setup(s => s.GetByIdAsync(orderId)).ReturnsAsync((OrderDto?)null);

        // Act
        var result = await _controller.UpdateStatus(orderId, "Preparing");

        // Assert
        Assert.That(result.Result, Is.InstanceOf<NotFoundObjectResult>());
    }

    [Test]
    public async Task UpdateStatus_WhenHotelSetsInvalidStatus_ReturnsBadRequest()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var ownerId = Guid.NewGuid();
        var restaurantId = Guid.NewGuid();
        SetUserContext(ownerId, "Hotel");

        var order = new OrderDto { Id = orderId, RestaurantId = restaurantId };
        _orderServiceMock.Setup(s => s.GetByIdAsync(orderId)).ReturnsAsync(order);
        _restaurantServiceMock.Setup(s => s.GetByOwnerIdAsync(ownerId))
            .ReturnsAsync(new RestaurantDto { Id = restaurantId, OwnerId = ownerId });

        // Act
        var result = await _controller.UpdateStatus(orderId, "Delivered");

        // Assert
        Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
    }

    [Test]
    public async Task UpdateStatus_WhenValidHotelUpdate_ReturnsOk()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var ownerId = Guid.NewGuid();
        var restaurantId = Guid.NewGuid();
        SetUserContext(ownerId, "Hotel");

        var order = new OrderDto { Id = orderId, RestaurantId = restaurantId, Status = OrderStatus.Preparing };
        _orderServiceMock.Setup(s => s.GetByIdAsync(orderId)).ReturnsAsync(order);
        _restaurantServiceMock.Setup(s => s.GetByOwnerIdAsync(ownerId))
            .ReturnsAsync(new RestaurantDto { Id = restaurantId, OwnerId = ownerId });
        _orderServiceMock.Setup(s => s.UpdateStatusAsync(orderId, "Preparing")).ReturnsAsync(order);

        // Act
        var result = await _controller.UpdateStatus(orderId, "Preparing");

        // Assert
        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
    }

    #endregion

    #region Export, Invoice, Paging Tests

    [Test]
    public async Task DownloadInvoice_WhenInvoiceFound_ReturnsFileResult()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var bytes = new byte[] { 1, 2, 3 };
        _orderServiceMock.Setup(s => s.GenerateOrderInvoiceAsync(orderId)).ReturnsAsync(bytes);

        // Act
        var result = await _controller.DownloadInvoice(orderId);

        // Assert
        Assert.That(result, Is.InstanceOf<FileContentResult>());
        var fileResult = (FileContentResult)result;
        Assert.That(fileResult.ContentType, Is.EqualTo("text/html"));
    }

    [Test]
    public async Task DownloadInvoice_WhenNotFound_ReturnsNotFound()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        _orderServiceMock.Setup(s => s.GenerateOrderInvoiceAsync(orderId)).ReturnsAsync((byte[]?)null);

        // Act
        var result = await _controller.DownloadInvoice(orderId);

        // Assert
        Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
    }

    [Test]
    public async Task ExportAllOrdersCsv_ReturnsFileResult()
    {
        // Arrange
        var bytes = new byte[] { 1, 2, 3 };
        _orderServiceMock.Setup(s => s.ExportOrdersToCsvAsync()).ReturnsAsync(bytes);

        // Act
        var result = await _controller.ExportAllOrdersCsv();

        // Assert
        Assert.That(result, Is.InstanceOf<FileContentResult>());
        var fileResult = (FileContentResult)result;
        Assert.That(fileResult.ContentType, Is.EqualTo("text/csv"));
    }

    [Test]
    public async Task GetPagedOrders_ReturnsOkWithPagedResult()
    {
        // Arrange
        var paged = new PagedResult<OrderDto> { Items = new List<OrderDto>(), TotalCount = 10, PageNumber = 1, PageSize = 10 };
        _orderServiceMock.Setup(s => s.GetPagedOrdersAsync(1, 10)).ReturnsAsync(paged);

        // Act
        var result = await _controller.GetPagedOrders(1, 10);

        // Assert
        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
    }

    [Test]
    public async Task GetOrdersByStatus_WhenUserRole_ReturnsFilteredUserOrders()
    {
        // Arrange
        var userId = Guid.NewGuid();
        SetUserContext(userId, "User");
        var orders = new List<OrderDto>
        {
            new OrderDto { Id = Guid.NewGuid(), CustomerId = userId, Status = OrderStatus.Placed },
            new OrderDto { Id = Guid.NewGuid(), CustomerId = userId, Status = OrderStatus.Delivered }
        };
        _orderServiceMock.Setup(s => s.GetByCustomerIdAsync(userId)).ReturnsAsync(orders);

        // Act
        var result = await _controller.GetOrdersByStatus("Placed");

        // Assert
        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
        var okResult = (OkObjectResult)result.Result!;
        var filtered = (IEnumerable<OrderDto>)okResult.Value!;
        Assert.That(filtered.Count(), Is.EqualTo(1));
        Assert.That(filtered.First().Status, Is.EqualTo(OrderStatus.Placed));
    }

    [Test]
    public async Task GetOrdersByStatus_WhenInvalidStatus_ReturnsBadRequest()
    {
        // Arrange
        var userId = Guid.NewGuid();
        SetUserContext(userId, "User");

        // Act
        var result = await _controller.GetOrdersByStatus("NotAValidStatus");

        // Assert
        Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
    }

    #endregion
}

