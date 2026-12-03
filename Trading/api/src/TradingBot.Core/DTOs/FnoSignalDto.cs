namespace TradingBot.Core.DTOs;

public class FnoSignalDto
{
    public string Underlying { get; set; } = "NIFTY";
    public decimal SpotPrice { get; set; }
    public string Action { get; set; } = "BUY_CE"; // "BUY_CE" | "BUY_PE" | "WAIT"
    public string RecommendedContract { get; set; } = string.Empty;
    public decimal StrikePrice { get; set; }
    public string OptionType { get; set; } = "CE"; // "CE" or "PE"
    public string Expiry { get; set; } = string.Empty;
    public decimal RecommendedEntryPrice { get; set; }
    public decimal StopLoss { get; set; }
    public decimal Target1 { get; set; }
    public decimal Target2 { get; set; }
    public string RiskRewardRatio { get; set; } = "1:2.4";
    public int LotSize { get; set; } = 25;
    public int RecommendedLots { get; set; } = 1;
    public int TotalQuantity { get; set; } = 25;
    public decimal TotalCapitalRequired { get; set; }
    public decimal UserCapitalLimit { get; set; } = 100000m;
    public decimal RemainingCapitalBuffer { get; set; }
    public int ConfidenceScore { get; set; } = 88; // %
    public string Reasoning { get; set; } = string.Empty;

    // Technical indicators powering the suggestion
    public string SpotTrend { get; set; } = "BULLISH";
    public double Pcr { get; set; } = 1.15;
    public double IndiaVix { get; set; } = 13.4;
    public double Delta { get; set; } = 0.52;
    public string ThetaRisk { get; set; } = "LOW";
    public string OiAnalysis { get; set; } = "Call Short-Covering + Fresh Put Writing";
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
}

public class FnoBacktestRequestDto
{
    public string Underlying { get; set; } = "NIFTY";
    public string Interval { get; set; } = "5m";
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal CapitalLimit { get; set; } = 100000m;
    public string StrategyType { get; set; } = "MOMENTUM_CE_PE"; // "MOMENTUM_CE_PE" | "PCR_REVERSAL"
}
