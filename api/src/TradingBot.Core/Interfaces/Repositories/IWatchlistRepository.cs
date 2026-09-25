using TradingBot.Core.Entities;

namespace TradingBot.Core.Interfaces.Repositories;

public interface IWatchlistRepository
{
    Task<IReadOnlyList<WatchlistItem>> GetActiveWatchlistAsync(CancellationToken ct = default);
    Task<WatchlistItem?> GetBySymbolAsync(string symbol, CancellationToken ct = default);
    Task AddAsync(WatchlistItem item, CancellationToken ct = default);
    void Remove(WatchlistItem item);
}
