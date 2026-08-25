using BE.Common;
using BE.Entities;
using BE.Models;
using BE.Repositories;
using BE.Messaging;

namespace BE.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IMenuRepository _menuRepository;
    private readonly IUserRepository _userRepository;
    private readonly IKafkaProducerService _kafkaProducerService;

    public OrderService(IOrderRepository orderRepository, IMenuRepository menuRepository, IUserRepository userRepository, IKafkaProducerService kafkaProducerService)
    {
        _orderRepository = orderRepository;
        _menuRepository = menuRepository;
        _userRepository = userRepository;
        _kafkaProducerService = kafkaProducerService;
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
        var orderDto = await GetByIdAsync(created.Id);
        if (orderDto != null)
        {
            await _kafkaProducerService.PublishOrderEventAsync("OrderPlaced", orderDto);
        }
        return orderDto;
    }

    public async Task<OrderDto?> ClaimOrderAsync(Guid orderId, Guid partnerId)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order == null || order.DeliveryPartnerId != null)
        {
            return null;
        }

        order.DeliveryPartnerId = partnerId;
        order.Status = OrderStatus.OutForDelivery;
        await _orderRepository.UpdateAsync(order);
        var orderDto = await GetByIdAsync(order.Id);
        if (orderDto != null)
        {
            await _kafkaProducerService.PublishOrderEventAsync("OrderClaimed", orderDto);
        }
        return orderDto;
    }

    public async Task<OrderDto?> UpdateStatusAsync(Guid orderId, string status)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order == null)
        {
            return null;
        }

        if (Enum.TryParse<OrderStatus>(status, true, out var orderStatus))
        {
            order.Status = orderStatus;
        }
        else
        {
            return null;
        }

        await _orderRepository.UpdateAsync(order);
        var orderDto = await GetByIdAsync(order.Id);
        if (orderDto != null)
        {
            await _kafkaProducerService.PublishOrderEventAsync("OrderStatusUpdated", orderDto);
        }
        return orderDto;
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
    var orderDto = await GetByIdAsync(order.Id);
    if (orderDto != null)
    {
        await _kafkaProducerService.PublishOrderEventAsync("OrderUpdated", orderDto);
    }
    return orderDto;
}
}
