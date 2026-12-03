using Skender.Stock.Indicators;
using TradingBot.Core.Entities;
using TradingBot.Core.Enums;
using TradingBot.Engine.Indicators;

namespace TradingBot.Engine.Strategies;

public class EmaCrossoverStrategy : IStrategy
{
    public string Name => "EMA 9/21 Crossover + RSI";
    public string Description => "Golden Crossover (EMA 9 crosses above EMA 21 with RSI > 50) and Death Crossover.";

    public TradingSignal? Evaluate(string symbol, List<Candle> candles)
    {
        if (candles == null || candles.Count < 25) return null;

        var quotes = candles.ToQuotes().ToList();
        var ema9 = quotes.GetEma(9).ToList();
        var ema21 = quotes.GetEma(21).ToList();
        var rsi = quotes.GetRsi(14).ToList();

        if (ema9.Count < 2 || ema21.Count < 2 || rsi.Count < 1) return null;

        var prevEma9 = ema9[^2].Ema;
        var currEma9 = ema9[^1].Ema;
        var prevEma21 = ema21[^2].Ema;
        var currEma21 = ema21[^1].Ema;
        var currRsi = rsi[^1].Rsi;

        if (!prevEma9.HasValue || !currEma9.HasValue || !prevEma21.HasValue || !currEma21.HasValue || !currRsi.HasValue)
            return null;

        var currentClose = candles[^1].Close;

        // Golden Cross
        if (prevEma9 <= prevEma21 && currEma9 > currEma21 && currRsi > 45 && currRsi < 70)
        {
            return new TradingSignal
            {
                Symbol = symbol,
                SignalType = SignalType.Buy,
                StrategyName = "EMA 9/21 Golden Cross",
                Price = currentClose,
                Timestamp = DateTime.UtcNow,
                TriggerReason = $"EMA 9 ({currEma9:F2}) crossed ABOVE EMA 21 ({currEma21:F2}) with confirmed bullish RSI ({currRsi:F1})"
            };
        }

        // Death Cross
        if (prevEma9 >= prevEma21 && currEma9 < currEma21 && currRsi < 55)
        {
            return new TradingSignal
            {
                Symbol = symbol,
                SignalType = SignalType.Sell,
                StrategyName = "EMA 9/21 Death Cross",
                Price = currentClose,
                Timestamp = DateTime.UtcNow,
                TriggerReason = $"EMA 9 ({currEma9:F2}) crossed BELOW EMA 21 ({currEma21:F2}) with bearish momentum (RSI {currRsi:F1})"
            };
        }

        return null;
    }
}
