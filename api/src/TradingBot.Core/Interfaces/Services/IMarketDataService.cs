using TradingBot.Core.DTOs;
using TradingBot.Core.Entities;
using TradingBot.Core.Enums;

namespace TradingBot.Core.Interfaces.Services;

public interface IMarketDataService
{
    Task<MarketQuoteDto> GetRealQuoteAsync(string symbol, string token, string exchange = "NSE");
    Task<List<Candle>> GetRealHistoricalCandlesAsync(string symbol, string token, CandleInterval interval, int candleCount = 2000, string exchange = "NSE");
    Task<List<Candle>> GetHistoricalCandlesDateRangeAsync(string symbol, string token, CandleInterval interval, DateTime start, DateTime end, string exchange = "NSE");
    Task<List<Candle>> GetOlderCandlesAsync(string symbol, string token, CandleInterval interval, long beforeTimestamp, int count = 500, string exchange = "NSE");
    Task<List<MarketSearchDto>> SearchInstrumentsAsync(string query, string exchange = "ALL");
    Task<OptionChainDto> GetOptionChainAsync(string underlyingSymbol, string? expiryDate);
    Task<FnoSignalDto> GetFnoAiTradeSuggestionAsync(string underlying, decimal userMoneyLimit);
    Task<BacktestResultDto> RunHistoricalBacktestAsync(BacktestRequestDto request);
    Task<BacktestResultDto> RunFnoHistoricalBacktestAsync(FnoBacktestRequestDto request);
    bool IsMarketOpen();
    string GetMarketStatusText();
    Task<AiMarketOutlookDto> GetAiMarketOutlookAsync();
    Task<AiContextTradeAlertDto> GetAiContextTradeAlertAsync(string symbol, bool isFno, string exchange = "NSE", decimal capitalLimit = 100000m);
    Task<AiChatResponseDto> ProcessAiChatAsync(AiChatRequestDto request);
}
