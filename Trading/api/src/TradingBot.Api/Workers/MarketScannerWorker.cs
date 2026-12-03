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
    private bool _hasLoggedMarketStatus = false;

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
        _logger.LogInformation("MarketScannerWorker initialized with REAL-TIME Market Data Feed (NSE/BSE).");

        // Initial Seed of 100% Genuine Historical Candles from Exchange
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            var marketData = scope.ServiceProvider.GetRequiredService<IMarketDataService>();

            IReadOnlyList<WatchlistItem> watchlist;
            try
            {
                watchlist = await uow.Watchlist.GetActiveWatchlistAsync(stoppingToken);
                if (watchlist.Count == 0) watchlist = GetFallbackWatchlist();
            }
            catch
            {
                watchlist = GetFallbackWatchlist();
            }

            foreach (var item in watchlist)
            {
                var existing = await uow.Candles.GetRecentCandlesAsync(item.Symbol, 10, stoppingToken);
                if (existing.Count == 0)
                {
                    _logger.LogInformation("Fetching real historical candles for {Symbol} from exchange...", item.Symbol);
                    var realHistory = await marketData.GetRealHistoricalCandlesAsync(item.Symbol, item.InstrumentToken, item.Interval, 60);
                    if (realHistory.Count > 0)
                    {
                        await uow.Candles.AddCandlesAsync(realHistory, stoppingToken);
                    }
                }
            }
            await uow.SaveChangesAsync(stoppingToken);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Initial historical candle seed skipped: {Message}", ex.Message);
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                var engine = scope.ServiceProvider.GetRequiredService<ITradingEngineService>();
                var marketData = scope.ServiceProvider.GetRequiredService<IMarketDataService>();

                bool isMarketOpen = marketData.IsMarketOpen();
                string marketStatusText = marketData.GetMarketStatusText();

                if (!_hasLoggedMarketStatus)
                {
                    _logger.LogInformation("Real Market Status: {Status} (IsOpen: {IsOpen})", marketStatusText, isMarketOpen);
                    _hasLoggedMarketStatus = true;
                }

                IReadOnlyList<WatchlistItem> watchlist;
                try
                {
                    watchlist = await uow.Watchlist.GetActiveWatchlistAsync(stoppingToken);
                    if (watchlist.Count == 0) watchlist = GetFallbackWatchlist();
                }
                catch (Exception dbEx)
                {
                    _logger.LogWarning("Watchlist query failed ({Message}). Using fallback tickers.", dbEx.Message);
                    watchlist = GetFallbackWatchlist();
                }

                foreach (var item in watchlist)
                {
                    // Fetch 100% Genuine Real Market Quote (LTP, Open, High, Low, Close, Volume)
                    var quote = await marketData.GetRealQuoteAsync(item.Symbol, item.InstrumentToken);
                    quote.IsMarketOpen = isMarketOpen;
                    quote.MarketStatusText = marketStatusText;

                    // Broadcast Real Quote via SignalR
                    await _hubContext.Clients.All.ReceiveQuote(quote);

                    // If Market is Open: record candle tick & process strategies
                    // If Market is Closed: DO NOT simulate fake ticks - keep steady at real closing LTP
                    if (isMarketOpen)
                    {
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

                        // Broadcast Live Candle to TradingView chart
                        await _hubContext.Clients.All.ReceiveCandle(new CandleDto
                        {
                            Time = candle.Timestamp,
                            Open = candle.Open,
                            High = candle.High,
                            Low = candle.Low,
                            Close = candle.Close,
                            Volume = candle.Volume
                        }, item.Symbol);

                        // Feed genuine real-time quote to AI trading engine
                        await engine.ProcessQuoteTickAsync(quote);
                    }
                    else
                    {
                        // When market is closed, broadcast the real historical closing bar once to keep chart synced
                        await _hubContext.Clients.All.ReceiveCandle(new CandleDto
                        {
                            Time = quote.Timestamp,
                            Open = quote.Open,
                            High = quote.High,
                            Low = quote.Low,
                            Close = quote.LastPrice,
                            Volume = quote.Volume
                        }, item.Symbol);
                    }
                }

                // Broadcast Bot Status (including Real Market Status)
                try
                {
                    var status = await engine.GetBotStatusAsync();
                    status.IsMarketOpen = isMarketOpen;
                    status.MarketStatusText = marketStatusText;
                    await _hubContext.Clients.All.ReceiveBotStatus(status);
                }
                catch (Exception dbEx)
                {
                    _logger.LogDebug("Status broadcast skipped: {Message}", dbEx.Message);
                }

                // If market is closed, sleep for 8s to prevent unnecessary polling; if open, scan every 3s
                int delayMs = isMarketOpen ? 3000 : 8000;
                await Task.Delay(delayMs, stoppingToken);
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogError(ex, "Error occurred in MarketScannerWorker tick.");
                await Task.Delay(5000, stoppingToken);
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
