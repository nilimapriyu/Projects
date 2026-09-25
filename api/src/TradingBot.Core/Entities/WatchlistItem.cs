using System.ComponentModel.DataAnnotations;
using TradingBot.Core.Enums;

namespace TradingBot.Core.Entities;

public class WatchlistItem
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(20)]
    public string Symbol { get; set; } = string.Empty;

    [MaxLength(10)]
    public string Exchange { get; set; } = "NSE";

    [MaxLength(30)]
    public string InstrumentToken { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public CandleInterval Interval { get; set; } = CandleInterval.FiveMinutes;

    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
}
