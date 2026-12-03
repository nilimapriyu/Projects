using System.Text.Json;
using System.Globalization;
using EmailAutomation.Api.Models;
using EmailAutomation.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmailAutomation.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmailController : ControllerBase
{
    private readonly ISettingsService _settingsService;
    private readonly IEmailService _emailService;
    private readonly ITemplateService _templateService;
    private readonly IExcelService _excelService;
    private readonly IResumeParserService _resumeParserService;
    private readonly IAtsService _atsService;
    private readonly ScheduledEmailStore _scheduledEmailStore;
    private readonly ILogger<EmailController> _logger;

    public EmailController(
        ISettingsService settingsService,
        IEmailService emailService,
        ITemplateService templateService,
        IExcelService excelService,
        IResumeParserService resumeParserService,
        IAtsService atsService,
        ScheduledEmailStore scheduledEmailStore,
        ILogger<EmailController> logger)
    {
        _settingsService = settingsService;
        _emailService = emailService;
        _templateService = templateService;
        _excelService = excelService;
        _resumeParserService = resumeParserService;
        _atsService = atsService;
        _scheduledEmailStore = scheduledEmailStore;
        _logger = logger;
    }

    [HttpGet("settings")]
    public ActionResult<SmtpSettings> GetSettings()
    {
        var settings = _settingsService.GetSettings();
        // Hide actual password in GET if needed, or return as is for editing
        return Ok(settings);
    }

    [HttpPost("settings")]
    public IActionResult SaveSettings([FromBody] SmtpSettings settings)
    {
        _settingsService.SaveSettings(settings);
        return Ok(new { success = true, message = "Settings saved successfully." });
    }

    [HttpPost("settings/test")]
    public async Task<ActionResult<SmtpTestResponse>> TestSmtp([FromBody] SmtpSettings? settings)
    {
        var result = await _emailService.TestConnectionAsync(settings);
        return Ok(result);
    }

    [HttpGet("templates")]
    public ActionResult<List<EmailTemplate>> GetTemplates()
    {
        return Ok(_templateService.GetTemplates());
    }

    [HttpPost("templates")]
    public ActionResult<EmailTemplate> AddTemplate([FromBody] EmailTemplate template)
    {
        if (string.IsNullOrWhiteSpace(template.Name) ||
            string.IsNullOrWhiteSpace(template.HtmlBody))
        {
            return BadRequest(new { error = "Template name and HTML body are required." });
        }

        var saved = _templateService.AddTemplate(template);
        return Ok(saved);
    }

    [HttpPut("templates/{id}")]
    public ActionResult<EmailTemplate> UpdateTemplate(string id, [FromBody] EmailTemplate template)
    {
        if (string.IsNullOrWhiteSpace(template.Name) ||
            string.IsNullOrWhiteSpace(template.HtmlBody))
        {
            return BadRequest(new { error = "Template name and email content are required." });
        }

        var updated = _templateService.UpdateTemplate(id, template);
        return updated == null ? NotFound() : Ok(updated);
    }

    [HttpDelete("templates/{id}")]
    public IActionResult DeleteTemplate(string id)
    {
        return _templateService.DeleteTemplate(id)
            ? Ok(new { success = true })
            : NotFound();
    }

    [HttpGet("profile/sample")]
    public ActionResult<CandidateProfile> GetSampleProfile()
    {
        return Ok(new CandidateProfile());
    }

    public class PreviewRequest
    {
        public string TemplateId { get; set; } = "modern";
        public CandidateProfile Profile { get; set; } = new();
        public string? RecipientName { get; set; }
        public string? RecipientCompany { get; set; }
        public string? SubjectTemplate { get; set; }
    }

    [HttpPost("templates/preview")]
    public IActionResult PreviewTemplate([FromBody] PreviewRequest request)
    {
        var html = _templateService.RenderTemplate(
            request.TemplateId, 
            request.Profile, 
            request.RecipientName, 
            request.RecipientCompany);

        var template = _templateService.GetTemplateById(request.TemplateId);
        var subjectTpl = !string.IsNullOrWhiteSpace(request.SubjectTemplate) 
            ? request.SubjectTemplate 
            : template?.DefaultSubject ?? "Application for...";

        var subject = _templateService.RenderSubject(subjectTpl, request.Profile, request.RecipientName, request.RecipientCompany);

        return Ok(new
        {
            subject,
            htmlBody = html
        });
    }

    [HttpPost("send")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<SendResponse>> SendSingleEmail(
        [FromForm] string? toEmail,
        [FromForm] string? recipientName,
        [FromForm] string? recipientCompany,
        [FromForm] string? recipientsJson,
        [FromForm] string? cc,
        [FromForm] string? bcc,
        [FromForm] string subject,
        [FromForm] string templateId,
        [FromForm] string profileJson,
        [FromForm] IList<IFormFile>? attachments)
    {
        CandidateProfile profile;
        try
        {
            profile = JsonSerializer.Deserialize<CandidateProfile>(profileJson, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new CandidateProfile();
        }
        catch
        {
            profile = new CandidateProfile();
        }

        // Support multiple individual To recipients if recipientsJson is provided
        var targetList = new List<ExcelRecipient>();
        if (!string.IsNullOrWhiteSpace(recipientsJson))
        {
            try
            {
                var parsed = JsonSerializer.Deserialize<List<ExcelRecipient>>(recipientsJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                if (parsed != null)
                {
                    targetList.AddRange(parsed.Where(r => !string.IsNullOrWhiteSpace(r.Email)));
                }
            }
            catch { }
        }

        if (targetList.Count == 0 && !string.IsNullOrWhiteSpace(toEmail))
        {
            targetList.Add(new ExcelRecipient
            {
                Email = toEmail.Trim(),
                Name = recipientName ?? string.Empty,
                Company = recipientCompany ?? string.Empty
            });
        }

        if (targetList.Count == 0)
        {
            return BadRequest(new SendResponse { Success = false, Message = "At least one valid To Email is required." });
        }

        if (targetList.Count == 1)
        {
            var r = targetList[0];
            var html = _templateService.RenderTemplate(templateId, profile, r.Name, r.Company);
            var renderedSubject = _templateService.RenderSubject(subject, profile, r.Name, r.Company);

            var result = await _emailService.SendEmailAsync(
                r.Email,
                r.Name,
                renderedSubject,
                html,
                attachments,
                null,
                cc,
                bcc);

            return Ok(result);
        }

        // Multiple To recipients: send SEPARATELY to each recipient (not as CC/BCC)
        int sentCount = 0;
        int failedCount = 0;
        var errors = new List<string>();

        foreach (var r in targetList)
        {
            var html = _templateService.RenderTemplate(templateId, profile, r.Name, r.Company);
            var renderedSubject = _templateService.RenderSubject(subject, profile, r.Name, r.Company);

            var res = await _emailService.SendEmailAsync(
                r.Email,
                r.Name,
                renderedSubject,
                html,
                attachments,
                null,
                cc,
                bcc);

            if (res.Success)
            {
                sentCount++;
            }
            else
            {
                failedCount++;
                errors.Add($"{r.Email}: {res.Message}");
            }

            await Task.Delay(300);
        }

        return Ok(new SendResponse
        {
            Success = sentCount > 0,
            Message = failedCount == 0
                ? $"Successfully sent {sentCount} separate individual emails!"
                : $"Sent {sentCount}/{targetList.Count} emails. Failed ({failedCount}): {string.Join("; ", errors)}",
            SentAt = DateTime.UtcNow
        });
    }

    [HttpPost("resume/parse")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<CandidateProfile>> ParseResume([FromForm] IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new { error = "No resume file was uploaded." });
        }

        try
        {
            using var stream = file.OpenReadStream();
            var profile = await _resumeParserService.ParseResumeAsync(stream, file.FileName);
            return Ok(profile);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to parse resume {FileName}", file.FileName);
            return BadRequest(new { error = "Failed to parse resume: " + ex.Message });
        }
    }

    [HttpPost("ats/check")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<AtsCheckResult>> CheckAts(
        [FromForm] IFormFile file,
        [FromForm] string? targetRole,
        [FromForm] string? jobDescription)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new { error = "Please upload a resume file (.pdf, .docx, or .txt)." });
        }

        try
        {
            using var stream = file.OpenReadStream();
            var result = await _atsService.AnalyzeResumeAsync(stream, file.FileName, targetRole, jobDescription);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ATS check failed for {FileName}", file.FileName);
            return BadRequest(new { error = "ATS analysis failed: " + ex.Message });
        }
    }

    [HttpPost("ats/improve")]
    public ActionResult<AtsImproveResponse> ImproveResume([FromBody] AtsImproveRequest request)
    {
        var result = _atsService.GenerateImprovedResume(request);
        return Ok(result);
    }

    [HttpPost("ats/download-docx")]
    public IActionResult DownloadImprovedDocx([FromBody] AtsImproveRequest request)
    {
        var bytes = _atsService.GenerateImprovedDocx(request);
        var info = _atsService.GenerateImprovedResume(request);
        return File(bytes, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", info.FileName);
    }

    [HttpPost("excel/parse")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<List<ExcelRecipient>>> ParseExcel([FromForm] IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("No file uploaded.");
        }

        try
        {
            using var stream = file.OpenReadStream();
            var recipients = await _excelService.ParseRecipientsAsync(stream, file.FileName);
            return Ok(recipients);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error parsing file {FileName}", file.FileName);
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("excel/sample")]
    public IActionResult DownloadSampleExcel()
    {
        var bytes = _excelService.GenerateSampleCsv();
        return File(bytes, "text/csv", "sample_recipients.csv");
    }

    [HttpGet("scheduled")]
    public ActionResult<List<ScheduledEmailJobResponse>> GetScheduledEmails()
    {
        return Ok(_scheduledEmailStore.GetAll().Select(ToScheduledEmailResponse).ToList());
    }

    [HttpDelete("scheduled/{id}")]
    public IActionResult CancelScheduledEmail(string id)
    {
        return _scheduledEmailStore.Cancel(id)
            ? Ok(new { success = true })
            : Conflict(new { error = "Only pending scheduled emails can be cancelled." });
    }

    [HttpPost("schedule/single")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<ScheduledEmailJobResponse>> ScheduleSingleEmail(
        [FromForm] string? toEmail,
        [FromForm] string? recipientName,
        [FromForm] string? recipientCompany,
        [FromForm] string? recipientsJson,
        [FromForm] string? cc,
        [FromForm] string? bcc,
        [FromForm] string subject,
        [FromForm] string templateId,
        [FromForm] string profileJson,
        [FromForm] string scheduledAt,
        [FromForm] IList<IFormFile>? attachments)
    {
        if (!TryParseFutureSchedule(scheduledAt, out var scheduledAtUtc))
        {
            return BadRequest(new { error = "Choose a future date and time to schedule this email." });
        }

        CandidateProfile profile;
        try
        {
            profile = JsonSerializer.Deserialize<CandidateProfile>(profileJson, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new CandidateProfile();
        }
        catch (JsonException)
        {
            return BadRequest(new { error = "Invalid candidate profile." });
        }

        var recipients = new List<ExcelRecipient>();
        if (!string.IsNullOrWhiteSpace(recipientsJson))
        {
            try
            {
                recipients = JsonSerializer.Deserialize<List<ExcelRecipient>>(recipientsJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new List<ExcelRecipient>();
            }
            catch (JsonException)
            {
                return BadRequest(new { error = "Invalid recipients list." });
            }
        }

        if (recipients.Count == 0 && !string.IsNullOrWhiteSpace(toEmail))
        {
            recipients.Add(new ExcelRecipient
            {
                Email = toEmail.Trim(),
                Name = recipientName ?? string.Empty,
                Company = recipientCompany ?? string.Empty
            });
        }

        recipients = recipients.Where(recipient => !string.IsNullOrWhiteSpace(recipient.Email)).ToList();
        if (recipients.Count == 0)
        {
            return BadRequest(new { error = "At least one valid recipient email is required." });
        }

        var job = new ScheduledEmailJob
        {
            Id = Guid.NewGuid().ToString("N"),
            ScheduledAtUtc = scheduledAtUtc
        };
        var savedAttachments = await SaveScheduledAttachmentsAsync(job.Id, attachments);

        foreach (var recipient in recipients)
        {
            job.Messages.Add(new ScheduledEmailMessage
            {
                ToEmail = recipient.Email.Trim(),
                RecipientName = recipient.Name,
                Subject = _templateService.RenderSubject(subject, profile, recipient.Name, recipient.Company),
                HtmlBody = _templateService.RenderTemplate(templateId, profile, recipient.Name, recipient.Company),
                Cc = cc,
                Bcc = bcc,
                Attachments = savedAttachments
            });
        }

        return Ok(ToScheduledEmailResponse(_scheduledEmailStore.Add(job)));
    }

    [HttpPost("schedule/bulk")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<ScheduledEmailJobResponse>> ScheduleBulkEmails(
        [FromForm] string recipientsJson,
        [FromForm] string subjectTemplate,
        [FromForm] string templateId,
        [FromForm] string profileJson,
        [FromForm] string? cc,
        [FromForm] string? bcc,
        [FromForm] string scheduledAt,
        [FromForm] IList<IFormFile>? attachments)
    {
        if (!TryParseFutureSchedule(scheduledAt, out var scheduledAtUtc))
        {
            return BadRequest(new { error = "Choose a future date and time to schedule this campaign." });
        }

        List<ExcelRecipient> recipients;
        CandidateProfile profile;
        try
        {
            recipients = JsonSerializer.Deserialize<List<ExcelRecipient>>(recipientsJson, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new List<ExcelRecipient>();
            profile = JsonSerializer.Deserialize<CandidateProfile>(profileJson, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new CandidateProfile();
        }
        catch (JsonException)
        {
            return BadRequest(new { error = "Invalid recipient list or candidate profile." });
        }

        recipients = recipients.Where(recipient => !string.IsNullOrWhiteSpace(recipient.Email)).ToList();
        if (recipients.Count == 0)
        {
            return BadRequest(new { error = "Select at least one recipient with a valid email address." });
        }

        var spreadsheetEmails = recipients
            .Select(recipient => recipient.Email.Trim())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var safeCc = RemoveSpreadsheetRecipients(cc, spreadsheetEmails);
        var safeBcc = RemoveSpreadsheetRecipients(bcc, spreadsheetEmails);

        var job = new ScheduledEmailJob
        {
            Id = Guid.NewGuid().ToString("N"),
            ScheduledAtUtc = scheduledAtUtc
        };
        var savedAttachments = await SaveScheduledAttachmentsAsync(job.Id, attachments);

        foreach (var recipient in recipients)
        {
            job.Messages.Add(new ScheduledEmailMessage
            {
                ToEmail = recipient.Email.Trim(),
                RecipientName = recipient.Name,
                Subject = _templateService.RenderSubject(subjectTemplate, profile, recipient.Name, recipient.Company),
                HtmlBody = _templateService.RenderTemplate(templateId, profile, recipient.Name, recipient.Company),
                Cc = safeCc,
                Bcc = safeBcc,
                Attachments = savedAttachments
            });
        }

        return Ok(ToScheduledEmailResponse(_scheduledEmailStore.Add(job)));
    }

    [HttpPost("send-bulk")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> SendBulkEmails(
        [FromForm] string recipientsJson,
        [FromForm] string subjectTemplate,
        [FromForm] string templateId,
        [FromForm] string profileJson,
        [FromForm] string? cc,
        [FromForm] string? bcc,
        [FromForm] IList<IFormFile>? attachments)
    {
        List<ExcelRecipient> recipients;
        try
        {
            recipients = JsonSerializer.Deserialize<List<ExcelRecipient>>(recipientsJson, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new List<ExcelRecipient>();
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = "Invalid recipients payload: " + ex.Message });
        }

        CandidateProfile profile;
        try
        {
            profile = JsonSerializer.Deserialize<CandidateProfile>(profileJson, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new CandidateProfile();
        }
        catch
        {
            profile = new CandidateProfile();
        }

        var status = new BulkSendStatus
        {
            TotalRecipients = recipients.Count
        };

        var spreadsheetEmails = recipients
            .Where(r => !string.IsNullOrWhiteSpace(r.Email))
            .Select(r => r.Email.Trim())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        static string? RemoveSpreadsheetRecipients(string? addresses, HashSet<string> spreadsheetEmails)
        {
            if (string.IsNullOrWhiteSpace(addresses)) return null;
            var safeAddresses = addresses
                .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(a => a.Trim())
                .Where(a =>
                {
                    var start = a.IndexOf('<');
                    var end = a.IndexOf('>');
                    var email = start >= 0 && end > start
                        ? a.Substring(start + 1, end - start - 1).Trim()
                        : a;
                    return !spreadsheetEmails.Contains(email);
                });
            var joined = string.Join(",", safeAddresses);
            return string.IsNullOrWhiteSpace(joined) ? null : joined;
        }

        var safeCc = RemoveSpreadsheetRecipients(cc, spreadsheetEmails);
        var safeBcc = RemoveSpreadsheetRecipients(bcc, spreadsheetEmails);

        Response.StatusCode = StatusCodes.Status200OK;
        Response.ContentType = "application/x-ndjson; charset=utf-8";
        Response.Headers.CacheControl = "no-cache";
        Response.Headers["X-Accel-Buffering"] = "no";
        await Response.StartAsync(HttpContext.RequestAborted);

        async Task WriteProgressAsync(object progress)
        {
            var line = JsonSerializer.Serialize(progress, JsonSerializerOptions.Web) + "\n";
            await Response.WriteAsync(line, HttpContext.RequestAborted);
            await Response.Body.FlushAsync(HttpContext.RequestAborted);
        }

        foreach (var recipient in recipients)
        {
            if (string.IsNullOrWhiteSpace(recipient.Email))
            {
                recipient.Status = "Failed";
                recipient.ErrorMessage = "Empty email address";
                status.FailedCount++;
                status.Results.Add(recipient);
                await WriteProgressAsync(new { type = "result", recipient });
                continue;
            }

            var html = _templateService.RenderTemplate(
                templateId, 
                profile, 
                recipient.Name, 
                recipient.Company);

            var subject = _templateService.RenderSubject(
                subjectTemplate, 
                profile, 
                recipient.Name, 
                recipient.Company);

            var sendResult = await _emailService.SendEmailAsync(
                recipient.Email,
                recipient.Name,
                subject,
                html,
                attachments,
                null,
                safeCc,
                safeBcc);

            if (sendResult.Success)
            {
                recipient.Status = "Sent";
                status.SentCount++;
            }
            else
            {
                recipient.Status = "Failed";
                recipient.ErrorMessage = sendResult.Message;
                status.FailedCount++;
            }

            status.Results.Add(recipient);
            await WriteProgressAsync(new { type = "result", recipient });

            // Small throttle to be courteous to SMTP servers
            await Task.Delay(300);
        }

        await WriteProgressAsync(new { type = "summary", summary = status });
        return new EmptyResult();
    }

    private static bool TryParseFutureSchedule(string value, out DateTimeOffset scheduledAtUtc)
    {
        return DateTimeOffset.TryParse(
                   value,
                   CultureInfo.InvariantCulture,
                   DateTimeStyles.AssumeUniversal,
                   out scheduledAtUtc) &&
               scheduledAtUtc > DateTimeOffset.UtcNow;
    }

    private static ScheduledEmailJobResponse ToScheduledEmailResponse(ScheduledEmailJob job) =>
        new()
        {
            Id = job.Id,
            ScheduledAtUtc = job.ScheduledAtUtc,
            CreatedAtUtc = job.CreatedAtUtc,
            Status = job.Status,
            SentCount = job.SentCount,
            FailedCount = job.FailedCount,
            Messages = job.Messages.Select(message => new ScheduledEmailMessageResponse
            {
                ToEmail = message.ToEmail,
                RecipientName = message.RecipientName,
                Subject = message.Subject,
                Status = message.Status,
                ErrorMessage = message.ErrorMessage
            }).ToList()
        };

    private async Task<List<ScheduledEmailAttachment>> SaveScheduledAttachmentsAsync(
        string jobId,
        IList<IFormFile>? files)
    {
        var savedAttachments = new List<ScheduledEmailAttachment>();
        if (files == null || files.Count == 0) return savedAttachments;

        var directory = _scheduledEmailStore.GetAttachmentDirectory(jobId);
        Directory.CreateDirectory(directory);

        try
        {
            foreach (var file in files.Where(file => file.Length > 0))
            {
                var storedPath = Path.Combine(directory, $"{Guid.NewGuid():N}.attachment");
                await using var stream = System.IO.File.Create(storedPath);
                await file.CopyToAsync(stream, HttpContext.RequestAborted);
                savedAttachments.Add(new ScheduledEmailAttachment
                {
                    StoredPath = storedPath,
                    FileName = Path.GetFileName(file.FileName),
                    ContentType = string.IsNullOrWhiteSpace(file.ContentType)
                        ? "application/octet-stream"
                        : file.ContentType
                });
            }
        }
        catch
        {
            if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
            throw;
        }

        return savedAttachments;
    }

    private static string? RemoveSpreadsheetRecipients(string? addresses, HashSet<string> spreadsheetEmails)
    {
        if (string.IsNullOrWhiteSpace(addresses)) return null;

        var safeAddresses = addresses
            .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(address => address.Trim())
            .Where(address =>
            {
                var start = address.IndexOf('<');
                var end = address.IndexOf('>');
                var email = start >= 0 && end > start
                    ? address.Substring(start + 1, end - start - 1).Trim()
                    : address;
                return !spreadsheetEmails.Contains(email);
            });

        var joined = string.Join(",", safeAddresses);
        return string.IsNullOrWhiteSpace(joined) ? null : joined;
    }
}
