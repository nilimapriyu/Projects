using Microsoft.EntityFrameworkCore;
using TradingBot.Core.Entities;
using TradingBot.Core.Interfaces.Repositories;
using TradingBot.Infrastructure.Data;

namespace TradingBot.Infrastructure.Repositories;

public class WatchlistRepository : IWatchlistRepository
{
    private readonly TradingDbContext _context;

    public WatchlistRepository(TradingDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<WatchlistItem>> GetActiveWatchlistAsync(CancellationToken ct = default)
    {
        return await _context.Watchlist.AsNoTracking()
            .Where(w => w.IsActive)
            .ToListAsync(ct);
    }

    public async Task<WatchlistItem?> GetBySymbolAsync(string symbol, CancellationToken ct = default)
    {
        return await _context.Watchlist
            .FirstOrDefaultAsync(w => w.Symbol == symbol, ct);
    }

    public async Task AddAsync(WatchlistItem item, CancellationToken ct = default)
    {
        await _context.Watchlist.AddAsync(item, ct);
    }

    public void Remove(WatchlistItem item)
    {
        _context.Watchlist.Remove(item);
    }
}
