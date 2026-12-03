using Microsoft.EntityFrameworkCore;
using TradingBot.Core.Entities;
using TradingBot.Core.Enums;

namespace TradingBot.Infrastructure.Data;

public class TradingDbContext : DbContext
{
    public TradingDbContext(DbContextOptions<TradingDbContext> options) : base(options)
    {
    }

    public DbSet<WatchlistItem> Watchlist => Set<WatchlistItem>();
    public DbSet<Candle> Candles => Set<Candle>();
    public DbSet<TradingSignal> Signals => Set<TradingSignal>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Position> Positions => Set<Position>();
    public DbSet<BotConfiguration> Configurations => Set<BotConfiguration>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.ConfigureWarnings(warnings => warnings.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<WatchlistItem>(entity =>
        {
            entity.HasIndex(e => e.Symbol).IsUnique();
        });

        modelBuilder.Entity<Candle>(entity =>
        {
            entity.HasIndex(e => new { e.Symbol, e.Timestamp });
        });

        modelBuilder.Entity<TradingSignal>(entity =>
        {
            entity.HasIndex(e => e.Timestamp);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasIndex(e => e.CreatedAt);
            entity.HasIndex(e => e.Status);
        });

        modelBuilder.Entity<Position>(entity =>
        {
            entity.HasIndex(e => new { e.Symbol, e.IsOpen });
        });

        // Seed Default NSE Stocks
        modelBuilder.Entity<WatchlistItem>().HasData(
            new WatchlistItem { Id = 1, Symbol = "RELIANCE", Exchange = "NSE", InstrumentToken = "2885", IsActive = true, Interval = CandleInterval.FiveMinutes, AddedAt = DateTime.UtcNow },
            new WatchlistItem { Id = 2, Symbol = "TCS", Exchange = "NSE", InstrumentToken = "11536", IsActive = true, Interval = CandleInterval.FiveMinutes, AddedAt = DateTime.UtcNow },
            new WatchlistItem { Id = 3, Symbol = "INFY", Exchange = "NSE", InstrumentToken = "1594", IsActive = true, Interval = CandleInterval.FiveMinutes, AddedAt = DateTime.UtcNow },
            new WatchlistItem { Id = 4, Symbol = "HDFCBANK", Exchange = "NSE", InstrumentToken = "1333", IsActive = true, Interval = CandleInterval.FiveMinutes, AddedAt = DateTime.UtcNow }
        );

        // Seed Default Bot Configuration
        modelBuilder.Entity<BotConfiguration>().HasData(
            new BotConfiguration
            {
                Id = 1,
                IsBotActive = true,
                Mode = TradingMode.Paper,
                VirtualStartingBalance = 100000m,
                CurrentBalance = 100000m,
                MaxCapitalPerTrade = 25000m,
                MaxDailyLossLimit = 2000m,
                MaxOpenPositions = 3,
                DefaultStopLossPercent = 1.0,
                DefaultTargetPercent = 2.0,
                LastUpdated = DateTime.UtcNow
            }
        );
    }
}
