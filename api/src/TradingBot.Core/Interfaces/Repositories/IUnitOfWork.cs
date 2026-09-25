namespace TradingBot.Core.Interfaces.Repositories;

public interface IUnitOfWork : IDisposable
{
    IOrderRepository Orders { get; }
    IPositionRepository Positions { get; }
    ISignalRepository Signals { get; }
    IWatchlistRepository Watchlist { get; }
    ICandleRepository Candles { get; }
    IBotConfigRepository BotConfig { get; }

    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
