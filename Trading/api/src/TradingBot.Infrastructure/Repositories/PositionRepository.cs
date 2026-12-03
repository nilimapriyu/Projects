using Microsoft.EntityFrameworkCore;
using TradingBot.Core.Entities;
using TradingBot.Core.Interfaces.Repositories;
using TradingBot.Infrastructure.Data;

namespace TradingBot.Infrastructure.Repositories;

public class PositionRepository : Repository<Position>, IPositionRepository
{
    public PositionRepository(TradingDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Position>> GetOpenPositionsAsync(CancellationToken ct = default)
    {
        return await DbSet.AsNoTracking()
            .Where(p => p.IsOpen)
            .OrderByDescending(p => p.OpenedAt)
            .ToListAsync(ct);
    }

    public async Task<Position?> GetOpenPositionBySymbolAsync(string symbol, CancellationToken ct = default)
    {
        return await DbSet
            .FirstOrDefaultAsync(p => p.IsOpen && p.Symbol == symbol, ct);
    }
}
