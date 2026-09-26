using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TradingBot.Core.Enums;

namespace TradingBot.Core.Entities;

public class BotConfiguration
{
    [Key]
    public int Id { get; set; } = 1;

    public bool IsBotActive { get; set; } = true;

    public TradingMode Mode { get; set; } = TradingMode.Paper;

    [Column(TypeName = "decimal(18, 4)")]
    public decimal VirtualStartingBalance { get; set; } = 100000m;

    [Column(TypeName = "decimal(18, 4)")]
    public decimal MaxTotalCapitalLimit { get; set; } = 100000m;

    [Column(TypeName = "decimal(18, 4)")]
    public decimal CurrentBalance { get; set; } = 100000m;

    [Column(TypeName = "decimal(18, 4)")]
    public decimal MaxCapitalPerTrade { get; set; } = 25000m;

    [Column(TypeName = "decimal(18, 4)")]
    public decimal MaxDailyLossLimit { get; set; } = 2000m;

    public int MaxOpenPositions { get; set; } = 3;

    public double DefaultStopLossPercent { get; set; } = 1.0;

    public double DefaultTargetPercent { get; set; } = 2.0;

    [MaxLength(100)]
    public string AngelOneApiKey { get; set; } = string.Empty;

    [MaxLength(50)]
    public string AngelOneClientCode { get; set; } = string.Empty;

    [MaxLength(20)]
    public string AngelOnePin { get; set; } = string.Empty;

    [MaxLength(100)]
    public string AngelOneTotpSecret { get; set; } = string.Empty;

    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
}
