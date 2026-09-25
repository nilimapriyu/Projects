using TradingBot.Core.Interfaces.Repositories;
using TradingBot.Infrastructure.Data;

namespace TradingBot.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly TradingDbContext _context;

    public IOrderRepository Orders { get; }
    public IPositionRepository Positions { get; }
    public ISignalRepository Signals { get; }
    public IWatchlistRepository Watchlist { get; }
    public ICandleRepository Candles { get; }
    public IBotConfigRepository BotConfig { get; }

    public UnitOfWork(
        TradingDbContext context,
        IOrderRepository orders,
        IPositionRepository positions,
        ISignalRepository signals,
        IWatchlistRepository watchlist,
        ICandleRepository candles,
        IBotConfigRepository botConfig)
    {
        _context = context;
        Orders = orders;
        Positions = positions;
        Signals = signals;
        Watchlist = watchlist;
        Candles = candles;
        BotConfig = botConfig;
    }

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        return await _context.SaveChangesAsync(ct);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
