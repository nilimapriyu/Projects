using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TradingBot.Core.Enums;

namespace TradingBot.Core.Entities;

public class Position
{
    [Key]
    public long Id { get; set; }

    [Required]
    [MaxLength(20)]
    public string Symbol { get; set; } = string.Empty;

    public OrderSide Side { get; set; } = OrderSide.Buy;

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18, 4)")]
    public decimal AverageEntryPrice { get; set; }

    [Column(TypeName = "decimal(18, 4)")]
    public decimal CurrentPrice { get; set; }

    [Column(TypeName = "decimal(18, 4)")]
    public decimal UnrealizedPnL { get; set; }

    [Column(TypeName = "decimal(18, 4)")]
    public decimal RealizedPnL { get; set; }

    [Column(TypeName = "decimal(18, 4)")]
    public decimal? StopLossPrice { get; set; }

    [Column(TypeName = "decimal(18, 4)")]
    public decimal? TargetPrice { get; set; }

    public TradingMode Mode { get; set; } = TradingMode.Paper;

    public DateTime OpenedAt { get; set; } = DateTime.UtcNow;

    public DateTime? ClosedAt { get; set; }

    public bool IsOpen { get; set; } = true;
}
