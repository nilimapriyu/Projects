using System.Text.Json;
using EmailAutomation.Api.Models;

namespace EmailAutomation.Api.Services;

public class ScheduledEmailJob
{
    public string Id { get; set; } = string.Empty;
    public DateTimeOffset ScheduledAtUtc { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public string Status { get; set; } = "Pending";
    public List<ScheduledEmailMessage> Messages { get; set; } = new();
    public int SentCount { get; set; }
    public int FailedCount { get; set; }
}

public class ScheduledEmailMessage
{
    public string ToEmail { get; set; } = string.Empty;
    public string RecipientName { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string HtmlBody { get; set; } = string.Empty;
    public string? Cc { get; set; }
    public string? Bcc { get; set; }
    public string Status { get; set; } = "Pending";
    public string? ErrorMessage { get; set; }
    public List<ScheduledEmailAttachment> Attachments { get; set; } = new();
}

public class ScheduledEmailAttachment
{
    public string StoredPath { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = "application/octet-stream";
}

public class ScheduledEmailJobResponse
{
    public string Id { get; set; } = string.Empty;
    public DateTimeOffset ScheduledAtUtc { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
    public string Status { get; set; } = string.Empty;
    public List<ScheduledEmailMessageResponse> Messages { get; set; } = new();
    public int SentCount { get; set; }
    public int FailedCount { get; set; }
}

public class ScheduledEmailMessageResponse
{
    public string ToEmail { get; set; } = string.Empty;
    public string RecipientName { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? ErrorMessage { get; set; }
}

public class ScheduledEmailStore
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    private readonly object _sync = new();
    private readonly string _dataDirectory = Path.Combine(AppContext.BaseDirectory, "data", "scheduled-emails");
    private readonly string _jobsPath;
    private readonly ILogger<ScheduledEmailStore> _logger;
    private List<ScheduledEmailJob> _jobs = new();

    public ScheduledEmailStore(ILogger<ScheduledEmailStore> logger)
    {
        _logger = logger;
        Directory.CreateDirectory(_dataDirectory);
        _jobsPath = Path.Combine(_dataDirectory, "jobs.json");
        Load();
    }

    public string GetAttachmentDirectory(string jobId) =>
        Path.Combine(_dataDirectory, "attachments", jobId);

    public List<ScheduledEmailJob> GetAll()
    {
        lock (_sync)
        {
            return _jobs
                .OrderBy(job => job.ScheduledAtUtc)
                .Select(Clone)
                .ToList();
        }
    }

    public ScheduledEmailJob Add(ScheduledEmailJob job)
    {
        lock (_sync)
        {
            _jobs.Add(job);
            Save();
            return Clone(job);
        }
    }

    public bool Cancel(string id)
    {
        lock (_sync)
        {
            var job = _jobs.FirstOrDefault(item =>
                item.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
            if (job == null || job.Status != "Pending") return false;

            job.Status = "Cancelled";
            Save();
            DeleteAttachments(job.Id);
            return true;
        }
    }

    public void DeleteAttachments(string jobId)
    {
        var attachmentDirectory = GetAttachmentDirectory(jobId);
        if (Directory.Exists(attachmentDirectory))
        {
            Directory.Delete(attachmentDirectory, recursive: true);
        }
    }

    public ScheduledEmailJob? ClaimNextDue(DateTimeOffset now)
    {
        lock (_sync)
        {
            var job = _jobs
                .Where(item => item.Status == "Pending" && item.ScheduledAtUtc <= now)
                .OrderBy(item => item.ScheduledAtUtc)
                .FirstOrDefault();
            if (job == null) return null;

            job.Status = "Sending";
            Save();
            return Clone(job);
        }
    }

    public void Update(ScheduledEmailJob updated)
    {
        lock (_sync)
        {
            var index = _jobs.FindIndex(item => item.Id == updated.Id);
            if (index < 0) throw new InvalidOperationException($"Scheduled email job '{updated.Id}' was not found.");

            _jobs[index] = updated;
            Save();
        }
    }

    private void Load()
    {
        if (!File.Exists(_jobsPath)) return;

        try
        {
            _jobs = JsonSerializer.Deserialize<List<ScheduledEmailJob>>(
                File.ReadAllText(_jobsPath), JsonOptions) ?? new List<ScheduledEmailJob>();
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Could not read the scheduled email queue at {QueuePath}", _jobsPath);
            throw new InvalidOperationException("The scheduled email queue is corrupted and could not be loaded.", ex);
        }

        var interruptedJobs = _jobs.Where(job => job.Status == "Sending").ToList();
        foreach (var job in interruptedJobs)
        {
            job.Status = "Interrupted";
            foreach (var message in job.Messages.Where(message => message.Status is "Pending" or "Sending"))
            {
                message.Status = "Skipped";
                message.ErrorMessage = "The application stopped while this schedule was processing. Check whether it was sent before scheduling it again.";
            }
        }

        if (interruptedJobs.Count > 0)
        {
            _logger.LogWarning(
                "Marked {JobCount} interrupted scheduled email job(s); verify delivery before retrying",
                interruptedJobs.Count);
            Save();
        }
    }

    private void Save()
    {
        var temporaryPath = _jobsPath + ".tmp";
        File.WriteAllText(temporaryPath, JsonSerializer.Serialize(_jobs, JsonOptions));
        File.Move(temporaryPath, _jobsPath, true);
    }

    private static ScheduledEmailJob Clone(ScheduledEmailJob job) =>
        JsonSerializer.Deserialize<ScheduledEmailJob>(JsonSerializer.Serialize(job, JsonOptions), JsonOptions)
        ?? throw new InvalidOperationException("Could not copy a scheduled email job.");
}

public class ScheduledEmailProcessor : BackgroundService
{
    private readonly ScheduledEmailStore _store;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ScheduledEmailProcessor> _logger;

    public ScheduledEmailProcessor(
        ScheduledEmailStore store,
        IServiceScopeFactory scopeFactory,
        ILogger<ScheduledEmailProcessor> logger)
    {
        _store = store;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var job = _store.ClaimNextDue(DateTimeOffset.UtcNow);
                if (job != null)
                {
                    await ProcessJobAsync(job, stoppingToken);
                    continue;
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while processing scheduled emails");
            }

            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }

    private async Task ProcessJobAsync(ScheduledEmailJob job, CancellationToken stoppingToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

        foreach (var message in job.Messages.Where(message => message.Status == "Pending"))
        {
            stoppingToken.ThrowIfCancellationRequested();
            message.Status = "Sending";
            _store.Update(job);

            var openStreams = new List<FileStream>();
            try
            {
                var attachments = new List<IFormFile>();
                foreach (var attachment in message.Attachments)
                {
                    var stream = File.OpenRead(attachment.StoredPath);
                    openStreams.Add(stream);
                    attachments.Add(new FormFile(stream, 0, stream.Length, "attachments", attachment.FileName)
                    {
                        Headers = new HeaderDictionary(),
                        ContentType = attachment.ContentType
                    });
                }

                var result = await emailService.SendEmailAsync(
                    message.ToEmail,
                    message.RecipientName,
                    message.Subject,
                    message.HtmlBody,
                    attachments,
                    null,
                    message.Cc,
                    message.Bcc);

                message.Status = result.Success ? "Sent" : "Failed";
                message.ErrorMessage = result.Success ? null : result.Message;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Scheduled email failed for {Recipient}", message.ToEmail);
                message.Status = "Failed";
                message.ErrorMessage = ex.Message;
            }
            finally
            {
                foreach (var stream in openStreams) await stream.DisposeAsync();
            }

            job.SentCount = job.Messages.Count(item => item.Status == "Sent");
            job.FailedCount = job.Messages.Count(item => item.Status == "Failed");
            _store.Update(job);
        }

        job.Status = job.FailedCount == job.Messages.Count ? "Failed" : "Completed";
        _store.Update(job);
        _store.DeleteAttachments(job.Id);
    }
}
