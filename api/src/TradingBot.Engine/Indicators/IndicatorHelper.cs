using Skender.Stock.Indicators;
using TradingBot.Core.Entities;

namespace TradingBot.Engine.Indicators;

public static class IndicatorHelper
{
    public static IEnumerable<Quote> ToQuotes(this IEnumerable<Candle> candles)
    {
        return candles.Select(c => new Quote
        {
            Date = c.Timestamp,
            Open = c.Open,
            High = c.High,
            Low = c.Low,
            Close = c.Close,
            Volume = c.Volume
        });
    }
}
