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
}

public class BacktestTradeDto
{
    public DateTime EntryTime { get; set; }
    public DateTime ExitTime { get; set; }
    public string Side { get; set; } = "BUY";
    public decimal EntryPrice { get; set; }
    public decimal ExitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal ProfitLoss { get; set; }
    public double ProfitLossPercent { get; set; }
    public string Strategy { get; set; } = string.Empty;
    public string ExitReason { get; set; } = string.Empty;
}
