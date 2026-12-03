using TradingBot.Core.Enums;

namespace TradingBot.Core.DTOs;

public class UpdateConfigDto
{
    public bool IsBotActive { get; set; }
    public TradingMode Mode { get; set; }
    public decimal MaxCapitalPerTrade { get; set; }
    public decimal? MaxTotalCapitalLimit { get; set; }
    public decimal? VirtualStartingBalance { get; set; }
    public decimal MaxDailyLossLimit { get; set; }
    public int MaxOpenPositions { get; set; }
    public double DefaultStopLossPercent { get; set; }
    public double DefaultTargetPercent { get; set; }
    public string? AngelOneApiKey { get; set; }
    public string? AngelOneClientCode { get; set; }
    public string? AngelOnePin { get; set; }
    public string? AngelOneTotpSecret { get; set; }
}
