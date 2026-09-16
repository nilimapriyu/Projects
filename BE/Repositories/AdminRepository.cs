using BE.Common;
using BE.Database;
using BE.Models;
using Microsoft.EntityFrameworkCore;

namespace BE.Repositories;

public class AdminRepository : IAdminRepository
{
    private readonly ZwigyDbContext _context;

    // 1. DbContext को Dependency Injection से इंजेक्ट कर रहे हैं
    public AdminRepository(ZwigyDbContext context)
    {
        _context = context;
    }

    public async Task<AdminDashboardStatsDto> GetDashboardStatsAsync()
    {
        var stats = new AdminDashboardStatsDto();

        // -------------------------------------------------------------
        // 📊 QUERY 1: KPI Stats (Orders & Users टेबल्स से समरी निकालना)
        // -------------------------------------------------------------
        stats.TotalRevenue = await _context.Orders
            .AsNoTracking()
            .Where(o => o.Status != OrderStatus.Cancelled)
            .SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;

        stats.TotalOrders = await _context.Orders.AsNoTracking().CountAsync();
        stats.TotalCustomers = await _context.Users.AsNoTracking().CountAsync(u => u.Role == UserRole.User);
        stats.TotalRestaurants = await _context.Restaurants.AsNoTracking().CountAsync();
        stats.TotalRiders = await _context.Users.AsNoTracking().CountAsync(u => u.Role == UserRole.DeliveryPartner);

        // ----------------------------------------------------------------------------------
        // 🔥 QUERY 2: Top 5 Selling Dishes (3 Tables Join: OrderItems + MenuItems + Restaurants)
        // ----------------------------------------------------------------------------------
        // यहाँ हम OrderItems को MenuItem और Restaurant से जोड़ रहे हैं और GroupBy कर रहे हैं
        stats.TopSellingItems = await _context.OrderItems
            .AsNoTracking()
            .Include(oi => oi.MenuItem)
                .ThenInclude(m => m!.Restaurant)
            .Where(oi => oi.MenuItem != null)
            .GroupBy(oi => new
            {
                oi.MenuItemId,
                ItemName = oi.MenuItem!.Name,
                RestaurantName = oi.MenuItem.Restaurant != null ? oi.MenuItem.Restaurant.Name : "Unknown",
                Price = oi.MenuItem.Price
            })
            .Select(g => new TopSellingItemDto
            {
                MenuItemId = g.Key.MenuItemId,
                ItemName = g.Key.ItemName,
                RestaurantName = g.Key.RestaurantName,
                Price = g.Key.Price,
                TotalQuantitySold = g.Sum(x => x.Quantity),
                TotalRevenueGenerated = g.Sum(x => x.Quantity * x.Price)
            })
            .OrderByDescending(x => x.TotalQuantitySold)
            .Take(5)
            .ToListAsync();

        // ------------------------------------------------------------------------------------
        // 🏢 QUERY 3: Top Performing Restaurants (3 Tables Join: Orders + Restaurants + Users/Owner)
        // ------------------------------------------------------------------------------------
        stats.TopRestaurants = await _context.Orders
            .AsNoTracking()
            .Include(o => o.Restaurant)
                .ThenInclude(r => r!.Owner)
            .Where(o => o.Status != OrderStatus.Cancelled && o.Restaurant != null)
            .GroupBy(o => new
            {
                o.RestaurantId,
                RestaurantName = o.Restaurant!.Name,
                OwnerName = o.Restaurant.Owner != null ? o.Restaurant.Owner.Name : "N/A"
            })
            .Select(g => new TopRestaurantDto
            {
                RestaurantId = g.Key.RestaurantId,
                RestaurantName = g.Key.RestaurantName,
                OwnerName = g.Key.OwnerName,
                TotalOrdersReceived = g.Count(),
                TotalEarnings = g.Sum(x => x.TotalAmount)
            })
            .OrderByDescending(x => x.TotalEarnings)
            .Take(5)
            .ToListAsync();

        // -------------------------------------------------------------------------------------------------
        // 📦 QUERY 4: Recent Orders (4 Tables Join: Orders + Customer + Restaurant + DeliveryPartner)
        // -------------------------------------------------------------------------------------------------
        stats.RecentOrders = await _context.Orders
            .AsNoTracking()
            .Include(o => o.Customer)
            .Include(o => o.Restaurant)
            .Include(o => o.DeliveryPartner)
            .OrderByDescending(o => o.CreatedAt)
            .Take(6)
            .Select(o => new RecentOrderSummaryDto
            {
                OrderId = o.Id,
                CustomerName = o.Customer != null ? o.Customer.Name : "Unknown",
                RestaurantName = o.Restaurant != null ? o.Restaurant.Name : "Unknown",
                DeliveryPartnerName = o.DeliveryPartner != null ? o.DeliveryPartner.Name : "Unassigned",
                TotalAmount = o.TotalAmount,
                Status = o.Status.ToString(),
                CreatedAt = o.CreatedAt
            })
            .ToListAsync();

        return stats;
    }


    // public async Task<AdminDashboardStatsDto> GetDashboardStatsAsync()
    // {
    //     // -------------------------------------------------------------
    //     // Define parallel tasks for each dataset
    //     // -------------------------------------------------------------
    //     var totalRevenueTask = _context.Orders
    //         .AsNoTracking()
    //         .Where(o => o.Status != OrderStatus.Cancelled)
    //         .SumAsync(o => (decimal?)o.TotalAmount);

    //     var totalOrdersTask = _context.Orders
    //         .AsNoTracking()
    //         .CountAsync();

    //     var totalCustomersTask = _context.Users
    //         .AsNoTracking()
    //         .CountAsync(u => u.Role == UserRole.User);

    //     var totalRestaurantsTask = _context.Restaurants
    //         .AsNoTracking()
    //         .CountAsync();

    //     var totalRidersTask = _context.Users
    //         .AsNoTracking()
    //         .CountAsync(u => u.Role == UserRole.DeliveryPartner);

    //     var topSellingItemsTask = _context.OrderItems
    //         .AsNoTracking()
    //         .Where(oi => oi.MenuItem != null)
    //         .GroupBy(oi => new
    //         {
    //             oi.MenuItemId,
    //             ItemName = oi.MenuItem!.Name,
    //             RestaurantName = oi.MenuItem.Restaurant != null ? oi.MenuItem.Restaurant.Name : "Unknown",
    //             Price = oi.MenuItem.Price
    //         })
    //         .Select(g => new TopSellingItemDto
    //         {
    //             MenuItemId = g.Key.MenuItemId,
    //             ItemName = g.Key.ItemName,
    //             RestaurantName = g.Key.RestaurantName,
    //             Price = g.Key.Price,
    //             TotalQuantitySold = g.Sum(x => x.Quantity),
    //             TotalRevenueGenerated = g.Sum(x => x.Quantity * x.Price)
    //         })
    //         .OrderByDescending(x => x.TotalQuantitySold)
    //         .Take(5)
    //         .ToListAsync();

    //     var topRestaurantsTask = _context.Orders
    //         .AsNoTracking()
    //         .Where(o => o.Status != OrderStatus.Cancelled && o.Restaurant != null)
    //         .GroupBy(o => new
    //         {
    //             o.RestaurantId,
    //             RestaurantName = o.Restaurant!.Name,
    //             OwnerName = o.Restaurant.Owner != null ? o.Restaurant.Owner.Name : "N/A"
    //         })
    //         .Select(g => new TopRestaurantDto
    //         {
    //             RestaurantId = g.Key.RestaurantId,
    //             RestaurantName = g.Key.RestaurantName,
    //             OwnerName = g.Key.OwnerName,
    //             TotalOrdersReceived = g.Count(),
    //             TotalEarnings = g.Sum(x => x.TotalAmount)
    //         })
    //         .OrderByDescending(x => x.TotalEarnings)
    //         .Take(5)
    //         .ToListAsync();

    //     var recentOrdersTask = _context.Orders
    //         .AsNoTracking()
    //         .OrderByDescending(o => o.CreatedAt)
    //         .Take(6)
    //         .Select(o => new RecentOrderSummaryDto
    //         {
    //             OrderId = o.Id,
    //             CustomerName = o.Customer != null ? o.Customer.Name : "Unknown",
    //             RestaurantName = o.Restaurant != null ? o.Restaurant.Name : "Unknown",
    //             DeliveryPartnerName = o.DeliveryPartner != null ? o.DeliveryPartner.Name : "Unassigned",
    //             TotalAmount = o.TotalAmount,
    //             Status = o.Status.ToString(),
    //             CreatedAt = o.CreatedAt
    //         })
    //         .ToListAsync();

    //     // -------------------------------------------------------------
    //     // Execute all queries concurrently
    //     // -------------------------------------------------------------
    //     await Task.WhenAll(
    //         totalRevenueTask,
    //         totalOrdersTask,
    //         totalCustomersTask,
    //         totalRestaurantsTask,
    //         totalRidersTask,
    //         topSellingItemsTask,
    //         topRestaurantsTask,
    //         recentOrdersTask
    //     );

    //     // -------------------------------------------------------------
    //     // Map results to the final DTO
    //     // -------------------------------------------------------------
    //     return new AdminDashboardStatsDto
    //     {
    //         TotalRevenue = (await totalRevenueTask) ?? 0m,
    //         TotalOrders = await totalOrdersTask,
    //         TotalCustomers = await totalCustomersTask,
    //         TotalRestaurants = await totalRestaurantsTask,
    //         TotalRiders = await totalRidersTask,
    //         TopSellingItems = await topSellingItemsTask,
    //         TopRestaurants = await topRestaurantsTask,
    //         RecentOrders = await recentOrdersTask
    //     };
    // }
}
