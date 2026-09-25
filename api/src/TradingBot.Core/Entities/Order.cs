using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TradingBot.Core.Enums;

namespace TradingBot.Core.Entities;

public class Order
{
    [Key]
    public long Id { get; set; }

    [Required]
    [MaxLength(20)]
    public string Symbol { get; set; } = string.Empty;

    [MaxLength(10)]
    public string Exchange { get; set; } = "NSE";

    public OrderSide Side { get; set; }

    public OrderType Type { get; set; }

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18, 4)")]
    public decimal Price { get; set; }

    [Column(TypeName = "decimal(18, 4)")]
    public decimal? StopLossPrice { get; set; }

    [Column(TypeName = "decimal(18, 4)")]
    public decimal? TargetPrice { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    public TradingMode Mode { get; set; } = TradingMode.Paper;

    [MaxLength(60)]
    public string? BrokerOrderId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? ExecutedAt { get; set; }

    [MaxLength(250)]
    public string? RejectReason { get; set; }
}
