using TradingBot.Core.Entities;

namespace TradingBot.Engine.Strategies;

public interface IStrategy
{
    string Name { get; }
    string Description { get; }
    TradingSignal? Evaluate(string symbol, List<Candle> candles);
}
