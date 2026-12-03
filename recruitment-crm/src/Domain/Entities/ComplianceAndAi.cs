using RecruitmentCrm.Domain.Common;

namespace RecruitmentCrm.Domain.Entities;

public class ResumeParseRun : BaseTenantEntity
{
    public Guid? CandidateId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string StorageBlobUrl { get; set; } = string.Empty;
    public string Status { get; set; } = "Completed"; // Queued, Processing, Completed, Failed
    public string ExtractedJson { get; set; } = string.Empty;
    public decimal OverallConfidenceScore { get; set; } = 92.5m;
    public bool RequiresHumanReview { get; set; } = false; // Flagged if confidence < 80%
    public bool PromptInjectionDetected { get; set; } = false;
}

public class MatchScore : BaseTenantEntity
{
    public Guid JobId { get; set; }
    public Guid CandidateId { get; set; }

    public decimal TotalScore { get; set; } // Max 100
    public decimal MustHaveSkillsScore { get; set; } // Max 50
    public decimal ExperienceScore { get; set; } // Max 20
    public decimal LocationScore { get; set; } // Max 10
    public decimal NoticePeriodScore { get; set; } // Max 10
    public decimal SalaryFitScore { get; set; } // Max 10

    public bool IsKnockedOut { get; set; } = false;
    public string? KnockoutReason { get; set; }
    public string ExplainabilitySummary { get; set; } = string.Empty;

    public Job? Job { get; set; }
    public Candidate? Candidate { get; set; }
}

public class ConsentRecord : BaseTenantEntity
{
    public Guid CandidateId { get; set; }
    public string ConsentType { get; set; } = "CandidateDataProcessing";
    public DateTime GrantedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? RevokedAtUtc { get; set; }
    public string IpAddress { get; set; } = "127.0.0.1";

    public Candidate? Candidate { get; set; }
}

public class AuditLog : BaseTenantEntity
{
    public Guid? UserId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public string UserIpAddress { get; set; } = "127.0.0.1";

    public User? User { get; set; }
}

public class ProfileViewLog : BaseTenantEntity
{
    public Guid ApplicationId { get; set; }
    public Guid CandidateId { get; set; }
    public Guid ViewedByUserId { get; set; }
    public string ViewerRole { get; set; } = string.Empty;
    public DateTime ViewedAtUtc { get; set; } = DateTime.UtcNow;
    public string ViewerIpAddress { get; set; } = "127.0.0.1";
    public string WatermarkToken { get; set; } = string.Empty;

    public Application? Application { get; set; }
    public Candidate? Candidate { get; set; }
    public User? ViewedByUser { get; set; }
}

