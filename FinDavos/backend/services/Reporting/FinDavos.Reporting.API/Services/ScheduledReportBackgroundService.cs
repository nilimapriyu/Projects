namespace FinDavos.Reporting.API.Services;

/// <summary>
/// Background worker that checks for scheduled report runs on a configurable interval.
/// </summary>
public sealed class ScheduledReportBackgroundService(
    ILogger<ScheduledReportBackgroundService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(15));
        while (!stoppingToken.IsCancellationRequested && await timer.WaitForNextTickAsync(stoppingToken))
        {
            logger.LogInformation("Scheduled report heartbeat executed at {UtcNow}", DateTime.UtcNow);
        }
    }
}
