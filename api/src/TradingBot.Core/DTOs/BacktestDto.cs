using TradingBot.Core.Entities;

namespace TradingBot.Core.DTOs;

public class BacktestRequestDto
{
    public string Symbol { get; set; } = "RELIANCE";
    public string Interval { get; set; } = "5m";
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal InitialCapital { get; set; } = 100000m;
}

public class BacktestResultDto
{
    public string Symbol { get; set; } = string.Empty;
    public string Interval { get; set; } = "5m";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int TotalCandles { get; set; }
    public int TotalTrades { get; set; }
    public int WinningTrades { get; set; }
    public int LosingTrades { get; set; }
    public double WinRate { get; set; }
    public decimal InitialCapital { get; set; }
    public decimal FinalCapital { get; set; }
    public decimal NetProfitLoss { get; set; }
    public double NetProfitLossPercent { get; set; }
    public double MaxDrawdownPercent { get; set; }
    public List<Candle> Candles { get; set; } = new();
    public List<BacktestTradeDto> Trades { get; set; } = new();
    public OptimalTimingAnalyticsDto TimingAnalytics { get; set; } = new();
}

public class OptimalTimingAnalyticsDto
{
    public string BestBuyTimeWindow { get; set; } = "09:30 AM - 10:45 AM (Opening Momentum)";
    public string BestSellTimeGuidance { get; set; } = "Exit when target reached (+35% for options / +2.5% for stocks) or before 02:45 PM";
    public string RecommendedActionStance { get; set; } = "BUY CE Favored";
    public double AverageWinningHoldMinutes { get; set; } = 35.0;
    public string AverageHoldDurationFormatted { get; set; } = "35 mins";
    public double MorningSessionWinRate { get; set; }
    public double MiddaySessionWinRate { get; set; }
    public double AfternoonSessionWinRate { get; set; }
    public int TotalCeTrades { get; set; }
    public int TotalPeTrades { get; set; }
    public double CeWinRate { get; set; }
    public double PeWinRate { get; set; }
    public string StrategyAdvice { get; set; } = string.Empty;
}

public class BacktestTradeDto
{
    public DateTime EntryTime { get; set; }
    public DateTime ExitTime { get; set; }
    public string SuitableBuyTime { get; set; } = string.Empty;
    public string SuitableSellTime { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public string DurationFormatted { get; set; } = string.Empty;
    public string Side { get; set; } = "BUY";
    public string Action { get; set; } = "BUY_STOCK"; // BUY_CE, BUY_PE, BUY_STOCK, SELL_STOCK
    public string InstrumentType { get; set; } = "EQUITY"; // FNO_OPTION or EQUITY
    public string ContractOrSymbol { get; set; } = string.Empty;
    public decimal EntryPrice { get; set; }
    public decimal ExitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal ProfitLoss { get; set; }
    public double ProfitLossPercent { get; set; }
    public string Strategy { get; set; } = string.Empty;
    public string BuyTriggerRationale { get; set; } = string.Empty;
    public string ExitReason { get; set; } = string.Empty;
}
