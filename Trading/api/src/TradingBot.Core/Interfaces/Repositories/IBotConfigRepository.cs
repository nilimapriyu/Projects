using TradingBot.Core.Entities;

namespace TradingBot.Core.Interfaces.Repositories;

public interface IBotConfigRepository
{
    Task<BotConfiguration> GetActiveConfigAsync(CancellationToken ct = default);
    Task UpdateConfigAsync(BotConfiguration config, CancellationToken ct = default);
}
