using TradingBot.Core.Entities;
using TradingBot.Core.Enums;
using TradingBot.Core.Interfaces.Services;

namespace TradingBot.Infrastructure.Broker.PaperTrading;

public class PaperBrokerService : IBrokerService
{
    public TradingMode SupportedMode => TradingMode.Paper;
    private decimal _virtualBalance = 100000m;
    private readonly IMarketDataService _marketData;

    public PaperBrokerService(IMarketDataService marketData)
    {
        _marketData = marketData;
    }

    public Task<bool> AuthenticateAsync() => Task.FromResult(true);

    public Task<decimal> GetAccountBalanceAsync() => Task.FromResult(_virtualBalance);

    public async Task<decimal> GetLtpAsync(string symbol, string token)
    {
        var quote = await _marketData.GetRealQuoteAsync(symbol, token);
        return quote.LastPrice;
    }

    public Task<List<Candle>> GetHistoricalCandlesAsync(string symbol, string token, CandleInterval interval, int candleCount = 100)
    {
        return _marketData.GetRealHistoricalCandlesAsync(symbol, token, interval, candleCount);
    }

    public async Task<Order> PlaceOrderAsync(Order order)
    {
        // Execute against 100% REAL current market price (LTP)
        var realQuote = await _marketData.GetRealQuoteAsync(order.Symbol, "");
        if (realQuote.LastPrice > 0)
        {
            order.Price = realQuote.LastPrice;
        }

        order.Status = OrderStatus.Executed;
        order.BrokerOrderId = $"PAPER_{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
        order.ExecutedAt = DateTime.UtcNow;

        decimal tradeValue = order.Price * order.Quantity;
        if (order.Side == OrderSide.Buy)
        {
            _virtualBalance -= tradeValue;
        }
        else
        {
            _virtualBalance += tradeValue;
        }

        return order;
    }

    public Task<bool> CancelOrderAsync(string brokerOrderId) => Task.FromResult(true);

    public Task<List<Position>> GetPositionsAsync() => Task.FromResult(new List<Position>());
}
