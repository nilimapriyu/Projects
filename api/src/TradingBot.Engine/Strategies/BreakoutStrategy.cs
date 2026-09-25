using TradingBot.Core.Entities;
using TradingBot.Core.Enums;

namespace TradingBot.Engine.Strategies;

public class BreakoutStrategy : IStrategy
{
    public string Name => "Support/Resistance Breakout";
    public string Description => "Detects volume-confirmed 20-period high/low breakouts.";

    public TradingSignal? Evaluate(string symbol, List<Candle> candles)
    {
        if (candles == null || candles.Count < 20) return null;

        var lookback = candles.Take(candles.Count - 1).TakeLast(19).ToList();
        var current = candles[^1];

        decimal highestHigh = lookback.Max(c => c.High);
        decimal lowestLow = lookback.Min(c => c.Low);
        double avgVolume = lookback.Average(c => c.Volume);

        if (current.Close > highestHigh && current.Volume > (avgVolume * 1.3))
        {
            return new TradingSignal
            {
                Symbol = symbol,
                SignalType = SignalType.Buy,
                StrategyName = "20-High Breakout",
                Price = current.Close,
                Timestamp = DateTime.UtcNow,
                TriggerReason = $"Price (₹{current.Close}) broke 20-period resistance high (₹{highestHigh}) with 130% volume surge."
            };
        }

        return null;
    }
}
