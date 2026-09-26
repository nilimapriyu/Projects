using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TradingBot.Core.Entities;
using TradingBot.Core.Enums;

namespace TradingBot.Infrastructure.Data;

public static class DbInitializer
{
    /// <summary>
    /// Ensures that the database exists on the SQL Server instance (creating it via master if not present),
    /// applies EF Core migrations (or schema via EnsureCreated), and seeds default data.
    /// </summary>
    public static async Task InitializeAsync(TradingDbContext context, ILogger logger)
    {
        const int maxRetries = 4;
        int delaySeconds = 2;

        for (int attempt = 1; attempt <= maxRetries; attempt++)
        {
            try
            {
                logger.LogInformation("Verifying database state (Attempt {Attempt}/{MaxRetries})...", attempt, maxRetries);

                var connectionString = context.Database.GetConnectionString();
                if (string.IsNullOrWhiteSpace(connectionString))
                {
                    logger.LogWarning("No connection string configured for TradingDbContext.");
                    return;
                }

                // Step 1: Connect to 'master' to ensure target database physically exists on SQL Server
                await EnsureDatabaseExistsOnServerAsync(connectionString, logger);

                // Step 2: Check if any EF Core migrations exist in the compiled assembly
                var allMigrations = context.Database.GetMigrations().ToList();

                if (allMigrations.Any())
                {
                    logger.LogInformation("EF Core migrations detected ({Count} defined). Applying pending migrations...", allMigrations.Count);

                    try
                    {
                        await context.Database.MigrateAsync();
                        logger.LogInformation("Successfully applied EF Core migrations to database.");
                    }
                    catch (Exception ex) when (ex.Message.Contains("already an object named", StringComparison.OrdinalIgnoreCase)
                                            || ex.Message.Contains("already exists", StringComparison.OrdinalIgnoreCase))
                    {
                        logger.LogWarning("Tables already exist in database without migration history. Continuing with existing schema.");
                    }
                }
                else
                {
                    // No EF Core migrations exist: fallback to EnsureCreated
                    logger.LogInformation("No EF Core migrations found in assembly. Applying EnsureCreated...");
                    bool created = await context.Database.EnsureCreatedAsync();
                    if (created)
                    {
                        logger.LogInformation("Database tables created successfully via EnsureCreated.");
                    }
                    else
                    {
                        logger.LogInformation("Database tables already exist. Verified schema readiness.");
                    }
                }

                // Step 2.5: Safe check for MaxTotalCapitalLimit column on Configurations
                try
                {
                    await context.Database.ExecuteSqlRawAsync(@"
                        IF COL_LENGTH('Configurations', 'MaxTotalCapitalLimit') IS NULL
                        BEGIN
                            ALTER TABLE Configurations ADD MaxTotalCapitalLimit decimal(18, 4) NOT NULL DEFAULT 100000;
                        END");
                }
                catch (Exception colEx)
                {
                    logger.LogDebug("Column check note: {Message}", colEx.Message);
                }

                // Step 3: Verify baseline seed data exists
                await SeedInitialDataAsync(context, logger);
                return; // Successfully completed
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Database initialization attempt {Attempt}/{MaxRetries} failed: {ErrorMessage}", attempt, maxRetries, ex.Message);
                if (attempt == maxRetries)
                {
                    logger.LogError(ex, "Database initialization could not complete after {MaxRetries} attempts. Application will continue with in-memory fallback mode.", maxRetries);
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
    /// Connects to the 'master' database on SQL Server to verify or create the target database if it does not yet exist.
    /// This prevents Microsoft.Data.SqlClient.SqlException Error 4060 ('Cannot open database requested by login').
    /// </summary>
    private static async Task EnsureDatabaseExistsOnServerAsync(string connectionString, ILogger logger)
    {
        try
        {
            var builder = new SqlConnectionStringBuilder(connectionString);
            var targetDatabase = builder.InitialCatalog;

            if (string.IsNullOrWhiteSpace(targetDatabase) || string.Equals(targetDatabase, "master", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            // Temporarily point connection to 'master' to execute database check/creation
            builder.InitialCatalog = "master";
            builder.ConnectTimeout = 15;

            await using var masterConnection = new SqlConnection(builder.ConnectionString);
            await masterConnection.OpenAsync();

            var safeDbName = targetDatabase.Replace("]", "]]").Replace("'", "''");
            var sql = $@"
                IF DB_ID('{safeDbName}') IS NULL
                BEGIN
                    CREATE DATABASE [{safeDbName}];
                END";

            await using var command = masterConnection.CreateCommand();
            command.CommandText = sql;
            await command.ExecuteNonQueryAsync();

            logger.LogInformation("Verified database '{Database}' exists on SQL Server.", targetDatabase);
        }
        catch (Exception ex)
        {
            logger.LogWarning("Could not verify/create database via master: {Message}. Proceeding to EF Core connection.", ex.Message);
            // If user doesn't have master access, let EF Core attempt direct connection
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
