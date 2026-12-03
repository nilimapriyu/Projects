using RecruitmentCrm.Domain.Common;
using RecruitmentCrm.Domain.Enums;

namespace RecruitmentCrm.Domain.Entities;

/// <summary>
/// Application = Lifecycle entity. Not just a join table.
/// Tracks stage progression, status, rejection reasons, match score, and stage history.
/// </summary>
public class Application : BaseTenantEntity
{
    public Guid JobId { get; set; }
    public Guid CandidateId { get; set; }

    public RecruitmentStage CurrentStage { get; set; } = RecruitmentStage.MatchingShortlist;
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Shortlisted;

    public string? RejectionReason { get; set; }
    public Guid? OwnerRecruiterId { get; set; }
    public decimal MatchScore { get; set; }

    // Phase 2: Candidate DPDP Consent
    public bool ConsentGranted { get; set; } = false;
    public DateTime? ConsentGrantedAtUtc { get; set; }
    public string? ConsentIpAddress { get; set; }
    public string? ConsentChannel { get; set; }

    // Phase 2: Telephonic Screening
    public bool? TelephonicScreeningPassed { get; set; }
    public string? TelephonicScreeningNotes { get; set; }
    public DateTime? TelephonicScreenedAtUtc { get; set; }

    // Phase 2: SLA Monitoring & Profile View Tracking
    public DateTime? ClientSubmissionDateUtc { get; set; }
    public DateTime? LastClientActivityDateUtc { get; set; }
    public SlaStatus SlaStatus { get; set; } = SlaStatus.OnTrack;
    public int ProfileViewCount { get; set; } = 0;

    // Navigation
    public Job? Job { get; set; }
    public Candidate? Candidate { get; set; }
    public User? OwnerRecruiter { get; set; }

    public ICollection<ApplicationStageHistory> StageHistories { get; set; } = new List<ApplicationStageHistory>();
    public ICollection<Interview> Interviews { get; set; } = new List<Interview>();
    public ICollection<Offer> Offers { get; set; } = new List<Offer>();
    public ICollection<Placement> Placements { get; set; } = new List<Placement>();
    public ICollection<ProfileViewLog> ProfileViewLogs { get; set; } = new List<ProfileViewLog>();
}

public class ApplicationStageHistory : BaseTenantEntity
{
    public Guid ApplicationId { get; set; }
    public RecruitmentStage FromStage { get; set; }
    public RecruitmentStage ToStage { get; set; }
    public Guid? ChangedByUserId { get; set; }
    public string Comments { get; set; } = string.Empty;

    public Application? Application { get; set; }
    public User? ChangedByUser { get; set; }
}
