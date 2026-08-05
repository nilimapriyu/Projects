using BE.Common;
using BE.Entities;
using BE.Models;
using BE.Repositories;

namespace BE.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IMenuRepository _menuRepository;
    private readonly IUserRepository _userRepository;

    public OrderService(IOrderRepository orderRepository, IMenuRepository menuRepository, IUserRepository userRepository)
    {
        _orderRepository = orderRepository;
        _menuRepository = menuRepository;
        _userRepository = userRepository;
    }

    public async Task<OrderDto?> GetByIdAsync(Guid id)
    {
        var entity = await _orderRepository.GetByIdAsync(id);
        return entity == null ? null : MapToDto(entity);
    }

    public async Task<IEnumerable<OrderDto>> GetByCustomerIdAsync(Guid customerId)
    {
        var entities = await _orderRepository.GetByCustomerIdAsync(customerId);
        return entities.Select(MapToDto);
    }

    public async Task<IEnumerable<OrderDto>> GetByRestaurantIdAsync(Guid restaurantId)
    {
        var entities = await _orderRepository.GetByRestaurantIdAsync(restaurantId);
        return entities.Select(MapToDto);
    }

    public async Task<IEnumerable<OrderDto>> GetPendingDeliveriesAsync()
    {
        var entities = await _orderRepository.GetPendingDeliveriesAsync();
        return entities.Select(MapToDto);
    }

    public async Task<IEnumerable<OrderDto>> GetByDeliveryPartnerIdAsync(Guid partnerId)
    {
        var entities = await _orderRepository.GetByDeliveryPartnerIdAsync(partnerId);
        return entities.Select(MapToDto);
    }

    public async Task<OrderDto?> CreateAsync(Guid customerId, OrderCreationDto orderCreationDto)
    {
        var orderId = Guid.NewGuid();
        var items = new List<OrderItemEntity>();
        decimal totalAmount = 0;

        foreach (var itemDto in orderCreationDto.Items)
        {
            var menuItem = await _menuRepository.GetByIdAsync(itemDto.MenuItemId);
            if (menuItem == null || !menuItem.IsAvailable || menuItem.RestaurantId != orderCreationDto.RestaurantId)
            {
                return null;
            }

            var price = menuItem.Price;
            totalAmount += price * itemDto.Quantity;

            items.Add(new OrderItemEntity
            {
                Id = Guid.NewGuid(),
                OrderId = orderId,
                MenuItemId = itemDto.MenuItemId,
                Quantity = itemDto.Quantity,
                Price = price
            });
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
        return await GetByIdAsync(created.Id);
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
        return await GetByIdAsync(order.Id);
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
        return await GetByIdAsync(order.Id);
    }

    private static OrderDto MapToDto(OrderEntity entity)
    {
        return new OrderDto
        {
            Id = entity.Id,
            CustomerId = entity.CustomerId,
            CustomerName = entity.Customer?.Name ?? "Unknown Customer",
            RestaurantId = entity.RestaurantId,
            RestaurantName = entity.Restaurant?.Name ?? "Unknown Restaurant",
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
                MenuItemName = i.MenuItem?.Name ?? "Unknown Item",
                Quantity = i.Quantity,
                Price = i.Price
            }).ToList()
        };
    }
}
