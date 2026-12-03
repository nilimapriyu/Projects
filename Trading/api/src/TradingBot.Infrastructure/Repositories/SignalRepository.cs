using Microsoft.EntityFrameworkCore;
using TradingBot.Core.Entities;
using TradingBot.Core.Interfaces.Repositories;
using TradingBot.Infrastructure.Data;

namespace TradingBot.Infrastructure.Repositories;

public class SignalRepository : Repository<TradingSignal>, ISignalRepository
{
    public SignalRepository(TradingDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<TradingSignal>> GetRecentSignalsAsync(int count = 50, CancellationToken ct = default)
    {
        return await DbSet.AsNoTracking()
            .OrderByDescending(s => s.Timestamp)
            .Take(count)
            .ToListAsync(ct);
    }
}
