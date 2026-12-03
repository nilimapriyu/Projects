using TradingBot.Core.Entities;

namespace TradingBot.Core.Interfaces.Repositories;

public interface ISignalRepository : IRepository<TradingSignal>
{
    Task<IReadOnlyList<TradingSignal>> GetRecentSignalsAsync(int count = 50, CancellationToken ct = default);
}
