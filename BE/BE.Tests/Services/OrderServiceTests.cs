using BE.Common;
using BE.Entities;
using BE.Models;
using BE.Repositories;
using BE.Services;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using System.Text;

namespace BE.Tests;

[TestFixture]
public class OrderServiceTests
{
    private Mock<IOrderRepository> _orderRepositoryMock;
    private Mock<IMenuRepository> _menuRepositoryMock;
    private Mock<IUserRepository> _userRepositoryMock;
    private Mock<ILogger<OrderService>> _loggerMock;
    private OrderService _orderService;

    [SetUp]
    public void Setup()
    {
        _orderRepositoryMock = new Mock<IOrderRepository>();
        _menuRepositoryMock = new Mock<IMenuRepository>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _loggerMock = new Mock<ILogger<OrderService>>();

        _orderService = new OrderService(
            _orderRepositoryMock.Object,
            _menuRepositoryMock.Object,
            _userRepositoryMock.Object,
            _loggerMock.Object
        );
    }

    private static OrderEntity CreateSampleOrder(Guid orderId, Guid customerId, Guid restaurantId)
    {
        return new OrderEntity
        {
            Id = orderId,
            CustomerId = customerId,
            RestaurantId = restaurantId,
            Status = OrderStatus.Placed,
            TotalAmount = 500.00m,
            DeliveryAddress = "456 Avenue",
            CreatedAt = DateTime.UtcNow,
            Customer = new UserEntity { Id = customerId, Name = "Alice", Email = "alice@test.com" },
            Restaurant = new RestaurantEntity { Id = restaurantId, Name = "Italian Bistro", Address = "12 Main St" },
            Items = new List<OrderItemEntity>
            {
                new OrderItemEntity
                {
                    Id = Guid.NewGuid(),
                    OrderId = orderId,
                    MenuItemId = Guid.NewGuid(),
                    Quantity = 2,
                    Price = 250.00m,
                    MenuItem = new MenuItemEntity { Name = "Pasta", Price = 250.00m }
                }
            }
        };
    }

    #region Query Methods Tests

    [Test]
    public async Task GetByIdAsync_WhenFound_ReturnsMappedOrderDto()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var entity = CreateSampleOrder(orderId, Guid.NewGuid(), Guid.NewGuid());
        _orderRepositoryMock.Setup(repo => repo.GetByIdAsync(orderId)).ReturnsAsync(entity);

        // Act
        var result = await _orderService.GetByIdAsync(orderId);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Id, Is.EqualTo(orderId));
        Assert.That(result.CustomerName, Is.EqualTo("Alice"));
        Assert.That(result.RestaurantName, Is.EqualTo("Italian Bistro"));
        Assert.That(result.TotalAmount, Is.EqualTo(500.00m));
        Assert.That(result.Items.Count, Is.EqualTo(1));
        Assert.That(result.Items[0].MenuItemName, Is.EqualTo("Pasta"));
    }

    [Test]
    public async Task GetByIdAsync_WhenNotFound_ReturnsNull()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        _orderRepositoryMock.Setup(repo => repo.GetByIdAsync(orderId)).ReturnsAsync((OrderEntity?)null);

        // Act
        var result = await _orderService.GetByIdAsync(orderId);

        // Assert
        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task GetByCustomerIdAsync_ReturnsMappedOrderDtos()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var orders = new List<OrderEntity>
        {
            CreateSampleOrder(Guid.NewGuid(), customerId, Guid.NewGuid())
        };

        _orderRepositoryMock.Setup(repo => repo.GetByCustomerIdAsync(customerId)).ReturnsAsync(orders);

        // Act
        var result = (await _orderService.GetByCustomerIdAsync(customerId)).ToList();

        // Assert
        Assert.That(result.Count, Is.EqualTo(1));
        Assert.That(result[0].CustomerId, Is.EqualTo(customerId));
    }

    [Test]
    public async Task GetByRestaurantIdAsync_ReturnsMappedOrderDtos()
    {
        // Arrange
        var restaurantId = Guid.NewGuid();
        var orders = new List<OrderEntity>
        {
            CreateSampleOrder(Guid.NewGuid(), Guid.NewGuid(), restaurantId)
        };

        _orderRepositoryMock.Setup(repo => repo.GetByRestaurantIdAsync(restaurantId)).ReturnsAsync(orders);

        // Act
        var result = (await _orderService.GetByRestaurantIdAsync(restaurantId)).ToList();

        // Assert
        Assert.That(result.Count, Is.EqualTo(1));
        Assert.That(result[0].RestaurantId, Is.EqualTo(restaurantId));
    }

    [Test]
    public async Task GetByDeliveryPartnerIdAsync_ReturnsMappedOrderDtos()
    {
        // Arrange
        var partnerId = Guid.NewGuid();
        var order = CreateSampleOrder(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        order.DeliveryPartnerId = partnerId;
        order.DeliveryPartner = new UserEntity { Id = partnerId, Name = "Rider Bob" };

        _orderRepositoryMock.Setup(repo => repo.GetByDeliveryPartnerIdAsync(partnerId)).ReturnsAsync(new List<OrderEntity> { order });

        // Act
        var result = (await _orderService.GetByDeliveryPartnerIdAsync(partnerId)).ToList();

        // Assert
        Assert.That(result.Count, Is.EqualTo(1));
        Assert.That(result[0].DeliveryPartnerId, Is.EqualTo(partnerId));
        Assert.That(result[0].DeliveryPartnerName, Is.EqualTo("Rider Bob"));
    }

    [Test]
    public async Task GetPendingDeliveriesAsync_ReturnsMappedOrderDtos()
    {
        // Arrange
        var orders = new List<OrderEntity>
        {
            CreateSampleOrder(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid())
        };
        _orderRepositoryMock.Setup(repo => repo.GetPendingDeliveriesAsync()).ReturnsAsync(orders);

        // Act
        var result = (await _orderService.GetPendingDeliveriesAsync()).ToList();

        // Assert
        Assert.That(result.Count, Is.EqualTo(1));
    }

    [Test]
    public async Task GetAllOrdersAsync_ReturnsMappedOrderDtos()
    {
        // Arrange
        var orders = new List<OrderEntity>
        {
            CreateSampleOrder(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid())
        };
        _orderRepositoryMock.Setup(repo => repo.GetAllAsync()).ReturnsAsync(orders);

        // Act
        var result = (await _orderService.GetAllOrdersAsync()).ToList();

        // Assert
        Assert.That(result.Count, Is.EqualTo(1));
    }

    #endregion

    #region CreateAsync Tests

    [Test]
    public async Task CreateAsync_WhenMenuItemNotFoundOrUnavailable_ReturnsNull()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var restaurantId = Guid.NewGuid();
        var menuItemId = Guid.NewGuid();

        var orderCreationDto = new OrderCreationDto
        {
            RestaurantId = restaurantId,
            DeliveryAddress = "123 Street",
            Items = new List<OrderItemCreationDto>
            {
                new OrderItemCreationDto { MenuItemId = menuItemId, Quantity = 2 }
            }
        };

        _menuRepositoryMock.Setup(repo => repo.GetByIdAsync(menuItemId)).ReturnsAsync((MenuItemEntity?)null);

        // Act
        var result = await _orderService.CreateAsync(customerId, orderCreationDto);

        // Assert
        Assert.That(result, Is.Null);
        _orderRepositoryMock.Verify(repo => repo.CreateAsync(It.IsAny<OrderEntity>()), Times.Never);
    }

    [Test]
    public async Task CreateAsync_WhenMenuItemBelongsToDifferentRestaurant_ReturnsNull()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var restaurantId = Guid.NewGuid();
        var menuItemId = Guid.NewGuid();

        var orderCreationDto = new OrderCreationDto
        {
            RestaurantId = restaurantId,
            DeliveryAddress = "123 Street",
            Items = new List<OrderItemCreationDto>
            {
                new OrderItemCreationDto { MenuItemId = menuItemId, Quantity = 1 }
            }
        };

        var menuItem = new MenuItemEntity
        {
            Id = menuItemId,
            RestaurantId = Guid.NewGuid(), // Different restaurant
            Price = 100,
            IsAvailable = true
        };

        _menuRepositoryMock.Setup(repo => repo.GetByIdAsync(menuItemId)).ReturnsAsync(menuItem);

        // Act
        var result = await _orderService.CreateAsync(customerId, orderCreationDto);

        // Assert
        Assert.That(result, Is.Null);
        _orderRepositoryMock.Verify(repo => repo.CreateAsync(It.IsAny<OrderEntity>()), Times.Never);
    }

    [Test]
    public async Task CreateAsync_WhenValid_CalculatesTotalAndCreatesOrder()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var restaurantId = Guid.NewGuid();
        var menuItemId = Guid.NewGuid();

        var orderCreationDto = new OrderCreationDto
        {
            RestaurantId = restaurantId,
            DeliveryAddress = "  123 Green Valley  ",
            Items = new List<OrderItemCreationDto>
            {
                new OrderItemCreationDto { MenuItemId = menuItemId, Quantity = 3 }
            }
        };

        var menuItem = new MenuItemEntity
        {
            Id = menuItemId,
            RestaurantId = restaurantId,
            Name = "Burger",
            Price = 150.00m,
            IsAvailable = true
        };

        _menuRepositoryMock.Setup(repo => repo.GetByIdAsync(menuItemId)).ReturnsAsync(menuItem);

        OrderEntity? savedOrder = null;
        _orderRepositoryMock.Setup(repo => repo.CreateAsync(It.IsAny<OrderEntity>()))
            .Callback<OrderEntity>(o => savedOrder = o)
            .ReturnsAsync((OrderEntity o) => o);

        _orderRepositoryMock.Setup(repo => repo.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync(() => savedOrder != null ? CreateSampleOrder(savedOrder.Id, customerId, restaurantId) : null);

        // Act
        var result = await _orderService.CreateAsync(customerId, orderCreationDto);

        // Assert
        Assert.That(result, Is.Not.Null);
        _orderRepositoryMock.Verify(repo => repo.CreateAsync(It.Is<OrderEntity>(o =>
            o.CustomerId == customerId &&
            o.RestaurantId == restaurantId &&
            o.TotalAmount == 450.00m &&
            o.DeliveryAddress == "123 Green Valley" &&
            o.Status == OrderStatus.Placed &&
            o.Items.Count == 1
        )), Times.Once);
    }

    #endregion

    #region ClaimOrderAsync & UpdateStatusAsync Tests

    [Test]
    public async Task ClaimOrderAsync_WhenOrderNotFoundOrAlreadyClaimed_ReturnsNull()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var partnerId = Guid.NewGuid();
        var claimedOrder = CreateSampleOrder(orderId, Guid.NewGuid(), Guid.NewGuid());
        claimedOrder.DeliveryPartnerId = Guid.NewGuid(); // already claimed

        _orderRepositoryMock.Setup(repo => repo.GetByIdAsync(orderId)).ReturnsAsync(claimedOrder);

        // Act
        var result = await _orderService.ClaimOrderAsync(orderId, partnerId);

        // Assert
        Assert.That(result, Is.Null);
        _orderRepositoryMock.Verify(repo => repo.UpdateAsync(It.IsAny<OrderEntity>()), Times.Never);
    }

    [Test]
    public async Task ClaimOrderAsync_WhenOrderUnclaimed_AssignsPartnerAndSetsStatusOutForDelivery()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var partnerId = Guid.NewGuid();
        var order = CreateSampleOrder(orderId, Guid.NewGuid(), Guid.NewGuid());
        order.DeliveryPartnerId = null;

        _orderRepositoryMock.Setup(repo => repo.GetByIdAsync(orderId)).ReturnsAsync(order);
        _orderRepositoryMock.Setup(repo => repo.UpdateAsync(order)).ReturnsAsync(order);

        // Act
        var result = await _orderService.ClaimOrderAsync(orderId, partnerId);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(order.DeliveryPartnerId, Is.EqualTo(partnerId));
        Assert.That(order.Status, Is.EqualTo(OrderStatus.OutForDelivery));
        _orderRepositoryMock.Verify(repo => repo.UpdateAsync(order), Times.Once);
    }

    [Test]
    public async Task UpdateStatusAsync_WhenOrderNotFound_ReturnsNull()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        _orderRepositoryMock.Setup(repo => repo.GetByIdAsync(orderId)).ReturnsAsync((OrderEntity?)null);

        // Act
        var result = await _orderService.UpdateStatusAsync(orderId, "Delivered");

        // Assert
        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task UpdateStatusAsync_WhenStatusInvalid_ReturnsNull()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var order = CreateSampleOrder(orderId, Guid.NewGuid(), Guid.NewGuid());
        _orderRepositoryMock.Setup(repo => repo.GetByIdAsync(orderId)).ReturnsAsync(order);

        // Act
        var result = await _orderService.UpdateStatusAsync(orderId, "NonExistentStatus");

        // Assert
        Assert.That(result, Is.Null);
        _orderRepositoryMock.Verify(repo => repo.UpdateAsync(It.IsAny<OrderEntity>()), Times.Never);
    }

    [Test]
    public async Task UpdateStatusAsync_WhenValid_UpdatesStatusAndReturnsDto()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var order = CreateSampleOrder(orderId, Guid.NewGuid(), Guid.NewGuid());
        _orderRepositoryMock.Setup(repo => repo.GetByIdAsync(orderId)).ReturnsAsync(order);
        _orderRepositoryMock.Setup(repo => repo.UpdateAsync(order)).ReturnsAsync(order);

        // Act
        var result = await _orderService.UpdateStatusAsync(orderId, "Delivered");

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(order.Status, Is.EqualTo(OrderStatus.Delivered));
        _orderRepositoryMock.Verify(repo => repo.UpdateAsync(order), Times.Once);
    }

    #endregion

    #region UpdateOrderAsync, Paging, Export, and Invoice Tests

    [Test]
    public async Task UpdateOrderAsync_WhenOrderNotFound_ReturnsNull()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var updateDto = new OrderUpdateDto { DeliveryAddress = "New Address" };
        _orderRepositoryMock.Setup(repo => repo.GetByIdAsync(orderId)).ReturnsAsync((OrderEntity?)null);

        // Act
        var result = await _orderService.UpdateOrderAsync(orderId, updateDto);

        // Assert
        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task UpdateOrderAsync_WhenFound_UpdatesDetailsAndReturnsDto()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var order = CreateSampleOrder(orderId, Guid.NewGuid(), Guid.NewGuid());
        var newRestaurantId = Guid.NewGuid();
        var updateDto = new OrderUpdateDto
        {
            DeliveryAddress = "  99 New Sector  ",
            RestaurantId = newRestaurantId
        };

        _orderRepositoryMock.Setup(repo => repo.GetByIdAsync(orderId)).ReturnsAsync(order);
        _orderRepositoryMock.Setup(repo => repo.UpdateAsync(order)).ReturnsAsync(order);

        // Act
        var result = await _orderService.UpdateOrderAsync(orderId, updateDto);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(order.DeliveryAddress, Is.EqualTo("99 New Sector"));
        Assert.That(order.RestaurantId, Is.EqualTo(newRestaurantId));
        _orderRepositoryMock.Verify(repo => repo.UpdateAsync(order), Times.Once);
    }

    [Test]
    public async Task GetPagedOrdersAsync_ReturnsPagedResult()
    {
        // Arrange
        var orders = new List<OrderEntity>
        {
            CreateSampleOrder(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid()),
            CreateSampleOrder(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid())
        };

        _orderRepositoryMock.Setup(repo => repo.GetPagedOrdersAsync(1, 10))
            .ReturnsAsync((orders, 25));

        // Act
        var result = await _orderService.GetPagedOrdersAsync(1, 10);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.TotalCount, Is.EqualTo(25));
        Assert.That(result.PageNumber, Is.EqualTo(1));
        Assert.That(result.PageSize, Is.EqualTo(10));
        Assert.That(result.Items.Count, Is.EqualTo(2));
    }

    [Test]
    public async Task ExportOrdersToCsvAsync_ReturnsValidCsvBytes()
    {
        // Arrange
        var orders = new List<OrderEntity>
        {
            CreateSampleOrder(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid())
        };
        _orderRepositoryMock.Setup(repo => repo.GetAllAsync()).ReturnsAsync(orders);

        // Act
        var csvBytes = await _orderService.ExportOrdersToCsvAsync();

        // Assert
        Assert.That(csvBytes, Is.Not.Null.And.Not.Empty);
        var csvText = Encoding.UTF8.GetString(csvBytes);
        Assert.That(csvText, Does.Contain("OrderID,OrderNumber,CustomerName,CustomerEmail,RestaurantName,DeliveryAddress,Status,TotalAmount,CreatedAt"));
        Assert.That(csvText, Does.Contain("Alice"));
        Assert.That(csvText, Does.Contain("Italian Bistro"));
    }

    [Test]
    public async Task GenerateOrderInvoiceAsync_WhenOrderNotFound_ReturnsNull()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        _orderRepositoryMock.Setup(repo => repo.GetByIdAsync(orderId)).ReturnsAsync((OrderEntity?)null);

        // Act
        var result = await _orderService.GenerateOrderInvoiceAsync(orderId);

        // Assert
        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task GenerateOrderInvoiceAsync_WhenOrderFound_ReturnsPopulatedHtmlBytes()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var order = CreateSampleOrder(orderId, Guid.NewGuid(), Guid.NewGuid());
        _orderRepositoryMock.Setup(repo => repo.GetByIdAsync(orderId)).ReturnsAsync(order);

        // Ensure template directory and file exist in test execution folder if needed
        var templateDir = Path.Combine(Directory.GetCurrentDirectory(), "Templates");
        var templatePath = Path.Combine(templateDir, "invoice-template.html");
        if (!File.Exists(templatePath))
        {
            Directory.CreateDirectory(templateDir);
            File.WriteAllText(templatePath, "<html><body><h1>{{OrderNumber}}</h1><p>{{CustomerName}}</p><p>{{TotalAmount}}</p></body></html>");
        }

        // Act
        var result = await _orderService.GenerateOrderInvoiceAsync(orderId);

        // Assert
        Assert.That(result, Is.Not.Null.And.Not.Empty);
        var html = Encoding.UTF8.GetString(result!);
        Assert.That(html, Does.Contain("Alice"));
        Assert.That(html, Does.Contain("500.00"));
    }

    #endregion
}
