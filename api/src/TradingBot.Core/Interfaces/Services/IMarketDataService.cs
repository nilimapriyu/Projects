using TradingBot.Core.DTOs;
using TradingBot.Core.Entities;
using TradingBot.Core.Enums;

namespace TradingBot.Core.Interfaces.Services;

public interface IMarketDataService
{
    Task<MarketQuoteDto> GetRealQuoteAsync(string symbol, string token);
    Task<List<Candle>> GetRealHistoricalCandlesAsync(string symbol, string token, CandleInterval interval, int candleCount = 100);
    bool IsMarketOpen();
    string GetMarketStatusText();
}
