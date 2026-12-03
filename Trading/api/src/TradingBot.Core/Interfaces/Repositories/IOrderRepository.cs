using TradingBot.Core.Entities;

namespace TradingBot.Core.Interfaces.Repositories;

public interface IOrderRepository : IRepository<Order>
{
    Task<IReadOnlyList<Order>> GetTodayOrdersAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Order>> GetRecentOrdersAsync(int count = 50, CancellationToken ct = default);
    Task<IReadOnlyList<Order>> GetPendingOrdersAsync(CancellationToken ct = default);
}
