using BE.Common;
using BE.Models;

namespace BE.Services;

public interface IOrderService
{
    Task<OrderDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<OrderDto>> GetByCustomerIdAsync(Guid customerId);
    Task<IEnumerable<OrderDto>> GetByRestaurantIdAsync(Guid restaurantId);
    Task<IEnumerable<OrderDto>> GetByDeliveryPartnerIdAsync(Guid partnerId);
    Task<IEnumerable<OrderDto>> GetPendingDeliveriesAsync();
    Task<OrderDto?> CreateAsync(Guid customerId, OrderCreationDto orderCreationDto);
    Task<OrderDto?> ClaimOrderAsync(Guid orderId, Guid partnerId);
    Task<OrderDto?> UpdateStatusAsync(Guid orderId, string status);
    Task<IEnumerable<OrderDto>> GetAllOrdersAsync();
    Task<OrderDto?> UpdateOrderAsync(Guid orderId,OrderUpdateDto updateDto);
    Task<byte[]?> GenerateOrderInvoiceAsync(Guid orderId);
    Task<byte[]> ExportOrdersToCsvAsync();
    Task<PagedResult<OrderDto>> GetPagedOrdersAsync(int pageNumber, int pageSize);
    Task<OrderDto?> CancelOrderAsync(Guid orderId);
    Task<IEnumerable<OrderDto>> GetOrdersByStatusAsync(OrderStatus status);
}
