using BE.Common;
using BE.Entities;
using BE.Models;
using BE.Repositories;
using System.Text;

namespace BE.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IMenuRepository _menuRepository;
    private readonly IUserRepository _userRepository;
    private readonly ILogger<OrderService> _logger; // 👈 Logger variable

    public OrderService(
        IOrderRepository orderRepository,
        IMenuRepository menuRepository,
        IUserRepository userRepository,
        ILogger<OrderService> logger) // 👈 Constructor injection
    {
        _orderRepository = orderRepository;
        _menuRepository = menuRepository;
        _userRepository = userRepository;
        _logger = logger;
    }

    public async Task<OrderDto?> GetByIdAsync(Guid id)
    {
        var order = await _orderRepository.GetByIdAsync(id);
        return order == null ? null : MapToDto(order);
    }

    public async Task<IEnumerable<OrderDto>> GetByCustomerIdAsync(Guid customerId)
    {
        var orders = await _orderRepository.GetByCustomerIdAsync(customerId);
        return orders.Select(MapToDto).ToList();
    }

    public async Task<IEnumerable<OrderDto>> GetByRestaurantIdAsync(Guid restaurantId)
    {
        var orders = await _orderRepository.GetByRestaurantIdAsync(restaurantId);
        return orders.Select(MapToDto).ToList();
    }

    public async Task<IEnumerable<OrderDto>> GetByDeliveryPartnerIdAsync(Guid partnerId)
    {
        var orders = await _orderRepository.GetByDeliveryPartnerIdAsync(partnerId);
        return orders.Select(MapToDto).ToList();
    }

    public async Task<IEnumerable<OrderDto>> GetPendingDeliveriesAsync()
    {
        var orders = await _orderRepository.GetPendingDeliveriesAsync();
        return orders.Select(MapToDto).ToList();
    }

    public async Task<OrderDto?> CreateAsync(Guid customerId, OrderCreationDto orderCreationDto)
    {
        var items = new List<OrderItemEntity>();
        decimal totalAmount = 0;

        foreach (var itemDto in orderCreationDto.Items)
        {
            var menuItem = await _menuRepository.GetByIdAsync(itemDto.MenuItemId);
            if (menuItem == null || !menuItem.IsAvailable || menuItem.RestaurantId != orderCreationDto.RestaurantId)
            {
                // 📝 Log: Item not available warning
                _logger.LogWarning("Order creation failed for Customer {CustomerId}: MenuItem {MenuItemId} is not available.",
                    customerId, itemDto.MenuItemId);
                return null;
            }

            var itemPrice = menuItem.Price;
            totalAmount += itemPrice * itemDto.Quantity;

            items.Add(new OrderItemEntity
            {
                Id = Guid.NewGuid(),
                MenuItemId = itemDto.MenuItemId,
                Quantity = itemDto.Quantity,
                Price = itemPrice
            });
        }

        var orderId = Guid.NewGuid();
        foreach (var item in items)
        {
            item.OrderId = orderId;
        }

        var order = new OrderEntity
        {
            Id = orderId,
            CustomerId = customerId,
            RestaurantId = orderCreationDto.RestaurantId,
            Status = OrderStatus.Placed,
            TotalAmount = totalAmount,
            DeliveryAddress = orderCreationDto.DeliveryAddress.Trim(),
            CreatedAt = DateTime.UtcNow,
            Items = items
        };

        var created = await _orderRepository.CreateAsync(order);

        // 📝 Log: Order placed successfully
        _logger.LogInformation("Order placed successfully: OrderId {OrderId}, CustomerId {CustomerId}, RestaurantId {RestaurantId}, Total ₹{TotalAmount}",
            created.Id, customerId, orderCreationDto.RestaurantId, totalAmount);

        return await GetByIdAsync(created.Id);
    }

    public async Task<OrderDto?> ClaimOrderAsync(Guid orderId, Guid partnerId)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order == null || order.DeliveryPartnerId != null)
        {
            // 📝 Log: Claim order failed
            _logger.LogWarning("Claim Order failed: OrderId {OrderId} not found or already assigned. PartnerId: {PartnerId}",
                orderId, partnerId);
            return null;
        }

        order.DeliveryPartnerId = partnerId;
        order.Status = OrderStatus.OutForDelivery;
        await _orderRepository.UpdateAsync(order);

        // 📝 Log: Order assigned to rider
        _logger.LogInformation("Order {OrderId} claimed by Delivery Partner {PartnerId}", orderId, partnerId);

        return await GetByIdAsync(order.Id);
    }

    public async Task<OrderDto?> UpdateStatusAsync(Guid orderId, string status)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order == null)
        {
            _logger.LogWarning("Update Status failed: OrderId {OrderId} not found.", orderId);
            return null;
        }

        if (Enum.TryParse<OrderStatus>(status, true, out var orderStatus))
        {
            order.Status = orderStatus;
        }
        else
        {
            _logger.LogWarning("Invalid order status '{Status}' provided for OrderId {OrderId}", status, orderId);
            return null;
        }

        await _orderRepository.UpdateAsync(order);

        // 📝 Log: Status updated successfully
        _logger.LogInformation("Order {OrderId} status updated to '{Status}'", orderId, status);

        return await GetByIdAsync(order.Id);
    }

    public async Task<IEnumerable<OrderDto>> GetAllOrdersAsync()
    {
        var orders = await _orderRepository.GetAllAsync();
        return orders.Select(MapToDto).ToList();
    }

    private static OrderDto MapToDto(OrderEntity entity)
    {
        return new OrderDto
        {
            Id = entity.Id,
            CustomerId = entity.CustomerId,
            CustomerName = entity.Customer?.Name ?? "N/A",
            RestaurantId = entity.RestaurantId,
            RestaurantName = entity.Restaurant?.Name ?? "N/A",
            DeliveryPartnerId = entity.DeliveryPartnerId,
            DeliveryPartnerName = entity.DeliveryPartner?.Name,
            Status = entity.Status,
            TotalAmount = entity.TotalAmount,
            DeliveryAddress = entity.DeliveryAddress,
            CreatedAt = entity.CreatedAt,
            Items = entity.Items.Select(i => new OrderItemDto
            {
                Id = i.Id,
                MenuItemId = i.MenuItemId,
                MenuItemName = i.MenuItem?.Name ?? "N/A",
                Quantity = i.Quantity,
                Price = i.Price
            }).ToList()
        };
    }

    public async Task<OrderDto?> UpdateOrderAsync(Guid orderId, OrderUpdateDto updateDto)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order == null) return null;

        if (updateDto.RestaurantId.HasValue && updateDto.RestaurantId.Value != Guid.Empty)
        {
            order.RestaurantId = updateDto.RestaurantId.Value;
        }

        if (!string.IsNullOrWhiteSpace(updateDto.DeliveryAddress))
        {
            order.DeliveryAddress = updateDto.DeliveryAddress.Trim();
        }

        await _orderRepository.UpdateAsync(order);
        return MapToDto(order);
    }

    // 📄 HTML Template-based Invoice Generator
    public async Task<byte[]?> GenerateOrderInvoiceAsync(Guid orderId)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order == null) return null;

        var templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", "invoice-template.html");
        if (!File.Exists(templatePath))
        {
            throw new FileNotFoundException("Invoice template file not found at " + templatePath);
        }
        var htmlContent = await File.ReadAllTextAsync(templatePath);
        var itemsRowsBuilder = new StringBuilder();
        foreach (var item in order.Items)
        {
            var itemName = item.MenuItem?.Name ?? "Custom Item";
            var itemTotal = (item.Quantity * item.Price).ToString("N2");
            var itemPrice = item.Price.ToString("N2");

            itemsRowsBuilder.AppendLine($@"
                <tr>
                    <td><strong>{itemName}</strong></td>
                    <td class='text-center'>{item.Quantity}</td>
                    <td class='text-right'>₹{itemPrice}</td>
                    <td class='text-right'><strong>₹{itemTotal}</strong></td>
                </tr>");
        }

        htmlContent = htmlContent
            .Replace("{{OrderNumber}}", $"#ORD-{order.Id.ToString()[..6].ToUpper()}")
            .Replace("{{OrderDate}}", order.CreatedAt.ToString("dd MMM yyyy, hh:mm tt"))
            .Replace("{{Status}}", order.Status.ToString())
            .Replace("{{CustomerName}}", order.Customer?.Name ?? "N/A")
            .Replace("{{CustomerEmail}}", order.Customer?.Email ?? "N/A")
            .Replace("{{DeliveryAddress}}", order.DeliveryAddress)
            .Replace("{{RestaurantName}}", order.Restaurant?.Name ?? "N/A")
            .Replace("{{RestaurantAddress}}", order.Restaurant?.Address ?? "N/A")
            .Replace("{{DeliveryPartnerName}}", order.DeliveryPartner?.Name ?? "Unassigned")
            .Replace("{{ItemsRows}}", itemsRowsBuilder.ToString())
            .Replace("{{TotalAmount}}", order.TotalAmount.ToString("N2"));

        return Encoding.UTF8.GetBytes(htmlContent);
    }

    public async Task<byte[]> ExportOrdersToCsvAsync()
    {
        var orders = await _orderRepository.GetAllAsync();
        var sb = new StringBuilder();
        // CSV Headers
        sb.AppendLine("OrderID,OrderNumber,CustomerName,CustomerEmail,RestaurantName,DeliveryAddress,Status,TotalAmount,CreatedAt");
        foreach (var o in orders)
        {
            var orderNum = $"#ORD-{o.Id.ToString()[..6].ToUpper()}";
            var custName = $"\"{o.Customer?.Name?.Replace("\"", "\"\"") ?? "N/A"}\"";
            var custEmail = o.Customer?.Email ?? "N/A";
            var restName = $"\"{o.Restaurant?.Name?.Replace("\"", "\"\"") ?? "N/A"}\"";
            var address = $"\"{o.DeliveryAddress.Replace("\"", "\"\"")}\"";
            var amount = o.TotalAmount.ToString("F2");
            var date = o.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss");
            sb.AppendLine($"{o.Id},{orderNum},{custName},{custEmail},{restName},{address},{o.Status},{amount},{date}");
        }
        return Encoding.UTF8.GetBytes(sb.ToString());
    }

    public async Task<PagedResult<OrderDto>> GetPagedOrdersAsync(int pageNumber, int pageSize)
    {
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1) pageSize = 10;

        var (items, totalCount) = await _orderRepository.GetPagedOrdersAsync(pageNumber, pageSize);

        return new PagedResult<OrderDto>
        {
            Items = items.Select(MapToDto).ToList(),
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }
    public async Task<OrderDto?> CancelOrderAsync(Guid orderId)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order == null)
        {
            return null;
        }
        if (order.Status != OrderStatus.Placed) return null; // Only allow cancellation for orders that are still placed

        order.Status = OrderStatus.Cancelled;
        await _orderRepository.UpdateAsync(order);
        return MapToDto(order);
    }
    public async Task<IEnumerable<OrderDto>> GetOrdersByStatusAsync(OrderStatus status)
    {
        var orders = await _orderRepository.GetOrdersByStatusAsync(status);
        return orders.Select(MapToDto).ToList();
    }
}
