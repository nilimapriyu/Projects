using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TradingBot.Core.Entities;
using TradingBot.Core.Enums;

namespace TradingBot.Infrastructure.Data;

public static class DbInitializer
{
    /// <summary>
    /// Automatically applies EF Core migrations if defined, or creates the database schema via EnsureCreated if no migrations exist.
    /// Also verifies and seeds baseline configuration and watchlist items.
    /// Includes retry logic for SQL Server startup delays.
    /// </summary>
    public static async Task InitializeAsync(TradingDbContext context, ILogger logger)
    {
        const int maxRetries = 3;
        int delaySeconds = 2;

        for (int attempt = 1; attempt <= maxRetries; attempt++)
        {
            try
            {
                logger.LogInformation("Verifying database state (Attempt {Attempt}/{MaxRetries})...", attempt, maxRetries);

                // Check if any EF Core migrations exist in the compiled assembly
                var allMigrations = context.Database.GetMigrations().ToList();

                if (allMigrations.Any())
                {
                    logger.LogInformation("EF Core migrations detected ({Count} defined). Checking pending migrations...", allMigrations.Count);

                    var pendingMigrations = (await context.Database.GetPendingMigrationsAsync()).ToList();
                    if (pendingMigrations.Any())
                    {
                        logger.LogInformation("Applying {Count} pending migration(s): {Migrations}",
                            pendingMigrations.Count, string.Join(", ", pendingMigrations));

                        try
                        {
                            await context.Database.MigrateAsync();
                            logger.LogInformation("Successfully applied pending EF Core migrations.");
                        }
                        catch (Exception ex) when (ex.Message.Contains("already an object named", StringComparison.OrdinalIgnoreCase)
                                                || ex.Message.Contains("already exists", StringComparison.OrdinalIgnoreCase))
                        {
                            // Handles existing tables created via EnsureCreated before migrations were added
                            logger.LogWarning("Tables already exist in database without migration history. Continuing with existing schema.");
                        }
                    }
                    else
                    {
                        logger.LogInformation("Database is up to date. All migrations have already been applied.");
                    }
                }
                else
                {
                    // No EF Core migrations exist: automatic fallback for new or initial database
                    logger.LogInformation("No EF Core migrations found in assembly. Automatically creating/verifying database schema via EnsureCreated...");
                    bool created = await context.Database.EnsureCreatedAsync();
                    if (created)
                    {
                        logger.LogInformation("New database and tables created successfully via EnsureCreated.");
                    }
                    else
                    {
                        logger.LogInformation("Database already exists. Verified schema readiness.");
                    }
                }

                // Verify baseline seed data exists
                await SeedInitialDataAsync(context, logger);
                return; // Successfully completed
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Database initialization attempt {Attempt}/{MaxRetries} failed: {ErrorMessage}", attempt, maxRetries, ex.Message);
                if (attempt == maxRetries)
                {
                    logger.LogError(ex, "Database initialization could not complete after {MaxRetries} attempts. Application will continue in Paper/Mock mode.", maxRetries);
                }
                else
                {
                    await Task.Delay(TimeSpan.FromSeconds(delaySeconds));
                    delaySeconds *= 2;
                }
            }
        }
    }

    /// <summary>
    /// Ensures default watchlist items and bot configuration are populated in the database.
    /// </summary>
    public static async Task SeedInitialDataAsync(TradingDbContext context, ILogger logger)
    {
        try
        {
            bool hasChanges = false;

            // Seed default watchlist items if table is empty
            if (!await context.Watchlist.AnyAsync())
            {
                logger.LogInformation("Seeding default watchlist items (RELIANCE, TCS, INFY, HDFCBANK)...");
                await context.Watchlist.AddRangeAsync(
                    new WatchlistItem { Symbol = "RELIANCE", Exchange = "NSE", InstrumentToken = "2885", IsActive = true, Interval = CandleInterval.FiveMinutes, AddedAt = DateTime.UtcNow },
                    new WatchlistItem { Symbol = "TCS", Exchange = "NSE", InstrumentToken = "11536", IsActive = true, Interval = CandleInterval.FiveMinutes, AddedAt = DateTime.UtcNow },
                    new WatchlistItem { Symbol = "INFY", Exchange = "NSE", InstrumentToken = "1594", IsActive = true, Interval = CandleInterval.FiveMinutes, AddedAt = DateTime.UtcNow },
                    new WatchlistItem { Symbol = "HDFCBANK", Exchange = "NSE", InstrumentToken = "1333", IsActive = true, Interval = CandleInterval.FiveMinutes, AddedAt = DateTime.UtcNow }
                );
                hasChanges = true;
            }

            // Seed default bot configuration if empty
            if (!await context.Configurations.AnyAsync())
            {
                logger.LogInformation("Seeding default bot configuration (Paper mode, 100k balance)...");
                await context.Configurations.AddAsync(new BotConfiguration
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
                });
                hasChanges = true;
            }

            if (hasChanges)
            {
                await context.SaveChangesAsync();
                logger.LogInformation("Default database seed data committed successfully.");
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed while seeding initial database records: {ErrorMessage}", ex.Message);
        }
    }
}
