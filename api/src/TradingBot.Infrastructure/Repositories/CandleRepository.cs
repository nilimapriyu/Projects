using Microsoft.EntityFrameworkCore;
using TradingBot.Core.Entities;
using TradingBot.Core.Interfaces.Repositories;
using TradingBot.Infrastructure.Data;

namespace TradingBot.Infrastructure.Repositories;

public class CandleRepository : Repository<Candle>, ICandleRepository
{
    public CandleRepository(TradingDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Candle>> GetRecentCandlesAsync(string symbol, int count = 100, CancellationToken ct = default)
    {
        return await DbSet.AsNoTracking()
            .Where(c => c.Symbol == symbol)
            .OrderByDescending(c => c.Timestamp)
            .Take(count)
            .OrderBy(c => c.Timestamp)
            .ToListAsync(ct);
    }

    public async Task AddCandlesAsync(IEnumerable<Candle> candles, CancellationToken ct = default)
    {
        await DbSet.AddRangeAsync(candles, ct);
    }
}
