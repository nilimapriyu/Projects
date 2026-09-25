using TradingBot.Core.Entities;
using TradingBot.Core.Enums;
using TradingBot.Core.Interfaces.Services;

namespace TradingBot.Infrastructure.Broker.PaperTrading;

public class PaperBrokerService : IBrokerService
{
    public TradingMode SupportedMode => TradingMode.Paper;
    private decimal _simulatedBalance = 100000m;
    private readonly Random _rand = new();

    public Task<bool> AuthenticateAsync() => Task.FromResult(true);

    public Task<decimal> GetAccountBalanceAsync() => Task.FromResult(_simulatedBalance);

    public Task<decimal> GetLtpAsync(string symbol, string token)
    {
        decimal basePrice = symbol switch
        {
            "RELIANCE" => 2950m,
            "TCS" => 4210m,
            "INFY" => 1890m,
            "HDFCBANK" => 1650m,
            _ => 1000m
        };
        decimal jitter = (decimal)(_rand.NextDouble() * 4.0 - 2.0);
        return Task.FromResult(Math.Round(basePrice + jitter, 2));
    }

    public Task<List<Candle>> GetHistoricalCandlesAsync(string symbol, string token, CandleInterval interval, int candleCount = 100)
    {
        var list = new List<Candle>();
        decimal currentPrice = symbol switch
        {
            "RELIANCE" => 2950m,
            "TCS" => 4210m,
            "INFY" => 1890m,
            "HDFCBANK" => 1650m,
            _ => 1000m
        };

        var now = DateTime.UtcNow;
        for (int i = candleCount; i >= 0; i--)
        {
            var time = now.AddMinutes(-i * (int)interval);
            decimal delta = (decimal)(_rand.NextDouble() * 10.0 - 5.0);
            decimal open = currentPrice;
            decimal close = currentPrice + delta;
            decimal high = Math.Max(open, close) + (decimal)(_rand.NextDouble() * 3.0);
            decimal low = Math.Min(open, close) - (decimal)(_rand.NextDouble() * 3.0);
            long volume = _rand.Next(1000, 50000);

            list.Add(new Candle
            {
                Symbol = symbol,
                Timestamp = time,
                Open = Math.Round(open, 2),
                High = Math.Round(high, 2),
                Low = Math.Round(low, 2),
                Close = Math.Round(close, 2),
                Volume = volume
            });
            currentPrice = close;
        }

        return Task.FromResult(list);
    }

    public Task<Order> PlaceOrderAsync(Order order)
    {
        order.Status = OrderStatus.Executed;
        order.BrokerOrderId = $"PAPER_{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
        order.ExecutedAt = DateTime.UtcNow;

        decimal tradeValue = order.Price * order.Quantity;
        if (order.Side == OrderSide.Buy)
        {
            _simulatedBalance -= tradeValue;
        }
        else
        {
            _simulatedBalance += tradeValue;
        }

        return Task.FromResult(order);
    }

    public Task<bool> CancelOrderAsync(string brokerOrderId) => Task.FromResult(true);

    public Task<List<Position>> GetPositionsAsync() => Task.FromResult(new List<Position>());
}
