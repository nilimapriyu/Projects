using TradingBot.Core.Enums;

namespace TradingBot.Core.DTOs;

public class BotStatusDto
{
    public bool IsActive { get; set; }
    public TradingMode Mode { get; set; }
    public decimal TotalBalance { get; set; }
    public decimal MaxTotalCapitalLimit { get; set; }
    public decimal DeployedCapital { get; set; }
    public decimal AvailableCapital { get; set; }
    public decimal DayPnL { get; set; }
    public int ActivePositionsCount { get; set; }
    public int TotalTradesToday { get; set; }
    public double WinRate { get; set; }
    public decimal MaxDailyLossLimit { get; set; }
    public bool CircuitBreakerTriggered { get; set; }
    public bool IsMarketOpen { get; set; }
    public string MarketStatusText { get; set; } = string.Empty;
    public DateTime LastUpdated { get; set; }
}
