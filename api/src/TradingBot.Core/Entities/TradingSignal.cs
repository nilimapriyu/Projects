using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TradingBot.Core.Enums;

namespace TradingBot.Core.Entities;

public class TradingSignal
{
    [Key]
    public long Id { get; set; }

    [Required]
    [MaxLength(20)]
    public string Symbol { get; set; } = string.Empty;

    public SignalType SignalType { get; set; }

    [MaxLength(50)]
    public string StrategyName { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18, 4)")]
    public decimal Price { get; set; }

    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    [MaxLength(250)]
    public string TriggerReason { get; set; } = string.Empty;

    public bool IsExecuted { get; set; } = false;

    public long? ExecutedOrderId { get; set; }
}
