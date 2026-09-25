using TradingBot.Core.Entities;

namespace TradingBot.Core.Interfaces.Repositories;

public interface IPositionRepository : IRepository<Position>
{
    Task<IReadOnlyList<Position>> GetOpenPositionsAsync(CancellationToken ct = default);
    Task<Position?> GetOpenPositionBySymbolAsync(string symbol, CancellationToken ct = default);
}
