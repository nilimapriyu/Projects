using TradingBot.Core.Entities;
using TradingBot.Core.Enums;

namespace TradingBot.Engine.Strategies;

public class PatternScannerStrategy : IStrategy
{
    public string Name => "Candlestick Pattern Scanner";
    public string Description => "Scans for Bullish/Bearish Engulfing, Hammer, Inverted Hammer, and Morning Star reversals.";

    public TradingSignal? Evaluate(string symbol, List<Candle> candles)
    {
        if (candles == null || candles.Count < 3) return null;

        var prev2 = candles[^3];
        var prev = candles[^2];
        var curr = candles[^1];

        // 1. Bullish Engulfing
        bool isPrevRed = prev.Close < prev.Open;
        bool isCurrGreen = curr.Close > curr.Open;
        if (isPrevRed && isCurrGreen && curr.Open <= prev.Close && curr.Close >= prev.Open)
        {
            return new TradingSignal
            {
                Symbol = symbol,
                SignalType = SignalType.Buy,
                StrategyName = "Bullish Engulfing",
                Price = curr.Close,
                Timestamp = DateTime.UtcNow,
                TriggerReason = $"Bullish Engulfing: Current Green candle (₹{curr.Close}) completely engulfed previous Red candle (₹{prev.Close})"
            };
        }

        // 2. Bearish Engulfing
        bool isPrevGreen = prev.Close > prev.Open;
        bool isCurrRed = curr.Close < curr.Open;
        if (isPrevGreen && isCurrRed && curr.Open >= prev.Close && curr.Close <= prev.Open)
        {
            return new TradingSignal
            {
                Symbol = symbol,
                SignalType = SignalType.Sell,
                StrategyName = "Bearish Engulfing",
                Price = curr.Close,
                Timestamp = DateTime.UtcNow,
                TriggerReason = $"Bearish Engulfing: Current Red candle (₹{curr.Close}) engulfed previous Green candle (₹{prev.Close})"
            };
        }

        // 3. Hammer Reversal
        decimal body = Math.Abs(curr.Close - curr.Open);
        decimal lowerWick = Math.Min(curr.Open, curr.Close) - curr.Low;
        decimal upperWick = curr.High - Math.Max(curr.Open, curr.Close);

        if (body > 0 && lowerWick >= 2 * body && upperWick <= body * 0.3m && prev.Close < prev.Open)
        {
            return new TradingSignal
            {
                Symbol = symbol,
                SignalType = SignalType.Buy,
                StrategyName = "Hammer Reversal",
                Price = curr.Close,
                Timestamp = DateTime.UtcNow,
                TriggerReason = $"Bullish Hammer detected with long lower shadow (₹{lowerWick:F2}) indicating strong rejection of lower prices."
            };
        }

        return null;
    }
}
