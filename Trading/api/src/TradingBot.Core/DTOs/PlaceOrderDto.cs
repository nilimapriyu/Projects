using TradingBot.Core.Enums;

namespace TradingBot.Core.DTOs;

public class PlaceOrderDto
{
    public string Symbol { get; set; } = string.Empty;
    public string Exchange { get; set; } = "NSE";
    public OrderSide Side { get; set; }
    public OrderType Type { get; set; } = OrderType.Market;
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal? StopLossPrice { get; set; }
    public decimal? TargetPrice { get; set; }
    public TradingMode Mode { get; set; }
}
