namespace TradingBot.Core.DTOs;

public class MarketSearchDto
{
    public string Symbol { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Exchange { get; set; } = "NSE";
    public string InstrumentType { get; set; } = "EQUITY"; // "EQUITY" | "INDEX" | "FNO"
    public string InstrumentToken { get; set; } = string.Empty;
    public decimal LastPrice { get; set; }
    public decimal ChangePercent { get; set; }
    public int LotSize { get; set; } = 1;
}
