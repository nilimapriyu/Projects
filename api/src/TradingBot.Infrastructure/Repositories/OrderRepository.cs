using Microsoft.EntityFrameworkCore;
using TradingBot.Core.Entities;
using TradingBot.Core.Enums;
using TradingBot.Core.Interfaces.Repositories;
using TradingBot.Infrastructure.Data;

namespace TradingBot.Infrastructure.Repositories;

public class OrderRepository : Repository<Order>, IOrderRepository
{
    public OrderRepository(TradingDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Order>> GetTodayOrdersAsync(CancellationToken ct = default)
    {
        var today = DateTime.UtcNow.Date;
        return await DbSet.AsNoTracking()
            .Where(o => o.CreatedAt >= today)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Order>> GetRecentOrdersAsync(int count = 50, CancellationToken ct = default)
    {
        return await DbSet.AsNoTracking()
            .OrderByDescending(o => o.CreatedAt)
            .Take(count)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Order>> GetPendingOrdersAsync(CancellationToken ct = default)
    {
        return await DbSet.AsNoTracking()
            .Where(o => o.Status == OrderStatus.Pending)
            .ToListAsync(ct);
    }
}
