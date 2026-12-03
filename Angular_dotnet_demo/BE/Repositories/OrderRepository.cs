using BE.Common;
using BE.Database;
using BE.Entities;
using Microsoft.EntityFrameworkCore;

namespace BE.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly ZwigyDbContext _context;

    public OrderRepository(ZwigyDbContext context)
    {
        _context = context;
    }

    public async Task<OrderEntity?> GetByIdAsync(Guid id)
    {
        return await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.Restaurant)
            .Include(o => o.DeliveryPartner)
            .Include(o => o.Items)
                .ThenInclude(i => i.MenuItem)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<IEnumerable<OrderEntity>> GetByCustomerIdAsync(Guid customerId)
    {
        return await _context.Orders
            .Include(o => o.Restaurant)
            .Include(o => o.DeliveryPartner)
            .Include(o => o.Items)
                .ThenInclude(i => i.MenuItem)
            .Where(o => o.CustomerId == customerId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<OrderEntity>> GetByRestaurantIdAsync(Guid restaurantId)
    {
        return await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.DeliveryPartner)
            .Include(o => o.Items)
                .ThenInclude(i => i.MenuItem)
            .Where(o => o.RestaurantId == restaurantId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<OrderEntity>> GetPendingDeliveriesAsync()
    {
        return await _context.Orders
            .Include(o => o.Restaurant)
            .Include(o => o.Customer)
            .Where(o => (o.Status == OrderStatus.Preparing || o.Status == OrderStatus.Placed) && o.DeliveryPartnerId == null)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<OrderEntity>> GetByDeliveryPartnerIdAsync(Guid partnerId)
    {
        return await _context.Orders
            .Include(o => o.Restaurant)
            .Include(o => o.Customer)
            .Include(o => o.Items)
                .ThenInclude(i => i.MenuItem)
            .Where(o => o.DeliveryPartnerId == partnerId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }

    public async Task<OrderEntity> CreateAsync(OrderEntity order)
    {
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
        return order;
    }

    public async Task<OrderEntity?> UpdateAsync(OrderEntity order)
    {
        var existing = await _context.Orders.FindAsync(order.Id);
        if (existing == null) return null;

        existing.DeliveryAddress = order.DeliveryAddress;
        existing.RestaurantId = order.RestaurantId;
        existing.Status = order.Status;
        existing.DeliveryPartnerId = order.DeliveryPartnerId;
        existing.TotalAmount = order.TotalAmount;
        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<IEnumerable<OrderEntity>> GetAllAsync()
    {
        return await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.Restaurant)
            .Include(o => o.DeliveryPartner)
            .Include(o => o.Items)
                .ThenInclude(i => i.MenuItem)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }

    public async Task<(IEnumerable<OrderEntity> Items, int TotalCount)> GetPagedOrdersAsync(int pageNumber, int pageSize)
{
    var query = _context.Orders
        .AsNoTracking()
        .Include(o => o.Customer)
        .Include(o => o.Restaurant)
        .Include(o => o.DeliveryPartner)
        .Include(o => o.Items)
            .ThenInclude(i => i.MenuItem)
        .OrderByDescending(o => o.CreatedAt);

    var totalCount = await query.CountAsync();

    var items = await query
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

    return (items, totalCount);
}

    public async Task<IEnumerable<OrderEntity>> GetOrdersByStatusAsync(OrderStatus status)
    {
        return await _context.Orders
            .AsNoTracking()
            .Include(o => o.Customer)
            .Include(o => o.Restaurant)
            .Include(o => o.DeliveryPartner)
            .Include(o => o.Items)
                .ThenInclude(i => i.MenuItem)
            .Where(o => o.Status == status)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }

    
}
