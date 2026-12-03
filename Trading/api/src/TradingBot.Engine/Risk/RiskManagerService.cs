using TradingBot.Core.Entities;
using TradingBot.Core.Enums;
using TradingBot.Core.Interfaces.Services;

namespace TradingBot.Engine.Risk;

public class RiskManagerService : IRiskManagerService
{
    public Task<(bool IsAllowed, string Reason)> ValidateOrderRiskAsync(
        Order order,
        BotConfiguration config,
        List<Position> openPositions,
        decimal todayPnL)
    {
        if (!config.IsBotActive)
        {
            return Task.FromResult((false, "Bot is currently stopped/inactive in settings."));
        }

        // Daily Max Loss Limit Circuit Breaker
        if (todayPnL <= -config.MaxDailyLossLimit)
        {
            return Task.FromResult((false, $"Daily Max Loss Circuit Breaker Triggered: Today's loss of ₹{Math.Abs(todayPnL):F2} exceeded limit of ₹{config.MaxDailyLossLimit:F2}."));
        }

        // Max Open Positions Guard
        if (openPositions.Count >= config.MaxOpenPositions)
        {
            return Task.FromResult((false, $"Max open positions limit ({config.MaxOpenPositions}) reached."));
        }

        // Strict User Money Limit Guard (e.g., ₹50,000 or ₹1,00,000 / ₹1 Lakh)
        decimal maxAllowedCapital = config.MaxTotalCapitalLimit > 0 ? config.MaxTotalCapitalLimit : config.VirtualStartingBalance;
        decimal currentDeployedCapital = openPositions.Sum(p => p.Quantity * p.AverageEntryPrice);
        decimal newOrderValue = order.Quantity * order.Price;

        if (currentDeployedCapital + newOrderValue > maxAllowedCapital)
        {
            return Task.FromResult((false, $"User Money Limit Exceeded: Order value of ₹{newOrderValue:N2} with current deployed capital ₹{currentDeployedCapital:N2} would exceed your max money limit of ₹{maxAllowedCapital:N2}. Trade rejected to protect capital."));
        }

        // Prevent Duplicate Order for Same Symbol
        if (openPositions.Any(p => p.Symbol.Equals(order.Symbol, StringComparison.OrdinalIgnoreCase)))
        {
            return Task.FromResult((false, $"Active position already exists for symbol {order.Symbol}."));
        }

        return Task.FromResult((true, "Risk checks passed successfully."));
    }

    public (decimal StopLoss, decimal Target) CalculateLevels(
        decimal entryPrice,
        OrderSide side,
        double slPercent,
        double targetPercent)
    {
        decimal slFraction = (decimal)(slPercent / 100.0);
        decimal targetFraction = (decimal)(targetPercent / 100.0);

        if (side == OrderSide.Buy)
        {
            decimal stopLoss = Math.Round(entryPrice * (1.0m - slFraction), 2);
            decimal target = Math.Round(entryPrice * (1.0m + targetFraction), 2);
            return (stopLoss, target);
        }
        else
        {
            decimal stopLoss = Math.Round(entryPrice * (1.0m + slFraction), 2);
            decimal target = Math.Round(entryPrice * (1.0m - targetFraction), 2);
            return (stopLoss, target);
        }
    }

    public int CalculatePositionSize(decimal availableCapital, decimal maxCapitalPerTrade, decimal price)
    {
        if (price <= 0) return 0;
        decimal capitalToUse = Math.Min(availableCapital, maxCapitalPerTrade);
        int qty = (int)(capitalToUse / price);
        return Math.Max(1, qty);
    }
}
