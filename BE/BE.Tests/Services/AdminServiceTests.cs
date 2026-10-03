using BE.Models;
using BE.Repositories;
using BE.Services;
using Moq;
using NUnit.Framework;

namespace BE.Tests;

[TestFixture]
public class AdminServiceTests
{
    private Mock<IAdminRepository> _adminRepositoryMock;
    private AdminService _adminService;


    [SetUp]
    public void Setup()
    {
        _adminRepositoryMock = new Mock<IAdminRepository>();
        _adminService = new AdminService(_adminRepositoryMock.Object);
    }
    
    [Test]
    public async Task GetDashboardStatsAsync_AdminStatsFromRepository()
    {
        // Arrange
        var expectedStats = new AdminDashboardStatsDto
        {
            TotalRevenue = 1000.50m,
            TotalOrders = 150,
            TotalCustomers = 75,
            TotalRestaurants = 20,
            TotalRiders = 10,
            TopSellingItems = new List<TopSellingItemDto>
        {
            new TopSellingItemDto { MenuItemId = Guid.NewGuid(), ItemName = "Pizza", RestaurantName = "Italiano", Price = 10.00m, TotalQuantitySold = 50, TotalRevenueGenerated = 500.00m }
        },
            TopRestaurants = new List<TopRestaurantDto>
        {
            new TopRestaurantDto { RestaurantId = Guid.NewGuid(), RestaurantName = "Italiano", OwnerName = "John Doe", TotalOrdersReceived = 100, TotalEarnings = 1000.00m }
        },
            RecentOrders = new List<RecentOrderSummaryDto>
        {
            new RecentOrderSummaryDto { OrderId = Guid.NewGuid(), CustomerName = "Alice", RestaurantName = "Italiano", DeliveryPartnerName = "Bob", TotalAmount = 20.00m, Status = "Delivered", CreatedAt = DateTime.UtcNow }
        }
        };

        _adminRepositoryMock.Setup(repo => repo.GetDashboardStatsAsync()).ReturnsAsync(expectedStats);

        // Act
        var result = await _adminService.GetDashboardStatsAsync();

        // Assert
        Assert.That(result, Is.SameAs(expectedStats));
        Assert.That(result.TotalRevenue, Is.EqualTo(expectedStats.TotalRevenue));
        Assert.That(result.TotalOrders, Is.EqualTo(expectedStats.TotalOrders));
        Assert.That(result.TotalCustomers, Is.EqualTo(expectedStats.TotalCustomers));
        Assert.That(result.TotalRestaurants, Is.EqualTo(expectedStats.TotalRestaurants));
        Assert.That(result.TotalRiders, Is.EqualTo(expectedStats.TotalRiders));
        Assert.That(result.TopSellingItems, Is.EqualTo(expectedStats.TopSellingItems));
        Assert.That(result.TopRestaurants, Is.EqualTo(expectedStats.TopRestaurants));
        Assert.That(result.RecentOrders, Is.EqualTo(expectedStats.RecentOrders));

        _adminRepositoryMock.Verify(repo => repo.GetDashboardStatsAsync(), Times.Once);
    }

    [Test]
    public void GetDashboardStatsAsync_RepositoryThrowsException_ShouldPropagateException()
    {
        // Arrange
        _adminRepositoryMock.Setup(repo => repo.GetDashboardStatsAsync()).ThrowsAsync(new InvalidOperationException("Database error"));

        // Act & Assert
        var ex = Assert.ThrowsAsync<InvalidOperationException>(async () => await _adminService.GetDashboardStatsAsync());
        Assert.That(ex.Message, Is.EqualTo("Database error"));

        _adminRepositoryMock.Verify(repo => repo.GetDashboardStatsAsync(), Times.Once);
    }
}