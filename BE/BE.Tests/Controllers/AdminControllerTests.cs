using BE.Controllers;
using BE.Models;
using BE.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;

namespace BE.Tests.Controllers;

[TestFixture]
public class AdminControllerTests
{
    private Mock<IAdminService> _adminServiceMock;
    private AdminController _controller;

    [SetUp]
    public void Setup()
    {
        _adminServiceMock = new Mock<IAdminService>();
        _controller = new AdminController(_adminServiceMock.Object);
    }

    [Test]
    public async Task GetDashboardStats_ReturnsOkWithStats()
    {
        // Arrange
        var stats = new AdminDashboardStatsDto
        {
            TotalRevenue = 50000m,
            TotalOrders = 200,
            TotalCustomers = 100,
            TotalRestaurants = 15,
            TotalRiders = 8
        };

        _adminServiceMock.Setup(s => s.GetDashboardStatsAsync()).ReturnsAsync(stats);

        // Act
        var result = await _controller.GetDashboardStats();

        // Assert
        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
        var okResult = (OkObjectResult)result.Result!;
        Assert.That(okResult.Value, Is.SameAs(stats));
        _adminServiceMock.Verify(s => s.GetDashboardStatsAsync(), Times.Once);
    }
}
