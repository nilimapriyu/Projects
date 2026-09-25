using TradingBot.Core.Entities;
using TradingBot.Core.Enums;

namespace TradingBot.Core.Interfaces.Services;

public interface IBrokerService
{
    TradingMode SupportedMode { get; }
    Task<bool> AuthenticateAsync();
    Task<decimal> GetAccountBalanceAsync();
    Task<decimal> GetLtpAsync(string symbol, string token);
    Task<List<Candle>> GetHistoricalCandlesAsync(string symbol, string token, CandleInterval interval, int candleCount = 100);
    Task<Order> PlaceOrderAsync(Order order);
    Task<bool> CancelOrderAsync(string brokerOrderId);
    Task<List<Position>> GetPositionsAsync();
}
