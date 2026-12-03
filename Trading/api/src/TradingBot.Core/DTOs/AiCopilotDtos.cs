namespace TradingBot.Core.DTOs;

public class AiMarketOutlookDto
{
    public string MarketStance { get; set; } = "BULLISH"; // "BULLISH" | "BEARISH" | "BYPASS" (Sideways/Rangebound)
    public int StanceConfidence { get; set; } = 88; // %
    public string StanceSummary { get; set; } = string.Empty;
    public string KeyRecommendation { get; set; } = string.Empty;
    public decimal NiftyPrice { get; set; }
    public decimal NiftyChange { get; set; }
    public decimal NiftyChangePercent { get; set; }
    public string NiftyTrend { get; set; } = "BULLISH";
    public decimal BankNiftyPrice { get; set; }
    public decimal BankNiftyChange { get; set; }
    public decimal BankNiftyChangePercent { get; set; }
    public string BankNiftyTrend { get; set; } = "BULLISH";
    public double IndiaVix { get; set; } = 13.4;
    public string VixRiskLevel { get; set; } = "LOW"; // "LOW" | "MODERATE" | "HIGH"
    public double PcrRatio { get; set; } = 1.15;
    public bool IsMarketOpen { get; set; }
    public string MarketStatusText { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}

public class AiContextTradeAlertDto
{
    public string ContextType { get; set; } = "FNO"; // "FNO" | "STOCK"
    public string SymbolOrContract { get; set; } = string.Empty;
    public string Underlying { get; set; } = string.Empty;
    public string Action { get; set; } = "BUY_CE"; // "BUY_CE" | "BUY_PE" | "BUY_STOCK" | "SELL_STOCK" | "HOLD"
    public string ActionLabel { get; set; } = string.Empty;
    public decimal StrikePrice { get; set; }
    public string OptionType { get; set; } = "CE"; // "CE" | "PE" | "EQUITY"
    public decimal EntryPrice { get; set; }
    public decimal StopLossPrice { get; set; }
    public decimal TargetPrice { get; set; }
    public decimal StopLossPercent { get; set; } = 5.0m;
    public decimal TargetPercent { get; set; } = 15.0m;
    public decimal ExpectedProfit { get; set; }
    public decimal ExpectedLoss { get; set; }
    public string RiskRewardRatio { get; set; } = "1:3.0";
    public string RiskLevel { get; set; } = "LOW"; // "LOW" | "MODERATE" | "HIGH"
    public int RecommendedQuantity { get; set; } = 25;
    public decimal TotalCapitalRequired { get; set; }
    public int ConfidenceScore { get; set; } = 88;
    public string TechnicalRationale { get; set; } = string.Empty;
    public string AutoExitRule { get; set; } = "5% Strict Stop-Loss or Auto-Sell on High Risk Breakdown";
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
}

public class AiChatRequestDto
{
    public string Message { get; set; } = string.Empty;
    public string ActiveTab { get; set; } = "stocks"; // "stocks" | "fno" | "emulator" | "historical"
    public string CurrentSymbol { get; set; } = "NIFTY";
    public string Exchange { get; set; } = "NSE";
    public decimal CurrentPrice { get; set; }
    public decimal CapitalLimit { get; set; } = 100000m;
}

public class AiChatResponseDto
{
    public string Reply { get; set; } = string.Empty;
    public AiMarketOutlookDto? MarketOutlook { get; set; }
    public AiContextTradeAlertDto? SuggestedTrade { get; set; }
    public List<string> SuggestedFollowups { get; set; } = new();
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
