using EmailAutomation.Api.Models;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace EmailAutomation.Api.Services;

public interface IEmailService
{
    Task<SmtpTestResponse> TestConnectionAsync(SmtpSettings? settingsOverride = null);
    Task<SendResponse> SendEmailAsync(
        string toEmail,
        string? toName,
        string subject,
        string htmlBody,
        IList<IFormFile>? attachments = null,
        SmtpSettings? settingsOverride = null,
        string? cc = null,
        string? bcc = null);
}

public class EmailService : IEmailService
{
    private readonly ISettingsService _settingsService;
    private readonly ILogger<EmailService> _logger;

    public EmailService(ISettingsService settingsService, ILogger<EmailService> logger)
    {
        _settingsService = settingsService;
        _logger = logger;
    }

    public async Task<SmtpTestResponse> TestConnectionAsync(SmtpSettings? settingsOverride = null)
    {
        var settings = settingsOverride ?? _settingsService.GetSettings();

        if (string.IsNullOrWhiteSpace(settings.Host))
            return new SmtpTestResponse { Success = false, Message = "SMTP Host is required." };

        if (string.IsNullOrWhiteSpace(settings.SenderEmail))
            return new SmtpTestResponse { Success = false, Message = "Sender Email is required." };

        try
        {
            using var client = new SmtpClient();
            client.ServerCertificateValidationCallback = (s, c, h, e) => true;

            var secureSocketOptions = settings.Port == 465 
                ? SecureSocketOptions.SslOnConnect 
                : (settings.EnableSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.Auto);

            await client.ConnectAsync(settings.Host, settings.Port, secureSocketOptions);

            if (!string.IsNullOrWhiteSpace(settings.Password))
            {
                await client.AuthenticateAsync(settings.SenderEmail, settings.Password);
            }

            await client.DisconnectAsync(true);

            return new SmtpTestResponse
            {
                Success = true,
                Message = $"Successfully connected and authenticated with {settings.Host}:{settings.Port} as {settings.SenderEmail}!"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to connect to SMTP server");
            return new SmtpTestResponse
            {
                Success = false,
                Message = $"Connection failed: {ex.Message}"
            };
        }
    }

    public async Task<SendResponse> SendEmailAsync(
        string toEmail,
        string? toName,
        string subject,
        string htmlBody,
        IList<IFormFile>? attachments = null,
        SmtpSettings? settingsOverride = null,
        string? cc = null,
        string? bcc = null)
    {
        var settings = settingsOverride ?? _settingsService.GetSettings();

        if (string.IsNullOrWhiteSpace(toEmail))
        {
            return new SendResponse { Success = false, Message = "Recipient Email is required." };
        }

        try
        {
            var message = new MimeMessage();
            var senderDisplay = string.IsNullOrWhiteSpace(settings.SenderName) ? settings.SenderEmail : settings.SenderName;
            message.From.Add(new MailboxAddress(senderDisplay, settings.SenderEmail));
            
            var recipientDisplay = string.IsNullOrWhiteSpace(toName) ? toEmail : toName;
            message.To.Add(new MailboxAddress(recipientDisplay, toEmail));

            // Add CC recipients if provided
            if (!string.IsNullOrWhiteSpace(cc))
            {
                foreach (var addr in cc.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    var trimmed = addr.Trim();
                    if (!string.IsNullOrWhiteSpace(trimmed) && trimmed.Contains('@'))
                        message.Cc.Add(MailboxAddress.Parse(trimmed));
                }
            }

            // Add BCC recipients if provided
            if (!string.IsNullOrWhiteSpace(bcc))
            {
                foreach (var addr in bcc.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    var trimmed = addr.Trim();
                    if (!string.IsNullOrWhiteSpace(trimmed) && trimmed.Contains('@'))
                        message.Bcc.Add(MailboxAddress.Parse(trimmed));
                }
            }

            message.Subject = subject;

            var builder = new BodyBuilder
            {
                HtmlBody = htmlBody
            };

            // Add attachments if any
            if (attachments != null && attachments.Count > 0)
            {
                foreach (var file in attachments)
                {
                    if (file.Length > 0)
                    {
                        using var ms = new MemoryStream();
                        await file.CopyToAsync(ms);
                        builder.Attachments.Add(file.FileName, ms.ToArray(), ContentType.Parse(file.ContentType ?? "application/octet-stream"));
                    }
                }
            }

            message.Body = builder.ToMessageBody();

            using var client = new SmtpClient();
            client.ServerCertificateValidationCallback = (s, c, h, e) => true;

            var secureSocketOptions = settings.Port == 465 
                ? SecureSocketOptions.SslOnConnect 
                : (settings.EnableSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.Auto);

            await client.ConnectAsync(settings.Host, settings.Port, secureSocketOptions);

            if (!string.IsNullOrWhiteSpace(settings.Password))
            {
                await client.AuthenticateAsync(settings.SenderEmail, settings.Password);
            }

            var result = await client.SendAsync(message);
            await client.DisconnectAsync(true);

            return new SendResponse
            {
                Success = true,
                Message = $"Email successfully sent to {toEmail}.",
                MessageId = message.MessageId,
                SentAt = DateTime.UtcNow
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email to {ToEmail}", toEmail);
            return new SendResponse
            {
                Success = false,
                Message = $"Error sending to {toEmail}: {ex.Message}",
                SentAt = DateTime.UtcNow
            };
        }
    }
}
