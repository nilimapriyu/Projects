using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TradingBot.Core.Entities;

public class Candle
{
    [Key]
    public long Id { get; set; }

    [Required]
    [MaxLength(20)]
    public string Symbol { get; set; } = string.Empty;

    public DateTime Timestamp { get; set; }

    [Column(TypeName = "decimal(18, 4)")]
    public decimal Open { get; set; }

    [Column(TypeName = "decimal(18, 4)")]
    public decimal High { get; set; }

    [Column(TypeName = "decimal(18, 4)")]
    public decimal Low { get; set; }

    [Column(TypeName = "decimal(18, 4)")]
    public decimal Close { get; set; }

    public long Volume { get; set; }
}
