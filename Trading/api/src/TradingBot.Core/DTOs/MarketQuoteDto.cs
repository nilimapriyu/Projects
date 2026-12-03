namespace TradingBot.Core.DTOs;

public class MarketQuoteDto
{
    public string Symbol { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public decimal LastPrice { get; set; }
    public decimal Open { get; set; }
    public decimal High { get; set; }
    public decimal Low { get; set; }
    public decimal Close { get; set; }
    public decimal Change { get; set; }
    public decimal ChangePercent { get; set; }
    public long Volume { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public bool IsMarketOpen { get; set; } = true;
    public string MarketStatusText { get; set; } = string.Empty;
}
