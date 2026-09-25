using TradingBot.Core.Entities;
using TradingBot.Core.Enums;

namespace TradingBot.Core.Interfaces.Services;

public interface IRiskManagerService
{
    Task<(bool IsAllowed, string Reason)> ValidateOrderRiskAsync(Order order, BotConfiguration config, List<Position> openPositions, decimal todayPnL);
    (decimal StopLoss, decimal Target) CalculateLevels(decimal entryPrice, OrderSide side, double slPercent, double targetPercent);
    int CalculatePositionSize(decimal availableCapital, decimal maxCapitalPerTrade, decimal price);
}
