using System.ComponentModel.DataAnnotations;
using BE.Common;

namespace BE.Models;

public class OrderItemDto
{
    public Guid Id { get; set; }
    public Guid MenuItemId { get; set; }
    public string MenuItemName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal Price { get; set; }
}

public class OrderDto
{
    public Guid Id { get; set; }
    public string OrderNumber => $"ORD-{Id.ToString().Substring(0, 6).ToUpper()}";
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public Guid RestaurantId { get; set; }
    public string RestaurantName { get; set; } = string.Empty;
    public Guid? DeliveryPartnerId { get; set; }
    public string? DeliveryPartnerName { get; set; }
    public OrderStatus Status { get; set; }
    public decimal TotalAmount { get; set; }
    public string DeliveryAddress { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<OrderItemDto> Items { get; set; } = new();
}

public class OrderItemCreationDto
{
    [Required]
    public Guid MenuItemId { get; set; }

    [Required]
    [Range(1, 100)]
    public int Quantity { get; set; }
}

public class OrderCreationDto
{
    [Required]
    public Guid RestaurantId { get; set; }

    [Required]
    [StringLength(250)]
    public string DeliveryAddress { get; set; } = string.Empty;

    [Required]
    [MinLength(1, ErrorMessage = "Orders must have at least one item")]
    public List<OrderItemCreationDto> Items { get; set; } = new();
}

public class OrderUpdateDto
{
    public Guid? RestaurantId { get; set; }

    public string? DeliveryAddress { get; set; } = string.Empty;
}
