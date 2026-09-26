using TradingBot.Core.DTOs;
using TradingBot.Core.Entities;
using TradingBot.Core.Enums;

namespace TradingBot.Core.Interfaces.Services;

public interface IMarketDataService
{
    Task<MarketQuoteDto> GetRealQuoteAsync(string symbol, string token);
    Task<List<Candle>> GetRealHistoricalCandlesAsync(string symbol, string token, CandleInterval interval, int candleCount = 100);
    Task<List<Candle>> GetHistoricalCandlesDateRangeAsync(string symbol, string token, CandleInterval interval, DateTime start, DateTime end);
    Task<List<MarketSearchDto>> SearchInstrumentsAsync(string query);
    Task<OptionChainDto> GetOptionChainAsync(string underlyingSymbol, string? expiryDate);
    Task<FnoSignalDto> GetFnoAiTradeSuggestionAsync(string underlying, decimal userMoneyLimit);
    Task<BacktestResultDto> RunHistoricalBacktestAsync(BacktestRequestDto request);
    Task<BacktestResultDto> RunFnoHistoricalBacktestAsync(FnoBacktestRequestDto request);
    bool IsMarketOpen();
    string GetMarketStatusText();
}
