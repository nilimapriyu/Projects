namespace BE.Models;

// 1. यह मुख्य DTO है जो API से Angular UI को भेजा जाएगा
public class AdminDashboardStatsDto
{
    // KPI Cards के लिए आंकड़े
    public decimal TotalRevenue { get; set; }
    public int TotalOrders { get; set; }
    public int TotalCustomers { get; set; }
    public int TotalRestaurants { get; set; }
    public int TotalRiders { get; set; }

    // Multi-table Joins से आने वाली लिस्ट्स
    public List<TopSellingItemDto> TopSellingItems { get; set; } = new();
    public List<TopRestaurantDto> TopRestaurants { get; set; } = new();
    public List<RecentOrderSummaryDto> RecentOrders { get; set; } = new();
}

// 2. OrderItems + MenuItems + Restaurants को मिलाकर सबसे ज्यादा बिकने वाली डिश
public class TopSellingItemDto
{
    public Guid MenuItemId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public string RestaurantName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int TotalQuantitySold { get; set; }
    public decimal TotalRevenueGenerated { get; set; }
}

// 3. Orders + Restaurants + Users (Owner) को मिलाकर टॉप कमाई करने वाले होटल
public class TopRestaurantDto
{
    public Guid RestaurantId { get; set; }
    public string RestaurantName { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public int TotalOrdersReceived { get; set; }
    public decimal TotalEarnings { get; set; }
}

// 4. Orders + Customer + Restaurant + Rider को मिलाकर रीसेंट ऑर्डर्स
public class RecentOrderSummaryDto
{
    public Guid OrderId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string RestaurantName { get; set; } = string.Empty;
    public string? DeliveryPartnerName { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
