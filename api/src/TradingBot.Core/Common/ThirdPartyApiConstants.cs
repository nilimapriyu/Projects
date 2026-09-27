namespace TradingBot.Core.Common;

/// <summary>
/// Centralized repository of all 3rd-party APIs, endpoints, broker connections, and chart data feeds.
/// </summary>
public static class ThirdPartyApiConstants
{
    /// <summary>
    /// TradingView Real-Time Charting & Technical Analysis Configuration
    /// </summary>
    public static class TradingView
    {
        public const string WidgetScriptUrl = "https://s3.tradingview.com/tv.js";
        public const string DefaultExchange = "NSE";
        public const string DefaultTimezone = "Asia/Kolkata";
        public const string DefaultInterval = "5"; // 5-minute candles
        public const string ThemeDark = "dark";
        
        public static string FormatSymbol(string symbol, string exchange = "NSE")
        {
            var clean = symbol.Trim().ToUpperInvariant()
                .Replace(".NS", "")
                .Replace(".BO", "");
            return $"{exchange}:{clean}";
        }
    }

    /// <summary>
    /// Angel One SmartAPI Production Endpoints
    /// </summary>
    public static class AngelOneSmartApi
    {
        public const string BaseUrl = "https://apiconnect.angelone.in";
        public const string LoginEndpoint = "/rest/auth/angelbroking/user/v1/loginByPassword";
        public const string GenerateTokenEndpoint = "/rest/auth/angelbroking/jwt/v1/generateTokens";
        public const string GetProfileEndpoint = "/rest/secure/angelbroking/user/v1/getProfile";
        public const string PlaceOrderEndpoint = "/rest/secure/angelbroking/order/v1/placeOrder";
        public const string OrderBookEndpoint = "/rest/secure/angelbroking/order/v1/getOrderBook";
        public const string PositionsEndpoint = "/rest/secure/angelbroking/order/v1/getPosition";
        public const string MarketQuoteEndpoint = "/rest/secure/angelbroking/market/v1/quote/";
        public const string CandleDataEndpoint = "/rest/secure/angelbroking/historical/v1/getCandleData";
    }

    /// <summary>
    /// Real Exchange Market Data Feed Endpoints
    /// </summary>
    public static class RealMarketDataFeed
    {
        public const string ChartApiUrlTemplate = "https://query1.finance.yahoo.com/v8/finance/chart/{0}?interval={1}&range={2}";
        public const string ChartApiDateRangeUrlTemplate = "https://query1.finance.yahoo.com/v8/finance/chart/{0}?interval={1}&period1={2}&period2={3}";
        public const string UserAgent = "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 (KHTML, like Gecko)";
        public const string NseSuffix = ".NS";
        public const string BseSuffix = ".BO";
        public const string Nifty50Ticker = "^NSEI";
        public const string BankNiftyTicker = "^NSEBANK";
        public const string IndiaVixTicker = "^INDIAVIX";
        public const string SensexTicker = "^BSESN";
    }
}
