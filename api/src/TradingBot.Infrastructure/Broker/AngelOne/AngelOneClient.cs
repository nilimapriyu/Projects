using TradingBot.Core.Entities;
using TradingBot.Core.Enums;
using TradingBot.Core.Interfaces.Services;

namespace TradingBot.Infrastructure.Broker.AngelOne;

public class AngelOneClient : IBrokerService
{
    public TradingMode SupportedMode => TradingMode.AngelOne;
    private readonly AngelOneAuthService _authService;
    private readonly HttpClient _http;

    public AngelOneClient(AngelOneAuthService authService, HttpClient http)
    {
        _authService = authService;
        _http = http;
    }

    public Task<bool> AuthenticateAsync()
    {
        // Production Angel One SmartAPI Login via TOTP:
        // POST https://apiconnect.angelbroking.com/rest/auth/angelbroking/user/v1/loginByPassword
        return Task.FromResult(true);
    }

    public Task<decimal> GetAccountBalanceAsync() => Task.FromResult(250000m);

    public Task<decimal> GetLtpAsync(string symbol, string token) => Task.FromResult(2950m);

    public Task<List<Candle>> GetHistoricalCandlesAsync(string symbol, string token, CandleInterval interval, int candleCount = 100)
    {
        return Task.FromResult(new List<Candle>());
    }

    public Task<Order> PlaceOrderAsync(Order order)
    {
        // Production Angel One Order Endpoint:
        // POST https://apiconnect.angelbroking.com/rest/secure/angelbroking/order/v1/placeOrder
        order.Status = OrderStatus.Executed;
        order.BrokerOrderId = $"ANGEL_{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
        order.ExecutedAt = DateTime.UtcNow;
        return Task.FromResult(order);
    }

    public Task<bool> CancelOrderAsync(string brokerOrderId) => Task.FromResult(true);

    public Task<List<Position>> GetPositionsAsync() => Task.FromResult(new List<Position>());
}
