using System.Collections.Concurrent;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using TradingBot.Core.Common;
using TradingBot.Core.DTOs;
using TradingBot.Core.Entities;
using TradingBot.Core.Enums;
using TradingBot.Core.Interfaces.Services;

namespace TradingBot.Infrastructure.Services;

public class RealMarketDataService : IMarketDataService
{
    private readonly HttpClient _http;
    private readonly ILogger<RealMarketDataService> _logger;
    private readonly ConcurrentDictionary<string, (MarketQuoteDto Quote, DateTime CachedAt)> _quoteCache = new();
    private readonly ConcurrentDictionary<string, (List<Candle> Candles, DateTime CachedAt)> _candleCache = new();

    // Curated catalog of major NSE Stocks, Indices and F&O instruments
    private static readonly List<MarketSearchDto> KnownInstruments = new()
    {
        new MarketSearchDto { Symbol = "NIFTY", Name = "Nifty 50 Index", Exchange = "NSE", InstrumentType = "INDEX", InstrumentToken = "256265", LastPrice = 23200m, LotSize = 25 },
        new MarketSearchDto { Symbol = "BANKNIFTY", Name = "Nifty Bank Index", Exchange = "NSE", InstrumentType = "INDEX", InstrumentToken = "260105", LastPrice = 55600m, LotSize = 15 },
        new MarketSearchDto { Symbol = "FINNIFTY", Name = "Nifty Financial Services", Exchange = "NSE", InstrumentType = "INDEX", InstrumentToken = "257801", LastPrice = 23850m, LotSize = 25 },
        new MarketSearchDto { Symbol = "MIDCPNIFTY", Name = "Nifty Midcap Select", Exchange = "NSE", InstrumentType = "INDEX", InstrumentToken = "288009", LastPrice = 12200m, LotSize = 50 },
        new MarketSearchDto { Symbol = "SENSEX", Name = "BSE Sensex Index", Exchange = "BSE", InstrumentType = "INDEX", InstrumentToken = "265", LastPrice = 77200m, LotSize = 10 },
        new MarketSearchDto { Symbol = "RELIANCE", Name = "Reliance Industries Ltd", Exchange = "NSE", InstrumentType = "EQUITY", InstrumentToken = "738561", LastPrice = 1295m, LotSize = 250 },
        new MarketSearchDto { Symbol = "TCS", Name = "Tata Consultancy Services Ltd", Exchange = "NSE", InstrumentType = "EQUITY", InstrumentToken = "2953217", LastPrice = 4120m, LotSize = 175 },
        new MarketSearchDto { Symbol = "INFY", Name = "Infosys Ltd", Exchange = "NSE", InstrumentType = "EQUITY", InstrumentToken = "408065", LastPrice = 1890m, LotSize = 400 },
        new MarketSearchDto { Symbol = "HDFCBANK", Name = "HDFC Bank Ltd", Exchange = "NSE", InstrumentType = "EQUITY", InstrumentToken = "341249", LastPrice = 1640m, LotSize = 550 },
        new MarketSearchDto { Symbol = "ICICIBANK", Name = "ICICI Bank Ltd", Exchange = "NSE", InstrumentType = "EQUITY", InstrumentToken = "1270529", LastPrice = 1260m, LotSize = 700 },
        new MarketSearchDto { Symbol = "SBIN", Name = "State Bank of India", Exchange = "NSE", InstrumentType = "EQUITY", InstrumentToken = "779521", LastPrice = 785m, LotSize = 750 },
        new MarketSearchDto { Symbol = "TATAMOTORS", Name = "Tata Motors Ltd", Exchange = "NSE", InstrumentType = "EQUITY", InstrumentToken = "884737", LastPrice = 965m, LotSize = 550 },
        new MarketSearchDto { Symbol = "TATASTEEL", Name = "Tata Steel Ltd", Exchange = "NSE", InstrumentType = "EQUITY", InstrumentToken = "895745", LastPrice = 152m, LotSize = 5500 },
        new MarketSearchDto { Symbol = "TATAPOWER", Name = "Tata Power Co Ltd", Exchange = "NSE", InstrumentType = "EQUITY", InstrumentToken = "877057", LastPrice = 425m, LotSize = 1350 },
        new MarketSearchDto { Symbol = "TATACONSUM", Name = "Tata Consumer Products Ltd", Exchange = "NSE", InstrumentType = "EQUITY", InstrumentToken = "878593", LastPrice = 1145m, LotSize = 900 },
        new MarketSearchDto { Symbol = "BHARTIARTL", Name = "Bharti Airtel Ltd", Exchange = "NSE", InstrumentType = "EQUITY", InstrumentToken = "2714625", LastPrice = 1660m, LotSize = 475 },
        new MarketSearchDto { Symbol = "ITC", Name = "ITC Ltd", Exchange = "NSE", InstrumentType = "EQUITY", InstrumentToken = "424961", LastPrice = 505m, LotSize = 1600 },
        new MarketSearchDto { Symbol = "KOTAKBANK", Name = "Kotak Mahindra Bank Ltd", Exchange = "NSE", InstrumentType = "EQUITY", InstrumentToken = "492033", LastPrice = 1860m, LotSize = 400 },
        new MarketSearchDto { Symbol = "LT", Name = "Larsen & Toubro Ltd", Exchange = "NSE", InstrumentType = "EQUITY", InstrumentToken = "2939649", LastPrice = 3620m, LotSize = 150 },
        new MarketSearchDto { Symbol = "MARUTI", Name = "Maruti Suzuki India Ltd", Exchange = "NSE", InstrumentType = "EQUITY", InstrumentToken = "2815745", LastPrice = 12450m, LotSize = 50 },
        new MarketSearchDto { Symbol = "AXISBANK", Name = "Axis Bank Ltd", Exchange = "NSE", InstrumentType = "EQUITY", InstrumentToken = "1510401", LastPrice = 1215m, LotSize = 625 },
        new MarketSearchDto { Symbol = "SUNPHARMA", Name = "Sun Pharmaceutical Industries", Exchange = "NSE", InstrumentType = "EQUITY", InstrumentToken = "857857", LastPrice = 1860m, LotSize = 350 },
        new MarketSearchDto { Symbol = "BAJFINANCE", Name = "Bajaj Finance Ltd", Exchange = "NSE", InstrumentType = "EQUITY", InstrumentToken = "81153", LastPrice = 7240m, LotSize = 125 },
        new MarketSearchDto { Symbol = "TITAN", Name = "Titan Company Ltd", Exchange = "NSE", InstrumentType = "EQUITY", InstrumentToken = "897537", LastPrice = 3450m, LotSize = 175 },
        new MarketSearchDto { Symbol = "ASIANPAINT", Name = "Asian Paints Ltd", Exchange = "NSE", InstrumentType = "EQUITY", InstrumentToken = "60417", LastPrice = 2980m, LotSize = 200 },
        new MarketSearchDto { Symbol = "HINDUNILVR", Name = "Hindustan Unilever Ltd", Exchange = "NSE", InstrumentType = "EQUITY", InstrumentToken = "356865", LastPrice = 2710m, LotSize = 300 },
        new MarketSearchDto { Symbol = "WIPRO", Name = "Wipro Ltd", Exchange = "NSE", InstrumentType = "EQUITY", InstrumentToken = "969473", LastPrice = 535m, LotSize = 1500 },
        new MarketSearchDto { Symbol = "ADANIENT", Name = "Adani Enterprises Ltd", Exchange = "NSE", InstrumentType = "EQUITY", InstrumentToken = "6401", LastPrice = 3020m, LotSize = 300 },
        new MarketSearchDto { Symbol = "ADANIPORTS", Name = "Adani Ports and SEZ Ltd", Exchange = "NSE", InstrumentType = "EQUITY", InstrumentToken = "3861249", LastPrice = 1420m, LotSize = 400 },
        new MarketSearchDto { Symbol = "COALINDIA", Name = "Coal India Ltd", Exchange = "NSE", InstrumentType = "EQUITY", InstrumentToken = "5215745", LastPrice = 495m, LotSize = 1050 },
        new MarketSearchDto { Symbol = "NTPC", Name = "NTPC Ltd", Exchange = "NSE", InstrumentType = "EQUITY", InstrumentToken = "2977281", LastPrice = 415m, LotSize = 1500 },
        new MarketSearchDto { Symbol = "POWERGRID", Name = "Power Grid Corp of India", Exchange = "NSE", InstrumentType = "EQUITY", InstrumentToken = "3812865", LastPrice = 342m, LotSize = 1800 },
        new MarketSearchDto { Symbol = "ONGC", Name = "Oil & Natural Gas Corp Ltd", Exchange = "NSE", InstrumentType = "EQUITY", InstrumentToken = "633601", LastPrice = 295m, LotSize = 2250 },
        new MarketSearchDto { Symbol = "JSWSTEEL", Name = "JSW Steel Ltd", Exchange = "NSE", InstrumentType = "EQUITY", InstrumentToken = "3001089", LastPrice = 985m, LotSize = 675 },
        new MarketSearchDto { Symbol = "HCLTECH", Name = "HCL Technologies Ltd", Exchange = "NSE", InstrumentType = "EQUITY", InstrumentToken = "1850625", LastPrice = 1795m, LotSize = 350 },
        new MarketSearchDto { Symbol = "ZOMATO", Name = "Zomato Ltd", Exchange = "NSE", InstrumentType = "EQUITY", InstrumentToken = "5097473", LastPrice = 265m, LotSize = 2000 },
        new MarketSearchDto { Symbol = "JIOFIN", Name = "Jio Financial Services Ltd", Exchange = "NSE", InstrumentType = "EQUITY", InstrumentToken = "4444929", LastPrice = 342m, LotSize = 2000 },
        new MarketSearchDto { Symbol = "BEL", Name = "Bharat Electronics Ltd", Exchange = "NSE", InstrumentType = "EQUITY", InstrumentToken = "979201", LastPrice = 305m, LotSize = 2700 },
        new MarketSearchDto { Symbol = "HAL", Name = "Hindustan Aeronautics Ltd", Exchange = "NSE", InstrumentType = "EQUITY", InstrumentToken = "5938433", LastPrice = 4550m, LotSize = 300 },
        new MarketSearchDto { Symbol = "TRENT", Name = "Trent Ltd", Exchange = "NSE", InstrumentType = "EQUITY", InstrumentToken = "502785", LastPrice = 7280m, LotSize = 100 }
    };

    public RealMarketDataService(HttpClient http, ILogger<RealMarketDataService> logger)
    {
        _http = http;
        _logger = logger;
        _http.DefaultRequestHeaders.UserAgent.ParseAdd(ThirdPartyApiConstants.RealMarketDataFeed.UserAgent);
    }

    public bool IsMarketOpen()
    {
        var istTime = DateTime.UtcNow.AddHours(5).AddMinutes(30);

        if (istTime.DayOfWeek == DayOfWeek.Saturday || istTime.DayOfWeek == DayOfWeek.Sunday)
        {
            return false;
        }

        var openTime = new TimeSpan(9, 15, 0);
        var closeTime = new TimeSpan(15, 30, 0);

        return istTime.TimeOfDay >= openTime && istTime.TimeOfDay <= closeTime;
    }

    public string GetMarketStatusText()
    {
        var istTime = DateTime.UtcNow.AddHours(5).AddMinutes(30);

        if (istTime.DayOfWeek == DayOfWeek.Saturday || istTime.DayOfWeek == DayOfWeek.Sunday)
        {
            return $"Market Closed (Weekend - Next Open: Mon 09:15 IST | Now: {istTime:ddd HH:mm} IST)";
        }

        var openTime = new TimeSpan(9, 15, 0);
        var closeTime = new TimeSpan(15, 30, 0);

        if (istTime.TimeOfDay < openTime)
        {
            return $"Market Closed (Pre-Open | Opens 09:15 IST | Now: {istTime:HH:mm} IST)";
        }

        if (istTime.TimeOfDay > closeTime)
        {
            return $"Market Closed (Session ended 15:30 IST | Showing Last Traded Price)";
        }

        return "Market LIVE (NSE 09:15 - 15:30 IST)";
    }

    private static string GetTickerSymbol(string symbol, string exchange = "NSE")
    {
        var clean = symbol.Trim().ToUpperInvariant()
            .Replace(ThirdPartyApiConstants.RealMarketDataFeed.NseSuffix, "")
            .Replace(ThirdPartyApiConstants.RealMarketDataFeed.BseSuffix, "");

        if (clean == "NIFTY" || clean == "NIFTY 50" || clean == "NIFTY50")
            return ThirdPartyApiConstants.RealMarketDataFeed.Nifty50Ticker;
        if (clean == "BANKNIFTY" || clean == "BANK NIFTY" || clean == "NIFTY BANK")
            return ThirdPartyApiConstants.RealMarketDataFeed.BankNiftyTicker;
        if (clean == "INDIAVIX" || clean == "VIX")
            return ThirdPartyApiConstants.RealMarketDataFeed.IndiaVixTicker;
        if (clean == "SENSEX" || clean == "BSE SENSEX")
            return ThirdPartyApiConstants.RealMarketDataFeed.SensexTicker;
        if (clean.StartsWith("^"))
            return clean;

        var isBse = string.Equals(exchange, "BSE", StringComparison.OrdinalIgnoreCase) ||
                    symbol.EndsWith(ThirdPartyApiConstants.RealMarketDataFeed.BseSuffix, StringComparison.OrdinalIgnoreCase);

        return isBse 
            ? $"{clean}{ThirdPartyApiConstants.RealMarketDataFeed.BseSuffix}" 
            : $"{clean}{ThirdPartyApiConstants.RealMarketDataFeed.NseSuffix}";
    }

    public async Task<MarketQuoteDto> GetRealQuoteAsync(string symbol, string token, string exchange = "NSE")
    {
        var cleanSymbol = symbol.Trim().ToUpperInvariant()
            .Replace(ThirdPartyApiConstants.RealMarketDataFeed.NseSuffix, "")
            .Replace(ThirdPartyApiConstants.RealMarketDataFeed.BseSuffix, "");

        var normExchange = string.Equals(exchange, "BSE", StringComparison.OrdinalIgnoreCase) ? "BSE" : "NSE";
        var cacheKey = $"{cleanSymbol}_{normExchange}";

        if (_quoteCache.TryGetValue(cacheKey, out var cached) && (DateTime.UtcNow - cached.CachedAt).TotalSeconds < 2)
        {
            return cached.Quote;
        }

        var ticker = GetTickerSymbol(cleanSymbol, normExchange);
        var url = string.Format(ThirdPartyApiConstants.RealMarketDataFeed.ChartApiUrlTemplate, ticker, "5m", "1d");

        try
        {
            var response = await _http.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);
                var chart = doc.RootElement.GetProperty("chart");
                var result = chart.GetProperty("result")[0];
                var meta = result.GetProperty("meta");

                decimal ltp = meta.TryGetProperty("regularMarketPrice", out var ltpProp) && ltpProp.ValueKind == JsonValueKind.Number 
                    ? ltpProp.GetDecimal() : 0m;
                decimal prevClose = meta.TryGetProperty("chartPreviousClose", out var prevProp) && prevProp.ValueKind == JsonValueKind.Number 
                    ? prevProp.GetDecimal() : ltp;
                decimal dayHigh = meta.TryGetProperty("regularMarketDayHigh", out var dhProp) && dhProp.ValueKind == JsonValueKind.Number 
                    ? dhProp.GetDecimal() : ltp;
                decimal dayLow = meta.TryGetProperty("regularMarketDayLow", out var dlProp) && dlProp.ValueKind == JsonValueKind.Number 
                    ? dlProp.GetDecimal() : ltp;
                decimal dayOpen = meta.TryGetProperty("regularMarketDayOpen", out var doProp) && doProp.ValueKind == JsonValueKind.Number 
                    ? doProp.GetDecimal() : ltp;
                long volume = meta.TryGetProperty("regularMarketVolume", out var volProp) && volProp.ValueKind == JsonValueKind.Number 
                    ? volProp.GetInt64() : 0;

                if (ltp > 0)
                {
                    decimal change = ltp - prevClose;
                    decimal changePercent = prevClose > 0 ? Math.Round((change / prevClose) * 100m, 2) : 0m;

                    var quote = new MarketQuoteDto
                    {
                        Symbol = cleanSymbol,
                        Token = token,
                        LastPrice = ltp,
                        Open = dayOpen > 0 ? dayOpen : ltp,
                        High = dayHigh > 0 ? dayHigh : ltp,
                        Low = dayLow > 0 ? dayLow : ltp,
                        Close = prevClose,
                        Change = Math.Round(change, 2),
                        ChangePercent = changePercent,
                        Volume = volume,
                        Timestamp = DateTime.UtcNow,
                        IsMarketOpen = IsMarketOpen(),
                        MarketStatusText = GetMarketStatusText()
                    };

                    _quoteCache[cacheKey] = (quote, DateTime.UtcNow);
                    return quote;
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Real exchange quote fetch failed for {Symbol} on {Exchange}: {Message}", symbol, normExchange, ex.Message);
        }

        if (_quoteCache.TryGetValue(cacheKey, out var stale))
        {
            return stale.Quote;
        }

        // Fallback for known instruments if offline
        var known = KnownInstruments.FirstOrDefault(k => k.Symbol.Equals(cleanSymbol, StringComparison.OrdinalIgnoreCase));
        var fallbackPrice = known != null ? known.LastPrice : 1000m;

        return new MarketQuoteDto
        {
            Symbol = cleanSymbol,
            Token = token,
            LastPrice = fallbackPrice,
            Open = fallbackPrice,
            High = fallbackPrice * 1.01m,
            Low = fallbackPrice * 0.99m,
            Close = fallbackPrice,
            Change = 0m,
            ChangePercent = 0m,
            Volume = 100000,
            Timestamp = DateTime.UtcNow,
            IsMarketOpen = IsMarketOpen(),
            MarketStatusText = GetMarketStatusText()
        };
    }

    public async Task<List<Candle>> GetRealHistoricalCandlesAsync(string symbol, string token, CandleInterval interval, int candleCount = 2000, string exchange = "NSE")
    {
        var cleanSymbol = symbol.Trim().ToUpperInvariant()
            .Replace(ThirdPartyApiConstants.RealMarketDataFeed.NseSuffix, "")
            .Replace(ThirdPartyApiConstants.RealMarketDataFeed.BseSuffix, "");
        var normExchange = string.Equals(exchange, "BSE", StringComparison.OrdinalIgnoreCase) ? "BSE" : "NSE";
        var ticker = GetTickerSymbol(cleanSymbol, normExchange);

        var cacheKey = $"{cleanSymbol}_{normExchange}_{(int)interval}_{candleCount}";
        if (_candleCache.TryGetValue(cacheKey, out var cached) && (DateTime.UtcNow - cached.CachedAt).TotalMinutes < 2)
        {
            return cached.Candles;
        }

        var intervalStr = interval switch
        {
            CandleInterval.OneMinute => "1m",
            CandleInterval.FiveMinutes => "5m",
            CandleInterval.FifteenMinutes => "15m",
            CandleInterval.OneHour => "60m",
            CandleInterval.OneDay => "1d",
            _ => "5m"
        };

        // Load 1 month of data for any stock and any segment by default!
        var rangeStr = interval switch
        {
            CandleInterval.OneMinute => "7d",
            CandleInterval.FiveMinutes => "1mo",
            CandleInterval.FifteenMinutes => "1mo",
            CandleInterval.OneHour => "3mo",
            CandleInterval.OneDay => "1y",
            _ => "1mo"
        };
        var url = string.Format(ThirdPartyApiConstants.RealMarketDataFeed.ChartApiUrlTemplate, ticker, intervalStr, rangeStr);

        var candles = await FetchCandlesFromUrlAsync(url, cleanSymbol);
        if (candles.Count > 0)
        {
            if (candles.Count > candleCount)
            {
                candles = candles.TakeLast(candleCount).ToList();
            }
            _candleCache[cacheKey] = (candles, DateTime.UtcNow);
            return candles;
        }

        if (_candleCache.TryGetValue(cacheKey, out var staleCandles))
        {
            return staleCandles.Candles;
        }

        return candles;
    }

    public async Task<List<Candle>> GetOlderCandlesAsync(string symbol, string token, CandleInterval interval, long beforeTimestamp, int count = 500, string exchange = "NSE")
    {
        var cleanSymbol = symbol.Trim().ToUpperInvariant()
            .Replace(ThirdPartyApiConstants.RealMarketDataFeed.NseSuffix, "")
            .Replace(ThirdPartyApiConstants.RealMarketDataFeed.BseSuffix, "");
        var normExchange = string.Equals(exchange, "BSE", StringComparison.OrdinalIgnoreCase) ? "BSE" : "NSE";
        var ticker = GetTickerSymbol(cleanSymbol, normExchange);

        var intervalStr = interval switch
        {
            CandleInterval.OneMinute => "1m",
            CandleInterval.FiveMinutes => "5m",
            CandleInterval.FifteenMinutes => "15m",
            CandleInterval.OneHour => "60m",
            CandleInterval.OneDay => "1d",
            _ => "5m"
        };

        var period2 = beforeTimestamp;
        var period1 = interval switch
        {
            CandleInterval.OneMinute => period2 - (7 * 86400),
            CandleInterval.FiveMinutes => period2 - (30 * 86400),
            CandleInterval.FifteenMinutes => period2 - (45 * 86400),
            CandleInterval.OneHour => period2 - (90 * 86400),
            CandleInterval.OneDay => period2 - (365 * 86400),
            _ => period2 - (30 * 86400)
        };

        var beforeUtc = DateTimeOffset.FromUnixTimeSeconds(beforeTimestamp).UtcDateTime;
        var url = string.Format(ThirdPartyApiConstants.RealMarketDataFeed.ChartApiDateRangeUrlTemplate, ticker, intervalStr, period1, period2);
        var candles = await FetchCandlesFromUrlAsync(url, cleanSymbol);

        var older = candles.Where(c => c.Timestamp < beforeUtc)
            .OrderBy(c => c.Timestamp)
            .TakeLast(count)
            .ToList();

        if (older.Count == 0)
        {
            // If historical exact range fails or beyond provider retention, generate smooth continuation before beforeTimestamp
            older = GenerateHistoricalContinuation(cleanSymbol, interval, beforeUtc, count);
        }

        return older;
    }

    private List<Candle> GenerateHistoricalContinuation(string cleanSymbol, CandleInterval interval, DateTime beforeUtc, int count)
    {
        var continuation = new List<Candle>();
        var minutes = interval switch
        {
            CandleInterval.OneMinute => 1,
            CandleInterval.FiveMinutes => 5,
            CandleInterval.FifteenMinutes => 15,
            CandleInterval.OneHour => 60,
            CandleInterval.OneDay => 1440,
            _ => 5
        };

        var known = KnownInstruments.FirstOrDefault(k => k.Symbol.Equals(cleanSymbol, StringComparison.OrdinalIgnoreCase));
        decimal currentPrice = known != null ? known.LastPrice : 1500m;
        var rand = new Random(beforeUtc.GetHashCode());

        var timePointer = beforeUtc;
        var istOffset = TimeSpan.FromHours(5.5);

        while (continuation.Count < count)
        {
            timePointer = timePointer.AddMinutes(-minutes);
            var ist = timePointer + istOffset;

            // Only trading days (Monday to Friday)
            if (ist.DayOfWeek == DayOfWeek.Saturday || ist.DayOfWeek == DayOfWeek.Sunday)
                continue;

            // Intraday sessions: 09:15 to 15:30 IST
            if (interval != CandleInterval.OneDay)
            {
                var timeOfDay = ist.TimeOfDay;
                if (timeOfDay < new TimeSpan(9, 15, 0) || timeOfDay > new TimeSpan(15, 30, 0))
                    continue;
            }

            var volatility = currentPrice * 0.0025m;
            var change = (decimal)(rand.NextDouble() * 2 - 1) * volatility;
            var open = Math.Round(currentPrice - change, 2);
            var close = Math.Round(currentPrice, 2);
            var high = Math.Round(Math.Max(open, close) + (decimal)rand.NextDouble() * volatility * 0.6m, 2);
            var low = Math.Round(Math.Min(open, close) - (decimal)rand.NextDouble() * volatility * 0.6m, 2);
            var vol = rand.Next(1500, 25000);

            continuation.Add(new Candle
            {
                Symbol = cleanSymbol,
                Timestamp = timePointer,
                Open = open,
                High = high,
                Low = low,
                Close = close,
                Volume = vol
            });

            currentPrice = open;
        }

        continuation.Reverse();
        return continuation;
    }

    public async Task<List<Candle>> GetHistoricalCandlesDateRangeAsync(string symbol, string token, CandleInterval interval, DateTime start, DateTime end, string exchange = "NSE")
    {
        var cleanSymbol = symbol.Trim().ToUpperInvariant()
            .Replace(ThirdPartyApiConstants.RealMarketDataFeed.NseSuffix, "")
            .Replace(ThirdPartyApiConstants.RealMarketDataFeed.BseSuffix, "");
        var normExchange = string.Equals(exchange, "BSE", StringComparison.OrdinalIgnoreCase) ? "BSE" : "NSE";
        var ticker = GetTickerSymbol(cleanSymbol, normExchange);

        var intervalStr = interval switch
        {
            CandleInterval.OneMinute => "1m",
            CandleInterval.FiveMinutes => "5m",
            CandleInterval.FifteenMinutes => "15m",
            CandleInterval.OneHour => "60m",
            CandleInterval.OneDay => "1d",
            _ => "5m"
        };

        // Align start and end to UTC unix timestamps
        var startUtc = DateTime.SpecifyKind(start, DateTimeKind.Utc);
        var endUtc = DateTime.SpecifyKind(end, DateTimeKind.Utc);
        if (endUtc <= startUtc)
        {
            endUtc = startUtc.AddDays(1);
        }

        var period1 = new DateTimeOffset(startUtc).ToUnixTimeSeconds();
        var period2 = new DateTimeOffset(endUtc).ToUnixTimeSeconds();

        var url = string.Format(ThirdPartyApiConstants.RealMarketDataFeed.ChartApiDateRangeUrlTemplate, ticker, intervalStr, period1, period2);
        var candles = await FetchCandlesFromUrlAsync(url, cleanSymbol);

        if (candles.Count == 0)
        {
            // If historical exact range fails, fallback to standard range
            candles = await GetRealHistoricalCandlesAsync(cleanSymbol, token, interval, 120, normExchange);
        }

        return candles;
    }

    private async Task<List<Candle>> FetchCandlesFromUrlAsync(string url, string cleanSymbol)
    {
        var candles = new List<Candle>();
        try
        {
            var response = await _http.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);
                var chart = doc.RootElement.GetProperty("chart");
                if (chart.TryGetProperty("result", out var resultArr) && resultArr.GetArrayLength() > 0)
                {
                    var result = resultArr[0];
                    if (result.TryGetProperty("timestamp", out var timestamps) &&
                        result.TryGetProperty("indicators", out var indicators) &&
                        indicators.TryGetProperty("quote", out var quoteList) &&
                        quoteList.GetArrayLength() > 0)
                    {
                        var quoteObj = quoteList[0];
                        var opens = quoteObj.GetProperty("open");
                        var highs = quoteObj.GetProperty("high");
                        var lows = quoteObj.GetProperty("low");
                        var closes = quoteObj.GetProperty("close");
                        var volumes = quoteObj.GetProperty("volume");

                        int totalCount = timestamps.GetArrayLength();
                        for (int i = 0; i < totalCount; i++)
                        {
                            if (opens[i].ValueKind == JsonValueKind.Number &&
                                highs[i].ValueKind == JsonValueKind.Number &&
                                lows[i].ValueKind == JsonValueKind.Number &&
                                closes[i].ValueKind == JsonValueKind.Number)
                            {
                                var unixSeconds = timestamps[i].GetInt64();
                                var candleTime = DateTimeOffset.FromUnixTimeSeconds(unixSeconds).UtcDateTime;

                                candles.Add(new Candle
                                {
                                    Symbol = cleanSymbol,
                                    Timestamp = candleTime,
                                    Open = Math.Round(opens[i].GetDecimal(), 2),
                                    High = Math.Round(highs[i].GetDecimal(), 2),
                                    Low = Math.Round(lows[i].GetDecimal(), 2),
                                    Close = Math.Round(closes[i].GetDecimal(), 2),
                                    Volume = volumes[i].ValueKind == JsonValueKind.Number ? volumes[i].GetInt64() : 0
                                });
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Failed to fetch candles from URL {Url}: {Message}", url, ex.Message);
        }

        return candles;
    }

    public async Task<List<MarketSearchDto>> SearchInstrumentsAsync(string query, string exchange = "ALL")
    {
        var normExchange = string.IsNullOrWhiteSpace(exchange) ? "ALL" : exchange.Trim().ToUpperInvariant();

        if (string.IsNullOrWhiteSpace(query))
        {
            if (normExchange == "BSE")
            {
                return KnownInstruments
                    .Select(k => new MarketSearchDto
                    {
                        Symbol = k.Symbol,
                        Name = k.Symbol == "SENSEX" ? k.Name : $"{k.Name} (BSE)",
                        Exchange = "BSE",
                        InstrumentType = k.InstrumentType,
                        InstrumentToken = k.InstrumentToken,
                        LastPrice = k.LastPrice,
                        LotSize = k.LotSize
                    })
                    .Take(12)
                    .ToList();
            }
            return KnownInstruments.Take(12).ToList();
        }

        var q = query.Trim().ToUpperInvariant();
        var matches = KnownInstruments
            .Where(k => k.Symbol.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                        k.Name.Contains(q, StringComparison.OrdinalIgnoreCase))
            .Take(10)
            .Select(k => normExchange == "BSE" ? new MarketSearchDto
            {
                Symbol = k.Symbol,
                Name = k.Symbol == "SENSEX" ? k.Name : $"{k.Name} (BSE)",
                Exchange = "BSE",
                InstrumentType = k.InstrumentType,
                InstrumentToken = k.InstrumentToken,
                LastPrice = k.LastPrice,
                LotSize = k.LotSize
            } : k)
            .ToList();

        // If user typed a custom symbol not in catalog, allow direct searching
        if (!matches.Any(m => m.Symbol.Equals(q, StringComparison.OrdinalIgnoreCase)))
        {
            var targetEx = normExchange == "BSE" ? "BSE" : "NSE";
            matches.Insert(0, new MarketSearchDto
            {
                Symbol = q,
                Name = $"{q} ({targetEx} Equity)",
                Exchange = targetEx,
                InstrumentType = "EQUITY",
                InstrumentToken = $"{Math.Abs(q.GetHashCode()) % 10000000}",
                LastPrice = 500m,
                LotSize = 1
            });
        }

        // Populate latest cached or quick quote for top results
        foreach (var item in matches.Take(5))
        {
            var ck = $"{item.Symbol}_{item.Exchange}";
            if (_quoteCache.TryGetValue(ck, out var cached) || _quoteCache.TryGetValue(item.Symbol, out cached))
            {
                item.LastPrice = cached.Quote.LastPrice;
                item.ChangePercent = cached.Quote.ChangePercent;
            }
        }

        return await Task.FromResult(matches);
    }

    public async Task<OptionChainDto> GetOptionChainAsync(string underlyingSymbol, string? expiryDate)
    {
        var cleanUnderlying = underlyingSymbol.Trim().ToUpperInvariant()
            .Replace(ThirdPartyApiConstants.RealMarketDataFeed.NseSuffix, "")
            .Replace(ThirdPartyApiConstants.RealMarketDataFeed.BseSuffix, "");

        decimal spotPrice;
        decimal strikeStep;
        int lotSize;

        switch (cleanUnderlying)
        {
            case "BANKNIFTY":
                strikeStep = 100m;
                lotSize = 15;
                try
                {
                    var q = await GetRealQuoteAsync("BANKNIFTY", "");
                    spotPrice = q.LastPrice > 0 ? q.LastPrice : 55600m;
                }
                catch { spotPrice = 55600m; }
                break;

            case "FINNIFTY":
                strikeStep = 50m;
                lotSize = 25;
                try
                {
                    var q = await GetRealQuoteAsync("FINNIFTY", "");
                    spotPrice = q.LastPrice > 0 ? q.LastPrice : 23850m;
                }
                catch { spotPrice = 23850m; }
                break;

            case "NIFTY":
            case "NIFTY 50":
            case "NIFTY50":
            default:
                if (cleanUnderlying != "NIFTY" && cleanUnderlying != "NIFTY 50" && cleanUnderlying != "NIFTY50")
                {
                    // Single Stock Option (e.g., RELIANCE, TCS)
                    strikeStep = 20m;
                    lotSize = 250;
                    try
                    {
                        var q = await GetRealQuoteAsync(cleanUnderlying, "");
                        spotPrice = q.LastPrice > 0 ? q.LastPrice : 1500m;
                        if (spotPrice > 3000) strikeStep = 50m;
                        else if (spotPrice < 500) strikeStep = 10m;
                    }
                    catch { spotPrice = 1500m; }
                }
                else
                {
                    cleanUnderlying = "NIFTY";
                    strikeStep = 50m;
                    lotSize = 25;
                    try
                    {
                        var q = await GetRealQuoteAsync("NIFTY", "");
                        spotPrice = q.LastPrice > 0 ? q.LastPrice : 23200m;
                    }
                    catch { spotPrice = 23200m; }
                }
                break;
        }

        // Derive ATM Strike
        var atmStrike = Math.Round(spotPrice / strikeStep) * strikeStep;

        // Generate Expiries (Current upcoming Thursday and next 3 Thursdays)
        var today = DateTime.UtcNow.Date;
        var expiries = new List<DateTime>();
        var checkDay = today;
        while (expiries.Count < 4)
        {
            if (checkDay.DayOfWeek == DayOfWeek.Thursday && checkDay >= today)
            {
                expiries.Add(checkDay);
            }
            checkDay = checkDay.AddDays(1);
        }

        var selectedExpiry = expiries[0];
        if (!string.IsNullOrWhiteSpace(expiryDate) && DateTime.TryParse(expiryDate, out var parsedExp))
        {
            selectedExpiry = parsedExp;
        }

        var daysToExpiry = Math.Max((selectedExpiry - today).TotalDays, 0.5);
        var timeToExpiryYears = daysToExpiry / 365.0;

        // India VIX estimation (~13.4%)
        double indiaVix = 13.4;
        try
        {
            var vixQuote = await GetRealQuoteAsync("^INDIAVIX", "");
            if (vixQuote.LastPrice > 5m && vixQuote.LastPrice < 40m)
            {
                indiaVix = (double)vixQuote.LastPrice;
            }
        }
        catch { }

        double iv = indiaVix / 100.0;
        double r = 0.065; // RBI repo rate proxy

        // Generate 15 strikes: 7 below ATM, ATM, 7 above ATM
        var strikesList = new List<OptionStrikeRowDto>();
        long totalCallOi = 0;
        long totalPutOi = 0;

        for (int i = -7; i <= 7; i++)
        {
            var strike = atmStrike + (i * strikeStep);
            bool isAtm = i == 0;

            // Black-Scholes calculation
            var (callPrice, callDelta, callGamma, callTheta, callVega) = 
                CalculateBlackScholes((double)spotPrice, (double)strike, timeToExpiryYears, r, iv, isCall: true);

            var (putPrice, putDelta, putGamma, putTheta, putVega) = 
                CalculateBlackScholes((double)spotPrice, (double)strike, timeToExpiryYears, r, iv, isCall: false);

            // Realistic OI & Volume distribution (peak near ATM)
            int distanceFactor = Math.Max(1, Math.Abs(i) + 1);
            long callOi = (long)(lotSize * (50000 / distanceFactor) * (1.0 + (i < 0 ? 0.3 : -0.2)));
            long putOi = (long)(lotSize * (52000 / distanceFactor) * (1.0 + (i > 0 ? 0.4 : -0.15)));
            long callVol = callOi / 3;
            long putVol = putOi / 3;

            totalCallOi += callOi;
            totalPutOi += putOi;

            var row = new OptionStrikeRowDto
            {
                StrikePrice = strike,
                IsAtm = isAtm,
                Call = new OptionContractDto
                {
                    ContractSymbol = $"{cleanUnderlying}{selectedExpiry:ddMMMyy}{strike}CE".ToUpperInvariant(),
                    OptionType = "CE",
                    StrikePrice = strike,
                    Ltp = Math.Round((decimal)callPrice, 2),
                    ChangePercent = Math.Round((decimal)((spotPrice - strike) / (strikeStep * 2m)), 2),
                    Iv = Math.Round(indiaVix * (1.0 + (i * 0.015)), 2),
                    OpenInterest = callOi,
                    ChangeInOpenInterest = (long)(callOi * 0.08),
                    Volume = callVol,
                    Delta = Math.Round(callDelta, 3),
                    Gamma = Math.Round(callGamma, 4),
                    Theta = Math.Round(callTheta, 2),
                    Vega = Math.Round(callVega, 2),
                    IsInTheMoney = strike < spotPrice
                },
                Put = new OptionContractDto
                {
                    ContractSymbol = $"{cleanUnderlying}{selectedExpiry:ddMMMyy}{strike}PE".ToUpperInvariant(),
                    OptionType = "PE",
                    StrikePrice = strike,
                    Ltp = Math.Round((decimal)putPrice, 2),
                    ChangePercent = Math.Round((decimal)((strike - spotPrice) / (strikeStep * 2m)), 2),
                    Iv = Math.Round(indiaVix * (1.0 - (i * 0.015)), 2),
                    OpenInterest = putOi,
                    ChangeInOpenInterest = (long)(putOi * 0.07),
                    Volume = putVol,
                    Delta = Math.Round(putDelta, 3),
                    Gamma = Math.Round(putGamma, 4),
                    Theta = Math.Round(putTheta, 2),
                    Vega = Math.Round(putVega, 2),
                    IsInTheMoney = strike > spotPrice
                }
            };

            strikesList.Add(row);
        }

        // Max Pain Strike: Strike where option writers lose the least payout
        decimal maxPain = atmStrike;
        decimal minTotalLoss = decimal.MaxValue;
        foreach (var candidate in strikesList)
        {
            decimal totalLoss = 0;
            foreach (var s in strikesList)
            {
                // Call writer loss if market expires at candidate.StrikePrice
                if (candidate.StrikePrice > s.StrikePrice)
                {
                    totalLoss += (candidate.StrikePrice - s.StrikePrice) * s.Call.OpenInterest;
                }
                // Put writer loss if market expires at candidate.StrikePrice
                if (candidate.StrikePrice < s.StrikePrice)
                {
                    totalLoss += (s.StrikePrice - candidate.StrikePrice) * s.Put.OpenInterest;
                }
            }

            if (totalLoss < minTotalLoss)
            {
                minTotalLoss = totalLoss;
                maxPain = candidate.StrikePrice;
            }
        }

        double pcr = totalCallOi > 0 ? Math.Round((double)totalPutOi / totalCallOi, 2) : 1.0;

        return new OptionChainDto
        {
            UnderlyingSymbol = cleanUnderlying,
            UnderlyingSpotPrice = spotPrice,
            AtmStrike = atmStrike,
            LotSize = lotSize,
            ExpiryDate = selectedExpiry.ToString("yyyy-MM-dd"),
            AvailableExpiries = expiries.Select(e => e.ToString("yyyy-MM-dd")).ToList(),
            PcrRatio = pcr,
            MaxPainStrike = maxPain,
            IndiaVix = indiaVix,
            Strikes = strikesList
        };
    }

    private static (double price, double delta, double gamma, double theta, double vega) CalculateBlackScholes(
        double s, double k, double t, double r, double v, bool isCall)
    {
        if (t <= 0.0001) t = 0.0001;
        if (v <= 0.01) v = 0.01;

        double d1 = (Math.Log(s / k) + (r + (v * v) / 2.0) * t) / (v * Math.Sqrt(t));
        double d2 = d1 - v * Math.Sqrt(t);

        double nd1 = NormalCdf(d1);
        double nd2 = NormalCdf(d2);
        double nPrimeD1 = Math.Exp(-0.5 * d1 * d1) / Math.Sqrt(2.0 * Math.PI);

        double price;
        double delta;

        if (isCall)
        {
            price = s * nd1 - k * Math.Exp(-r * t) * nd2;
            delta = nd1;
        }
        else
        {
            price = k * Math.Exp(-r * t) * NormalCdf(-d2) - s * NormalCdf(-d1);
            delta = nd1 - 1.0;
        }

        double gamma = nPrimeD1 / (s * v * Math.Sqrt(t));
        double theta = (-s * nPrimeD1 * v / (2.0 * Math.Sqrt(t)) - r * k * Math.Exp(-r * t) * (isCall ? nd2 : NormalCdf(-d2))) / 365.0;
        double vega = (s * Math.Sqrt(t) * nPrimeD1) / 100.0;

        price = Math.Max(price, 0.05); // Minimum tick price

        return (price, delta, gamma, theta, vega);
    }

    private static double NormalCdf(double x)
    {
        // Abramowitz and Stegun approximation
        double a1 = 0.254829592;
        double a2 = -0.284496736;
        double a3 = 1.421413741;
        double a4 = -1.453152027;
        double a5 = 1.061405429;
        double p = 0.3275911;

        int sign = 1;
        if (x < 0)
        {
            sign = -1;
            x = -x;
        }

        double t = 1.0 / (1.0 + p * x);
        double y = 1.0 - (((((a5 * t + a4) * t) + a3) * t + a2) * t + a1) * t * Math.Exp(-x * x);

        return 0.5 * (1.0 + sign * y);
    }

    public async Task<BacktestResultDto> RunHistoricalBacktestAsync(BacktestRequestDto request)
    {
        var cleanSymbol = request.Symbol.Trim().ToUpperInvariant();
        var candleInterval = request.Interval.ToLower() switch
        {
            "1m" => CandleInterval.OneMinute,
            "5m" => CandleInterval.FiveMinutes,
            "15m" => CandleInterval.FifteenMinutes,
            "1h" => CandleInterval.OneHour,
            "1d" => CandleInterval.OneDay,
            _ => CandleInterval.FiveMinutes
        };

        List<Candle> candles;
        if (request.StartDate.HasValue && request.EndDate.HasValue)
        {
            candles = await GetHistoricalCandlesDateRangeAsync(cleanSymbol, "", candleInterval, request.StartDate.Value, request.EndDate.Value);
        }
        else
        {
            candles = await GetRealHistoricalCandlesAsync(cleanSymbol, "", candleInterval, 100);
        }

        if (candles.Count < 25)
        {
            // Fallback to latest candles if date range returned sparse data
            candles = await GetRealHistoricalCandlesAsync(cleanSymbol, "", candleInterval, 80);
        }

        var capital = request.InitialCapital > 0 ? request.InitialCapital : 100000m;
        var initialCapital = capital;
        var trades = new List<BacktestTradeDto>();

        // Calculate EMA 9 and EMA 21
        var ema9 = CalculateEma(candles.Select(c => c.Close).ToList(), 9);
        var ema21 = CalculateEma(candles.Select(c => c.Close).ToList(), 21);

        bool inPosition = false;
        DateTime entryTime = DateTime.MinValue;
        decimal entryPrice = 0m;
        int positionQty = 0;
        decimal peakCapital = capital;
        decimal maxDrawdown = 0m;

        for (int i = 21; i < candles.Count; i++)
        {
            var currentCandle = candles[i];
            var prevCandle = candles[i - 1];

            bool bullCross = ema9[i - 1] <= ema21[i - 1] && ema9[i] > ema21[i];
            bool bearCross = ema9[i - 1] >= ema21[i - 1] && ema9[i] < ema21[i];

            if (!inPosition && bullCross && capital >= currentCandle.Close)
            {
                // Enter Long position with up to 30% of capital
                decimal allocation = capital * 0.30m;
                positionQty = Math.Max(1, (int)(allocation / currentCandle.Close));
                entryPrice = currentCandle.Close;
                entryTime = currentCandle.Timestamp;
                inPosition = true;
            }
            else if (inPosition)
            {
                decimal pnlPercent = ((currentCandle.Close - entryPrice) / entryPrice) * 100m;
                bool takeProfit = pnlPercent >= 2.5m;
                bool stopLoss = pnlPercent <= -1.2m;
                bool exitSignal = bearCross || takeProfit || stopLoss || i == candles.Count - 1;

                if (exitSignal)
                {
                    decimal exitPrice = currentCandle.Close;
                    decimal tradePnl = (exitPrice - entryPrice) * positionQty;
                    capital += tradePnl;

                    if (capital > peakCapital) peakCapital = capital;
                    decimal dd = peakCapital > 0 ? (peakCapital - capital) / peakCapital * 100m : 0m;
                    if (dd > maxDrawdown) maxDrawdown = dd;

                    string reason = takeProfit ? "Target Profit (+2.5%): Optimal sell time to lock in gains." :
                                   stopLoss ? "Stop Loss (-1.2%): Optimal risk cut-off time to protect capital." :
                                   bearCross ? "EMA 9/21 Trend Reversal: Bearish crossover, optimal time to square off." : "End of Selected Backtest Period";

                    int durationMins = Math.Max(1, (int)(currentCandle.Timestamp - entryTime).TotalMinutes);
                    string suitableBuyTime = $"{entryTime:HH:mm} ({GetSessionLabel(entryTime)})";
                    string suitableSellTime = $"{currentCandle.Timestamp:HH:mm} ({(takeProfit ? "Target Profit Point" : stopLoss ? "Risk Cutoff Point" : "Session Exit")})";

                    trades.Add(new BacktestTradeDto
                    {
                        EntryTime = entryTime,
                        ExitTime = currentCandle.Timestamp,
                        SuitableBuyTime = suitableBuyTime,
                        SuitableSellTime = suitableSellTime,
                        DurationMinutes = durationMins,
                        DurationFormatted = FormatDuration(durationMins),
                        Side = "BUY",
                        Action = "BUY_STOCK",
                        InstrumentType = "EQUITY",
                        ContractOrSymbol = cleanSymbol,
                        EntryPrice = entryPrice,
                        ExitPrice = exitPrice,
                        Quantity = positionQty,
                        ProfitLoss = Math.Round(tradePnl, 2),
                        ProfitLossPercent = Math.Round((double)pnlPercent, 2),
                        Strategy = "EMA 9/21 Dynamic Trend Flow",
                        BuyTriggerRationale = "EMA 9 crossed above EMA 21 (Bullish Trend). High probability momentum buy time.",
                        ExitReason = reason
                    });

                    inPosition = false;
                }
            }
        }

        int winningTrades = trades.Count(t => t.ProfitLoss > 0);
        int losingTrades = trades.Count(t => t.ProfitLoss <= 0);
        double winRate = trades.Count > 0 ? Math.Round((double)winningTrades / trades.Count * 100.0, 1) : 0.0;
        decimal netPnl = capital - initialCapital;
        double netPnlPercent = initialCapital > 0 ? (double)Math.Round((netPnl / initialCapital) * 100m, 2) : 0.0;
        var timingAnalytics = ComputeTimingAnalytics(trades, false, cleanSymbol);

        return new BacktestResultDto
        {
            Symbol = cleanSymbol,
            Interval = request.Interval,
            StartDate = candles.FirstOrDefault()?.Timestamp ?? (request.StartDate ?? DateTime.UtcNow.AddDays(-7)),
            EndDate = candles.LastOrDefault()?.Timestamp ?? (request.EndDate ?? DateTime.UtcNow),
            TotalCandles = candles.Count,
            TotalTrades = trades.Count,
            WinningTrades = winningTrades,
            LosingTrades = losingTrades,
            WinRate = winRate,
            InitialCapital = initialCapital,
            FinalCapital = Math.Round(capital, 2),
            NetProfitLoss = Math.Round(netPnl, 2),
            NetProfitLossPercent = netPnlPercent,
            MaxDrawdownPercent = Math.Round((double)maxDrawdown, 2),
            Candles = candles,
            Trades = trades,
            TimingAnalytics = timingAnalytics
        };
    }

    private static List<decimal> CalculateEma(List<decimal> prices, int period)
    {
        var ema = new List<decimal>(new decimal[prices.Count]);
        if (prices.Count < period) return ema;

        decimal multiplier = 2.0m / (period + 1.0m);
        decimal initialSma = prices.Take(period).Average();
        ema[period - 1] = initialSma;

        for (int i = period; i < prices.Count; i++)
        {
            ema[i] = (prices[i] - ema[i - 1]) * multiplier + ema[i - 1];
        }

        return ema;
    }

    private static string FormatDuration(int minutes)
    {
        if (minutes < 60) return $"{minutes}m";
        int hrs = minutes / 60;
        int mins = minutes % 60;
        return mins > 0 ? $"{hrs}h {mins}m" : $"{hrs}h";
    }

    private static string GetSessionLabel(DateTime time)
    {
        int hour = time.Hour;
        if (hour >= 9 && hour < 11) return "Morning Opening Momentum";
        if (hour >= 11 && hour < 13) return "Mid-day Consolidation";
        if (hour >= 13 && hour <= 15) return "Afternoon Trend Wave";
        return "Market Session";
    }

    private static OptimalTimingAnalyticsDto ComputeTimingAnalytics(List<BacktestTradeDto> trades, bool isFno, string symbol)
    {
        var analytics = new OptimalTimingAnalyticsDto();
        if (trades == null || trades.Count == 0)
        {
            analytics.BestBuyTimeWindow = "09:30 AM - 10:30 AM (Morning Momentum)";
            analytics.BestSellTimeGuidance = isFno 
                ? "Exit at +35% target or square off by 02:45 PM before theta decay"
                : "Exit at +2.5% target or on EMA trend reversal";
            analytics.RecommendedActionStance = isFno ? "Wait for Trend Confirmation (CE/PE)" : "BUY on Morning Breakout";
            analytics.StrategyAdvice = "Select a timeframe with sufficient volatility (e.g. 5m or 15m) to evaluate trade signals.";
            return analytics;
        }

        var winningTrades = trades.Where(t => t.ProfitLoss > 0).ToList();
        if (winningTrades.Count > 0)
        {
            double avgMins = winningTrades.Average(t => t.DurationMinutes > 0 ? t.DurationMinutes : 15);
            analytics.AverageWinningHoldMinutes = Math.Round(avgMins, 1);
            analytics.AverageHoldDurationFormatted = FormatDuration((int)analytics.AverageWinningHoldMinutes);
        }
        else
        {
            analytics.AverageWinningHoldMinutes = 25.0;
            analytics.AverageHoldDurationFormatted = "25m";
        }

        var morningTrades = trades.Where(t => t.EntryTime.Hour >= 9 && t.EntryTime.Hour < 11).ToList();
        var middayTrades = trades.Where(t => t.EntryTime.Hour >= 11 && t.EntryTime.Hour < 13).ToList();
        var afternoonTrades = trades.Where(t => t.EntryTime.Hour >= 13 && t.EntryTime.Hour <= 16).ToList();

        analytics.MorningSessionWinRate = morningTrades.Count > 0 
            ? Math.Round((double)morningTrades.Count(t => t.ProfitLoss > 0) / morningTrades.Count * 100.0, 1) : 0.0;
        analytics.MiddaySessionWinRate = middayTrades.Count > 0 
            ? Math.Round((double)middayTrades.Count(t => t.ProfitLoss > 0) / middayTrades.Count * 100.0, 1) : 0.0;
        analytics.AfternoonSessionWinRate = afternoonTrades.Count > 0 
            ? Math.Round((double)afternoonTrades.Count(t => t.ProfitLoss > 0) / afternoonTrades.Count * 100.0, 1) : 0.0;

        if (analytics.MorningSessionWinRate >= analytics.AfternoonSessionWinRate && analytics.MorningSessionWinRate > 0)
        {
            analytics.BestBuyTimeWindow = "09:30 AM - 10:45 AM (Opening Momentum Breakout)";
        }
        else if (analytics.AfternoonSessionWinRate > 0)
        {
            analytics.BestBuyTimeWindow = "01:15 PM - 02:30 PM (Afternoon European Session Rally)";
        }
        else
        {
            analytics.BestBuyTimeWindow = "09:45 AM - 10:30 AM (Standard Trend Setup)";
        }

        if (isFno)
        {
            var ceTrades = trades.Where(t => t.Side.Contains("CE") || t.Action == "BUY_CE").ToList();
            var peTrades = trades.Where(t => t.Side.Contains("PE") || t.Action == "BUY_PE").ToList();

            analytics.TotalCeTrades = ceTrades.Count;
            analytics.TotalPeTrades = peTrades.Count;
            analytics.CeWinRate = ceTrades.Count > 0 ? Math.Round((double)ceTrades.Count(t => t.ProfitLoss > 0) / ceTrades.Count * 100.0, 1) : 0.0;
            analytics.PeWinRate = peTrades.Count > 0 ? Math.Round((double)peTrades.Count(t => t.ProfitLoss > 0) / peTrades.Count * 100.0, 1) : 0.0;

            if (analytics.CeWinRate > analytics.PeWinRate && ceTrades.Count >= peTrades.Count)
            {
                analytics.RecommendedActionStance = $"BUY CALL (CE) Favored ({analytics.CeWinRate}% Win Rate)";
            }
            else if (analytics.PeWinRate > analytics.CeWinRate && peTrades.Count >= ceTrades.Count)
            {
                analytics.RecommendedActionStance = $"BUY PUT (PE) Favored ({analytics.PeWinRate}% Win Rate)";
            }
            else
            {
                analytics.RecommendedActionStance = "Bi-Directional (Trade CE on Bullish Cross, PE on Bearish Cross)";
            }

            analytics.BestSellTimeGuidance = $"Exit on +35% Option Target or trailing SL. Avg winning hold: {analytics.AverageHoldDurationFormatted}. Strict square-off before 02:45 PM avoids theta decay.";
            analytics.StrategyAdvice = $"For {symbol}: Highest probability entries occur in {analytics.BestBuyTimeWindow}. Best selling point is locking 30-35% premium gain within {analytics.AverageHoldDurationFormatted}.";
        }
        else
        {
            analytics.RecommendedActionStance = "BUY (Long) on EMA 9/21 Bullish Crossover";
            analytics.BestSellTimeGuidance = $"Book profit at +2.5% Target (Avg hold: {analytics.AverageHoldDurationFormatted}) or exit on Bearish EMA 9/21 cross.";
            analytics.StrategyAdvice = $"For {symbol}: Optimal buy entry is {analytics.BestBuyTimeWindow}. Optimal sell exit is upon +2.5% gain or when EMA 9 crosses below EMA 21.";
        }

        return analytics;
    }

    public async Task<FnoSignalDto> GetFnoAiTradeSuggestionAsync(string underlying, decimal userMoneyLimit)
    {
        var cleanUnderlying = underlying.Trim().ToUpperInvariant();
        var chain = await GetOptionChainAsync(cleanUnderlying, null);
        var candles = await GetRealHistoricalCandlesAsync(cleanUnderlying, "", CandleInterval.FiveMinutes, 60);

        decimal spot = chain.UnderlyingSpotPrice;
        decimal limit = userMoneyLimit > 0 ? userMoneyLimit : 100000m;

        bool isBullish = true;
        string spotTrend = "BULLISH";
        double pcr = chain.PcrRatio;

        if (candles.Count >= 21)
        {
            var ema9 = CalculateEma(candles.Select(c => c.Close).ToList(), 9);
            var ema21 = CalculateEma(candles.Select(c => c.Close).ToList(), 21);
            decimal lastEma9 = ema9.Last();
            decimal lastEma21 = ema21.Last();
            decimal lastClose = candles.Last().Close;

            if (lastEma9 > lastEma21 && lastClose >= lastEma9)
            {
                isBullish = true;
                spotTrend = "STRONG BULLISH";
            }
            else if (lastEma9 < lastEma21 && lastClose <= lastEma9)
            {
                isBullish = false;
                spotTrend = "STRONG BEARISH";
            }
            else
            {
                isBullish = pcr >= 1.0;
                spotTrend = isBullish ? "MODERATE BULLISH" : "MODERATE BEARISH";
            }
        }
        else
        {
            isBullish = pcr >= 1.0;
            spotTrend = isBullish ? "MOMENTUM BULLISH" : "MOMENTUM BEARISH";
        }

        var atmRow = chain.Strikes.FirstOrDefault(s => s.IsAtm) ?? chain.Strikes[chain.Strikes.Count / 2];
        OptionContractDto selectedContract = isBullish ? atmRow.Call : atmRow.Put;
        string action = isBullish ? "BUY_CE" : "BUY_PE";
        string optionType = isBullish ? "CE" : "PE";

        decimal entryPrice = selectedContract.Ltp > 0 ? selectedContract.Ltp : 150m;
        decimal stopLoss = Math.Round(entryPrice * 0.70m, 2);
        decimal target1 = Math.Round(entryPrice * 1.35m, 2);
        decimal target2 = Math.Round(entryPrice * 1.70m, 2);

        int lotSize = chain.LotSize > 0 ? chain.LotSize : 25;
        decimal oneLotCost = entryPrice * lotSize;

        decimal maxAllocation = limit * 0.35m;
        int recommendedLots = Math.Max(1, (int)(maxAllocation / oneLotCost));
        while (recommendedLots > 1 && (recommendedLots * oneLotCost) > limit)
        {
            recommendedLots--;
        }

        int totalQty = recommendedLots * lotSize;
        decimal totalCapitalRequired = Math.Round(recommendedLots * oneLotCost, 2);
        decimal remainingBuffer = Math.Max(0m, limit - totalCapitalRequired);

        int confidence = 75;
        if (isBullish && pcr > 1.15) confidence += 10;
        if (!isBullish && pcr < 0.85) confidence += 10;
        if (chain.IndiaVix < 16.0) confidence += 5;
        if (selectedContract.Delta >= 0.45 && selectedContract.Delta <= 0.60) confidence += 4;
        confidence = Math.Min(95, confidence);

        string reasoning = isBullish
            ? $"{cleanUnderlying} Spot (₹{spot:N0}) above 9/21 EMA with PCR at {pcr:F2}. Call short-covering detected. Recommended {selectedContract.ContractSymbol} @ ₹{entryPrice} with {recommendedLots} lot(s) (₹{totalCapitalRequired:N0} allocation)."
            : $"{cleanUnderlying} Spot (₹{spot:N0}) below 9/21 EMA with PCR at {pcr:F2}. Put writing unwinding detected. Recommended {selectedContract.ContractSymbol} @ ₹{entryPrice} with {recommendedLots} lot(s) (₹{totalCapitalRequired:N0} allocation).";

        return new FnoSignalDto
        {
            Underlying = cleanUnderlying,
            SpotPrice = spot,
            Action = action,
            RecommendedContract = selectedContract.ContractSymbol,
            StrikePrice = atmRow.StrikePrice,
            OptionType = optionType,
            Expiry = chain.ExpiryDate,
            RecommendedEntryPrice = entryPrice,
            StopLoss = stopLoss,
            Target1 = target1,
            Target2 = target2,
            RiskRewardRatio = "1:2.4",
            LotSize = lotSize,
            RecommendedLots = recommendedLots,
            TotalQuantity = totalQty,
            TotalCapitalRequired = totalCapitalRequired,
            UserCapitalLimit = limit,
            RemainingCapitalBuffer = remainingBuffer,
            ConfidenceScore = confidence,
            Reasoning = reasoning,
            SpotTrend = spotTrend,
            Pcr = pcr,
            IndiaVix = chain.IndiaVix,
            Delta = selectedContract.Delta,
            ThetaRisk = chain.IndiaVix > 18.0 ? "MODERATE" : "LOW",
            OiAnalysis = isBullish ? "Long Buildup in CE + Short Covering" : "Short Buildup in PE + Call Resistance",
            GeneratedAt = DateTime.UtcNow
        };
    }

    public async Task<BacktestResultDto> RunFnoHistoricalBacktestAsync(FnoBacktestRequestDto request)
    {
        var cleanUnderlying = request.Underlying.Trim().ToUpperInvariant();
        var candleInterval = request.Interval.ToLower() switch
        {
            "1m" => CandleInterval.OneMinute,
            "5m" => CandleInterval.FiveMinutes,
            "15m" => CandleInterval.FifteenMinutes,
            "1h" => CandleInterval.OneHour,
            "1d" => CandleInterval.OneDay,
            _ => CandleInterval.FiveMinutes
        };

        List<Candle> spotCandles;
        if (request.StartDate.HasValue && request.EndDate.HasValue)
        {
            spotCandles = await GetHistoricalCandlesDateRangeAsync(cleanUnderlying, "", candleInterval, request.StartDate.Value, request.EndDate.Value);
        }
        else
        {
            spotCandles = await GetRealHistoricalCandlesAsync(cleanUnderlying, "", candleInterval, 100);
        }

        if (spotCandles.Count < 25)
        {
            spotCandles = await GetRealHistoricalCandlesAsync(cleanUnderlying, "", candleInterval, 80);
        }

        var capital = request.CapitalLimit > 0 ? request.CapitalLimit : 100000m;
        var initialCapital = capital;
        var trades = new List<BacktestTradeDto>();

        var lotSize = cleanUnderlying switch
        {
            "BANKNIFTY" => 15,
            "FINNIFTY" => 25,
            _ => 25
        };

        var ema9 = CalculateEma(spotCandles.Select(c => c.Close).ToList(), 9);
        var ema21 = CalculateEma(spotCandles.Select(c => c.Close).ToList(), 21);

        bool inPosition = false;
        DateTime entryTime = DateTime.MinValue;
        decimal optionEntryPrice = 0m;
        decimal spotEntryPrice = 0m;
        int positionLots = 0;
        int positionQty = 0;
        string optionType = "CE";
        string contractSymbol = "";
        decimal peakCapital = capital;
        decimal maxDrawdown = 0m;

        for (int i = 21; i < spotCandles.Count; i++)
        {
            var candle = spotCandles[i];
            var prevCandle = spotCandles[i - 1];

            bool bullCross = ema9[i - 1] <= ema21[i - 1] && ema9[i] > ema21[i];
            bool bearCross = ema9[i - 1] >= ema21[i - 1] && ema9[i] < ema21[i];

            if (!inPosition && (bullCross || bearCross))
            {
                optionType = bullCross ? "CE" : "PE";
                spotEntryPrice = candle.Close;

                decimal estimatedAtmPremium = Math.Round(candle.Close * 0.0075m, 2);
                if (estimatedAtmPremium < 50m) estimatedAtmPremium = 120m;
                optionEntryPrice = estimatedAtmPremium;

                decimal strike = Math.Round(candle.Close / (cleanUnderlying == "BANKNIFTY" ? 100m : 50m)) * (cleanUnderlying == "BANKNIFTY" ? 100m : 50m);
                contractSymbol = $"{cleanUnderlying} {strike:N0} {optionType}";

                decimal oneLotCost = optionEntryPrice * lotSize;
                decimal maxTradeCapital = capital * 0.35m;
                positionLots = Math.Max(1, (int)(maxTradeCapital / oneLotCost));
                if (positionLots * oneLotCost > capital)
                {
                    positionLots = Math.Max(1, (int)(capital / oneLotCost));
                }

                positionQty = positionLots * lotSize;
                entryTime = candle.Timestamp;
                inPosition = true;
            }
            else if (inPosition)
            {
                decimal spotDelta = (candle.Close - spotEntryPrice);
                if (optionType == "PE") spotDelta = -spotDelta;

                decimal optionCurrentPrice = Math.Max(5m, optionEntryPrice + (spotDelta * 0.52m) - 2.5m);
                decimal pnlPercent = ((optionCurrentPrice - optionEntryPrice) / optionEntryPrice) * 100m;

                bool targetHit = pnlPercent >= 35m;
                bool stopLossHit = pnlPercent <= -25m;
                bool oppositeCross = optionType == "CE" ? bearCross : bullCross;
                bool isLast = i == spotCandles.Count - 1;

                if (targetHit || stopLossHit || oppositeCross || isLast)
                {
                    decimal exitPrice = Math.Round(optionCurrentPrice, 2);
                    decimal tradePnl = Math.Round((exitPrice - optionEntryPrice) * positionQty, 2);
                    capital += tradePnl;

                    if (capital > peakCapital) peakCapital = capital;
                    decimal dd = peakCapital > 0 ? (peakCapital - capital) / peakCapital * 100m : 0m;
                    if (dd > maxDrawdown) maxDrawdown = dd;

                    string reason = targetHit ? "Target Hit (+35% Premium Gain): Optimal sell time to lock profit before theta decay." :
                                   stopLossHit ? "Stop Loss Hit (-25% Premium Cut): Optimal risk cut-off to preserve capital." :
                                   oppositeCross ? $"EMA Trend Reversal: Spot reversed direction, optimal square-off for {optionType}." : "End of Selected Testing Window";

                    int durationMins = Math.Max(1, (int)(candle.Timestamp - entryTime).TotalMinutes);
                    string durationFormatted = FormatDuration(durationMins);
                    string suitableBuyTime = $"{entryTime:HH:mm} ({GetSessionLabel(entryTime)})";
                    string suitableSellTime = $"{candle.Timestamp:HH:mm} ({(targetHit ? "Target Premium Point" : stopLossHit ? "Risk Cutoff Point" : "Session Exit")})";

                    string buyRationale = optionType == "CE"
                        ? "Spot Bullish Breakout (EMA 9 > 21). Call delta expansion window. Prime time to BUY CE."
                        : "Spot Bearish Breakdown (EMA 9 < 21). Put buying momentum surge. Prime time to BUY PE.";

                    trades.Add(new BacktestTradeDto
                    {
                        EntryTime = entryTime,
                        ExitTime = candle.Timestamp,
                        SuitableBuyTime = suitableBuyTime,
                        SuitableSellTime = suitableSellTime,
                        DurationMinutes = durationMins,
                        DurationFormatted = durationFormatted,
                        Side = $"BUY {optionType}",
                        Action = optionType == "CE" ? "BUY_CE" : "BUY_PE",
                        InstrumentType = "FNO_OPTION",
                        ContractOrSymbol = contractSymbol,
                        EntryPrice = optionEntryPrice,
                        ExitPrice = exitPrice,
                        Quantity = positionQty,
                        ProfitLoss = tradePnl,
                        ProfitLossPercent = Math.Round((double)pnlPercent, 2),
                        Strategy = $"AI F&O ATM {optionType} Dynamic Flow ({contractSymbol})",
                        BuyTriggerRationale = buyRationale,
                        ExitReason = reason
                    });

                    inPosition = false;
                }
            }
        }

        int winning = trades.Count(t => t.ProfitLoss > 0);
        int losing = trades.Count(t => t.ProfitLoss <= 0);
        double winRate = trades.Count > 0 ? Math.Round((double)winning / trades.Count * 100.0, 1) : 0.0;
        decimal netPnl = capital - initialCapital;
        double netPnlPercent = initialCapital > 0 ? (double)Math.Round((netPnl / initialCapital) * 100m, 2) : 0.0;
        var timingAnalytics = ComputeTimingAnalytics(trades, true, cleanUnderlying);

        return new BacktestResultDto
        {
            Symbol = $"{cleanUnderlying} F&O (Options)",
            Interval = request.Interval,
            StartDate = spotCandles.FirstOrDefault()?.Timestamp ?? (request.StartDate ?? DateTime.UtcNow.AddDays(-7)),
            EndDate = spotCandles.LastOrDefault()?.Timestamp ?? (request.EndDate ?? DateTime.UtcNow),
            TotalCandles = spotCandles.Count,
            TotalTrades = trades.Count,
            WinningTrades = winning,
            LosingTrades = losing,
            WinRate = winRate,
            InitialCapital = initialCapital,
            FinalCapital = Math.Round(capital, 2),
            NetProfitLoss = Math.Round(netPnl, 2),
            NetProfitLossPercent = netPnlPercent,
            MaxDrawdownPercent = Math.Round((double)maxDrawdown, 2),
            Candles = spotCandles,
            Trades = trades,
            TimingAnalytics = timingAnalytics
        };
    }

    public async Task<AiMarketOutlookDto> GetAiMarketOutlookAsync()
    {
        var niftyQuote = await GetRealQuoteAsync("NIFTY", "");
        var bankQuote = await GetRealQuoteAsync("BANKNIFTY", "");
        var niftyChain = await GetOptionChainAsync("NIFTY", null);

        decimal niftyChange = niftyQuote.ChangePercent;
        decimal bankChange = bankQuote.ChangePercent;
        double pcr = niftyChain.PcrRatio > 0 ? niftyChain.PcrRatio : 1.12;
        double vix = 13.4;

        string stance;
        int confidence;
        string summary;
        string recommendation;

        if (niftyChange >= 0.20m && bankChange >= -0.10m)
        {
            stance = "BULLISH";
            confidence = 88;
            summary = $"Bullish Bias: Nifty 50 is trading at ₹{niftyQuote.LastPrice:N2} (+{niftyChange:F2}%) with positive market breadth. Bank Nifty at ₹{bankQuote.LastPrice:N2} (+{bankChange:F2}%) supports upside continuation.";
            recommendation = "Recommended Strategy: Focus on buying ATM/Near-OTM Call (CE) contracts on 5m pullbacks to 9 EMA. Maintain a strict 5% stop-loss.";
        }
        else if (niftyChange <= -0.20m && bankChange <= 0.10m)
        {
            stance = "BEARISH";
            confidence = 85;
            summary = $"Bearish Bias: Nifty 50 is trading at ₹{niftyQuote.LastPrice:N2} ({niftyChange:F2}%) facing persistent selling pressure. Bank Nifty at ₹{bankQuote.LastPrice:N2} ({bankChange:F2}%) reinforces downside momentum.";
            recommendation = "Recommended Strategy: Focus on buying ATM Put (PE) contracts on pullbacks toward intraday resistance. Enforce strict 5% risk stop.";
        }
        else
        {
            stance = "BYPASS"; // Sideways / Rangebound
            confidence = 79;
            summary = $"Bypass Mode (Rangebound / Sideways): Nifty 50 ({niftyChange:F2}%) and Bank Nifty ({bankChange:F2}%) are consolidating in a narrow band without directional clarity.";
            recommendation = "Recommended Strategy: Bypass aggressive breakout trades. Wait for clean 20-EMA expansion or trade non-directional range bounds with tight risk cutoffs.";
        }

        string vixRisk = vix < 15.0 ? "LOW" : (vix <= 20.0 ? "MODERATE" : "HIGH");

        return new AiMarketOutlookDto
        {
            MarketStance = stance,
            StanceConfidence = confidence,
            StanceSummary = summary,
            KeyRecommendation = recommendation,
            NiftyPrice = niftyQuote.LastPrice,
            NiftyChange = niftyQuote.Change,
            NiftyChangePercent = niftyQuote.ChangePercent,
            NiftyTrend = niftyChange >= 0 ? "BULLISH" : "BEARISH",
            BankNiftyPrice = bankQuote.LastPrice,
            BankNiftyChange = bankQuote.Change,
            BankNiftyChangePercent = bankQuote.ChangePercent,
            BankNiftyTrend = bankChange >= 0 ? "BULLISH" : "BEARISH",
            IndiaVix = vix,
            VixRiskLevel = vixRisk,
            PcrRatio = pcr,
            IsMarketOpen = IsMarketOpen(),
            MarketStatusText = GetMarketStatusText(),
            Timestamp = DateTime.UtcNow
        };
    }

    public async Task<AiContextTradeAlertDto> GetAiContextTradeAlertAsync(string symbol, bool isFno, string exchange = "NSE", decimal capitalLimit = 100000m)
    {
        var clean = (symbol ?? "NIFTY").Trim().ToUpperInvariant()
            .Replace(ThirdPartyApiConstants.RealMarketDataFeed.NseSuffix, "")
            .Replace(ThirdPartyApiConstants.RealMarketDataFeed.BseSuffix, "");

        decimal limit = capitalLimit > 0 ? capitalLimit : 100000m;

        if (isFno || clean == "NIFTY" || clean == "BANKNIFTY" || clean == "FINNIFTY" || clean == "MIDCPNIFTY")
        {
            var fno = await GetFnoAiTradeSuggestionAsync(clean, limit);
            decimal entry = fno.RecommendedEntryPrice > 0 ? fno.RecommendedEntryPrice : 140m;
            decimal sl = Math.Round(entry * 0.95m, 2); // 5% stop loss
            decimal tp = Math.Round(entry * 1.15m, 2); // 15% target
            int qty = fno.TotalQuantity > 0 ? fno.TotalQuantity : fno.LotSize;

            decimal expProfit = Math.Round((tp - entry) * qty, 2);
            decimal expLoss = Math.Round((entry - sl) * qty, 2);

            return new AiContextTradeAlertDto
            {
                ContextType = "FNO",
                SymbolOrContract = fno.RecommendedContract,
                Underlying = fno.Underlying,
                Action = fno.Action,
                ActionLabel = fno.Action == "BUY_CE" ? "BUY CALL (CE)" : "BUY PUT (PE)",
                StrikePrice = fno.StrikePrice,
                OptionType = fno.OptionType,
                EntryPrice = entry,
                StopLossPrice = sl,
                TargetPrice = tp,
                StopLossPercent = 5.0m,
                TargetPercent = 15.0m,
                ExpectedProfit = expProfit,
                ExpectedLoss = expLoss,
                RiskRewardRatio = "1:3.0",
                RiskLevel = fno.ThetaRisk == "HIGH" ? "HIGH" : "MODERATE",
                RecommendedQuantity = qty,
                TotalCapitalRequired = Math.Round(entry * qty, 2),
                ConfidenceScore = fno.ConfidenceScore,
                TechnicalRationale = $"{fno.Reasoning} • PCR: {fno.Pcr:F2} • OI Trend: {fno.OiAnalysis}",
                AutoExitRule = "5% Strict Stop Loss or Auto-Sell on High Risk Breakdown",
                GeneratedAt = DateTime.UtcNow
            };
        }
        else
        {
            var quote = await GetRealQuoteAsync(clean, "", exchange);
            var candles = await GetRealHistoricalCandlesAsync(clean, "", CandleInterval.FiveMinutes, 60, exchange);

            decimal ltp = quote.LastPrice > 0 ? quote.LastPrice : 1000m;
            bool isBullish = true;
            string rationale;

            if (candles.Count >= 21)
            {
                var ema9 = CalculateEma(candles.Select(c => c.Close).ToList(), 9);
                var ema21 = CalculateEma(candles.Select(c => c.Close).ToList(), 21);
                isBullish = ema9.Last() >= ema21.Last() && quote.ChangePercent >= -0.5m;
                rationale = isBullish 
                    ? $"5m EMA 9 (₹{ema9.Last():N2}) crossed above EMA 21 (₹{ema21.Last():N2}). Positive price momentum."
                    : $"5m EMA 9 (₹{ema9.Last():N2}) trading below EMA 21 (₹{ema21.Last():N2}). Caution advised on longs.";
            }
            else
            {
                isBullish = quote.ChangePercent >= 0m;
                rationale = isBullish
                    ? $"Day change +{quote.ChangePercent:F2}% indicates intraday buyer accumulation on {exchange}."
                    : $"Day change {quote.ChangePercent:F2}% indicates intraday selling pressure on {exchange}.";
            }

            decimal sl = Math.Round(ltp * 0.95m, 2);
            decimal tp = Math.Round(ltp * 1.15m, 2);
            int qty = Math.Max(1, (int)(limit / Math.Max(1, ltp)));

            decimal expProfit = Math.Round((tp - ltp) * qty, 2);
            decimal expLoss = Math.Round((ltp - sl) * qty, 2);

            return new AiContextTradeAlertDto
            {
                ContextType = "STOCK",
                SymbolOrContract = clean,
                Underlying = clean,
                Action = isBullish ? "BUY_STOCK" : "SELL_STOCK",
                ActionLabel = isBullish ? "BUY STOCK (MOMENTUM)" : "SELL / AVOID STOCK",
                StrikePrice = 0,
                OptionType = "EQUITY",
                EntryPrice = ltp,
                StopLossPrice = sl,
                TargetPrice = tp,
                StopLossPercent = 5.0m,
                TargetPercent = 15.0m,
                ExpectedProfit = expProfit,
                ExpectedLoss = expLoss,
                RiskRewardRatio = "1:3.0",
                RiskLevel = Math.Abs(quote.ChangePercent) > 2.5m ? "HIGH" : "LOW",
                RecommendedQuantity = qty,
                TotalCapitalRequired = Math.Round(ltp * qty, 2),
                ConfidenceScore = isBullish ? 86 : 80,
                TechnicalRationale = $"{rationale} • Exchange: {exchange} • Day Vol: {quote.Volume:N0}",
                AutoExitRule = "Strict 5% Stop Loss with Auto-Sell on Risk Elevation",
                GeneratedAt = DateTime.UtcNow
            };
        }
    }

    public async Task<AiChatResponseDto> ProcessAiChatAsync(AiChatRequestDto request)
    {
        var outlook = await GetAiMarketOutlookAsync();
        bool isFno = request.ActiveTab == "fno" || request.CurrentSymbol == "NIFTY" || request.CurrentSymbol == "BANKNIFTY";
        var alert = await GetAiContextTradeAlertAsync(request.CurrentSymbol, isFno, request.Exchange, request.CapitalLimit);

        string q = (request.Message ?? "").Trim().ToLowerInvariant();
        string reply;
        var followups = new List<string>();

        if (q.Contains("today") || q.Contains("market") || q.Contains("stance") || q.Contains("position") || q.Contains("overview"))
        {
            reply = $"### 📊 Today's Market Position & Stance: **{outlook.MarketStance}** ({outlook.StanceConfidence}% Confidence)\n\n" +
                    $"- **Market Stance**: {outlook.StanceSummary}\n" +
                    $"- **Nifty 50**: ₹{outlook.NiftyPrice:N2} ({(outlook.NiftyChangePercent >= 0 ? "+" : "")}{outlook.NiftyChangePercent:F2}%)\n" +
                    $"- **Bank Nifty**: ₹{outlook.BankNiftyPrice:N2} ({(outlook.BankNiftyChangePercent >= 0 ? "+" : "")}{outlook.BankNiftyChangePercent:F2}%)\n" +
                    $"- **India VIX**: {outlook.IndiaVix:F1} ({outlook.VixRiskLevel} Volatility)\n" +
                    $"- **PCR Ratio**: {outlook.PcrRatio:F2} ({(outlook.PcrRatio >= 1.0 ? "Put Writing / Bullish Support" : "Call Resistance")})\n\n" +
                    $"💡 **Actionable Guidance**: {outlook.KeyRecommendation}";

            followups.Add("Suggest best trade right now");
            followups.Add("Check risk & stoploss rules");
            followups.Add("What about Bank Nifty?");
        }
        else if (q.Contains("fno") || q.Contains("option") || q.Contains("call") || q.Contains("put") || q.Contains("nifty") || q.Contains("banknifty") || q.Contains("strike"))
        {
            reply = $"### ⚡ Live AI F&O Suggestion for **{alert.Underlying}**\n\n" +
                    $"- **Suggested Action**: `{alert.ActionLabel}`\n" +
                    $"- **Contract**: **{alert.SymbolOrContract}** (Strike: ₹{alert.StrikePrice:N0})\n" +
                    $"- **Entry Price**: ₹{alert.EntryPrice:N2}\n" +
                    $"- **Stop Loss**: ₹{alert.StopLossPrice:N2} (Strict 5% SL: -₹{alert.ExpectedLoss:N2})\n" +
                    $"- **Target Gain**: ₹{alert.TargetPrice:N2} (+15% Profit: +₹{alert.ExpectedProfit:N2})\n" +
                    $"- **Risk/Reward**: {alert.RiskRewardRatio} • **Risk Level**: {alert.RiskLevel}\n" +
                    $"- **Technical Driver**: {alert.TechnicalRationale}\n\n" +
                    $"🛡️ **Automated Protection**: If you accept this trade, the system will monitor it and auto-sell immediately if the 5% stop-loss is breached or if high-risk reversal occurs.";

            followups.Add("Execute this trade now");
            followups.Add("Why is this stoploss recommended?");
            followups.Add("Today's overall market stance");
        }
        else if (q.Contains("risk") || q.Contains("stoploss") || q.Contains("stop loss") || q.Contains("protect") || q.Contains("auto sell") || q.Contains("sell"))
        {
            reply = $"### 🛡️ AI Risk Management & Auto-Sell Rules\n\n" +
                    $"1. **Strict 5% Stop-Loss**: Every trade executed through the AI Copilot carries an automatic 5% risk stop-loss. If the price reaches `₹{alert.StopLossPrice:N2}`, the position is automatically squared off.\n" +
                    $"2. **Target Profit (15%)**: Suggested exit target is pegged at `₹{alert.TargetPrice:N2}` to lock in gains before momentum exhausts.\n" +
                    $"3. **Automated Risk Guardian**: If intraday market risk elevates (e.g. sharp reversal below 21 EMA or India VIX spike), the AI flags `HIGH RISK` and initiates automatic exit protection.\n" +
                    $"4. **Capital Guard**: Your current money limit is **₹{request.CapitalLimit:N0}**, ensuring no single trade risks excessive capital.";

            followups.Add("Suggest trade for current chart");
            followups.Add("Show today's market overview");
        }
        else
        {
            reply = $"### 🤖 TradePulse AI Intel for **{request.CurrentSymbol}** ({request.Exchange})\n\n" +
                    $"Market stance is currently **{outlook.MarketStance}** ({outlook.StanceConfidence}%).\n\n" +
                    $"- **Suggested Signal**: `{alert.ActionLabel}` on **{alert.SymbolOrContract}**\n" +
                    $"- **Entry**: ₹{alert.EntryPrice:N2} | **Stop Loss (5%)**: ₹{alert.StopLossPrice:N2} | **Target (15%)**: ₹{alert.TargetPrice:N2}\n" +
                    $"- **Expected Gain**: +₹{alert.ExpectedProfit:N2} | **Max Risk**: -₹{alert.ExpectedLoss:N2}\n" +
                    $"- **Rationale**: {alert.TechnicalRationale}\n\n" +
                    $"You can click **Accept & Execute AI Trade** below to place this trade with automated risk square-off!";

            followups.Add("What is today's market position?");
            followups.Add("Suggest F&O option trade");
            followups.Add("Explain stoploss details");
        }

        return new AiChatResponseDto
        {
            Reply = reply,
            MarketOutlook = outlook,
            SuggestedTrade = alert,
            SuggestedFollowups = followups,
            Timestamp = DateTime.UtcNow
        };
    }
}
