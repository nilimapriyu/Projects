namespace EmailAutomation.Api.Models;

public class EmailTemplate
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Style { get; set; } = string.Empty; // "simple", "modern", "blackwhite"
    public string DefaultSubject { get; set; } = "Application for Full Stack .NET Developer - Nilima Patil";
    public string HtmlBody { get; set; } = string.Empty;
}

public class SingleSendRequest
{
    public string ToEmail { get; set; } = string.Empty;
    public string? RecipientName { get; set; }
    public string? RecipientCompany { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string TemplateId { get; set; } = "modern";
    public CandidateProfile Profile { get; set; } = new();
}

public class SendResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? MessageId { get; set; }
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
}

public class ExcelRecipient
{
    public string Email { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Status { get; set; } = "Pending";
    public string? ErrorMessage { get; set; }
}

public class BulkSendStatus
{
    public int TotalRecipients { get; set; }
    public int SentCount { get; set; }
    public int FailedCount { get; set; }
    public List<ExcelRecipient> Results { get; set; } = new();
}
