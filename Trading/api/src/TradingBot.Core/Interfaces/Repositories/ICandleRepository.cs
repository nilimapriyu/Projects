using TradingBot.Core.Entities;

namespace TradingBot.Core.Interfaces.Repositories;

public interface ICandleRepository : IRepository<Candle>
{
    Task<IReadOnlyList<Candle>> GetRecentCandlesAsync(string symbol, int count = 100, CancellationToken ct = default);
    Task AddCandlesAsync(IEnumerable<Candle> candles, CancellationToken ct = default);
}
