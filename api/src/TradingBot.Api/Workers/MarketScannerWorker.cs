using Microsoft.AspNetCore.SignalR;
using TradingBot.Api.Hubs;
using TradingBot.Core.DTOs;
using TradingBot.Core.Entities;
using TradingBot.Core.Interfaces.Repositories;
using TradingBot.Core.Interfaces.Services;
using TradingBot.Infrastructure.Broker;

namespace TradingBot.Api.Workers;

public class MarketScannerWorker : BackgroundService
{
    private readonly ILogger<MarketScannerWorker> _logger;
    private readonly IServiceProvider _serviceProvider;
    private readonly IHubContext<TradingHub, ITradingHubClient> _hubContext;
    private readonly Random _rand = new();

    public MarketScannerWorker(
        ILogger<MarketScannerWorker> logger,
        IServiceProvider serviceProvider,
        IHubContext<TradingHub, ITradingHubClient> hubContext)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
        _hubContext = hubContext;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("MarketScannerWorker started.");

        // Initial Seed Historical Data
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            var factory = scope.ServiceProvider.GetRequiredService<BrokerServiceFactory>();
            var broker = factory.GetBrokerService(Core.Enums.TradingMode.Paper);

            var watchlist = await uow.Watchlist.GetActiveWatchlistAsync(stoppingToken);
            foreach (var item in watchlist)
            {
                var existing = await uow.Candles.GetRecentCandlesAsync(item.Symbol, 10, stoppingToken);
                if (existing.Count == 0)
                {
                    var history = await broker.GetHistoricalCandlesAsync(item.Symbol, item.InstrumentToken, item.Interval, 40);
                    await uow.Candles.AddCandlesAsync(history, stoppingToken);
                }
            }
            await uow.SaveChangesAsync(stoppingToken);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Initial SQL Server connection or seed failed. Worker will retry in loop.");
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                var engine = scope.ServiceProvider.GetRequiredService<ITradingEngineService>();

                IReadOnlyList<WatchlistItem> watchlist;
                try
                {
                    watchlist = await uow.Watchlist.GetActiveWatchlistAsync(stoppingToken);
                    if (watchlist.Count == 0)
                    {
                        watchlist = GetFallbackWatchlist();
                    }
                }
                catch (Exception dbEx)
                {
                    _logger.LogWarning("Database query failed ({Message}). Using in-memory fallback watchlist for market scan.", dbEx.Message);
                    watchlist = GetFallbackWatchlist();
                }

                foreach (var item in watchlist)
                {
                    decimal basePrice = item.Symbol switch
                    {
                        "RELIANCE" => 2950m,
                        "TCS" => 4210m,
                        "INFY" => 1890m,
                        "HDFCBANK" => 1650m,
                        _ => 1000m
                    };

                    decimal change = (decimal)(_rand.NextDouble() * 6.0 - 2.8);
                    decimal lastPrice = Math.Round(basePrice + change, 2);

                    var quote = new MarketQuoteDto
                    {
                        Symbol = item.Symbol,
                        Token = item.InstrumentToken,
                        LastPrice = lastPrice,
                        Open = basePrice - 5m,
                        High = Math.Max(basePrice + 10m, lastPrice + 2m),
                        Low = Math.Min(basePrice - 10m, lastPrice - 2m),
                        Close = basePrice,
                        Change = change,
                        ChangePercent = Math.Round((change / basePrice) * 100m, 2),
                        Volume = _rand.Next(1000, 30000),
                        Timestamp = DateTime.UtcNow
                    };

                    // Broadcast Quote via SignalR
                    await _hubContext.Clients.All.ReceiveQuote(quote);

                    // Add live candle tick
                    var candle = new Candle
                    {
                        Symbol = item.Symbol,
                        Timestamp = DateTime.UtcNow,
                        Open = quote.Open,
                        High = quote.High,
                        Low = quote.Low,
                        Close = quote.LastPrice,
                        Volume = quote.Volume
                    };

                    try
                    {
                        await uow.Candles.AddAsync(candle, stoppingToken);
                        await uow.SaveChangesAsync(stoppingToken);
                    }
                    catch (Exception dbEx)
                    {
                        _logger.LogDebug("Candle tick persistence delayed: {Message}", dbEx.Message);
                    }

                    // Broadcast Candle to TradingView chart
                    await _hubContext.Clients.All.ReceiveCandle(new CandleDto
                    {
                        Time = candle.Timestamp,
                        Open = candle.Open,
                        High = candle.High,
                        Low = candle.Low,
                        Close = candle.Close,
                        Volume = candle.Volume
                    }, item.Symbol);

                    // Feed quote to trading engine
                    await engine.ProcessQuoteTickAsync(quote);
                }

                // Broadcast Bot Status
                try
                {
                    var status = await engine.GetBotStatusAsync();
                    await _hubContext.Clients.All.ReceiveBotStatus(status);
                }
                catch (Exception dbEx)
                {
                    _logger.LogDebug("Status broadcast skipped: {Message}", dbEx.Message);
                }

                await Task.Delay(2000, stoppingToken);
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogError(ex, "Error occurred in MarketScannerWorker tick.");
                await Task.Delay(3000, stoppingToken);
            }
        }
    }

    private static List<WatchlistItem> GetFallbackWatchlist() =>
    [
        new() { Id = 1, Symbol = "RELIANCE", Exchange = "NSE", InstrumentToken = "2885", IsActive = true },
        new() { Id = 2, Symbol = "TCS", Exchange = "NSE", InstrumentToken = "11536", IsActive = true },
        new() { Id = 3, Symbol = "INFY", Exchange = "NSE", InstrumentToken = "1594", IsActive = true },
        new() { Id = 4, Symbol = "HDFCBANK", Exchange = "NSE", InstrumentToken = "1333", IsActive = true }
    ];
}
