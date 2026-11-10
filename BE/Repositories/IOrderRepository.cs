using BE.Common;
using BE.Entities;


namespace BE.Repositories;

public interface IOrderRepository
{
    Task<OrderEntity?> GetByIdAsync(Guid id);
    Task<IEnumerable<OrderEntity>> GetByCustomerIdAsync(Guid customerId);
    Task<IEnumerable<OrderEntity>> GetByRestaurantIdAsync(Guid restaurantId);
    Task<IEnumerable<OrderEntity>> GetPendingDeliveriesAsync();
    Task<IEnumerable<OrderEntity>> GetByDeliveryPartnerIdAsync(Guid partnerId);
    Task<OrderEntity> CreateAsync(OrderEntity order);
    Task<OrderEntity?> UpdateAsync(OrderEntity order);
    Task<IEnumerable<OrderEntity>> GetAllAsync();
    Task<(IEnumerable<OrderEntity> Items, int TotalCount)> GetPagedOrdersAsync(int pageNumber, int pageSize);
    Task<IEnumerable<OrderEntity>> GetOrdersByStatusAsync(OrderStatus status);

}
