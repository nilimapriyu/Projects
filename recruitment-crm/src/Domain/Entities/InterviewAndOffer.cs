using RecruitmentCrm.Domain.Common;
using RecruitmentCrm.Domain.Enums;

namespace RecruitmentCrm.Domain.Entities;

public class Interview : BaseTenantEntity
{
    public Guid ApplicationId { get; set; }
    public int RoundNumber { get; set; } = 1;
    public string RoundName { get; set; } = "Technical Round 1";
    public DateTime ScheduledAtUtc { get; set; }
    public int DurationMinutes { get; set; } = 45;

    public string InterviewerName { get; set; } = string.Empty;
    public string InterviewerEmail { get; set; } = string.Empty;
    public string MagicLinkToken { get; set; } = Guid.NewGuid().ToString("N");
    public string MeetingUrl { get; set; } = string.Empty;

    public InterviewRoundStatus Status { get; set; } = InterviewRoundStatus.Scheduled;
    public int? Rating { get; set; } // 1 to 5
    public string? FeedbackNotes { get; set; }

    public Application? Application { get; set; }
}

public class Offer : BaseTenantEntity
{
    public Guid ApplicationId { get; set; }
    public decimal OfferedCtc { get; set; }
    public string CurrencyCode { get; set; } = "USD";
    public decimal OfferedCtcNormalized { get; set; }
    public DateTime JoiningDateUtc { get; set; }
    
    // Negotiation Loop Limits (Max 3 Revisions)
    public int RevisionNumber { get; set; } = 1;
    public int MaxRevisionLimit { get; set; } = 3;
    
    // Phase 2: Agency Admin Approval Workflow before offer dispatch
    public bool RequiresAdminApproval { get; set; } = true;
    public bool IsAdminApproved { get; set; } = false;
    public Guid? AdminApprovedByUserId { get; set; }
    public DateTime? AdminApprovalDateUtc { get; set; }
    public string? AdminRejectionReason { get; set; }

    public OfferStatus Status { get; set; } = OfferStatus.PendingAdminApproval;
    public string? Notes { get; set; }

    public Application? Application { get; set; }
}

public class Placement : BaseTenantEntity
{
    public Guid ApplicationId { get; set; }
    public Guid OfferId { get; set; }
    public DateTime ActualJoiningDateUtc { get; set; }
    public BgvStatus BgvStatus { get; set; } = BgvStatus.InProgress;
    
    // 90-Day Guarantee Tracker
    public DateTime GuaranteeExpiryDateUtc { get; set; }
    public GuaranteeStatus GuaranteeStatus { get; set; } = GuaranteeStatus.UnderGuarantee;
    
    // Invoicing & Commission
    public decimal InvoicedAmount { get; set; }
    public decimal CommissionAmount { get; set; }
    public InvoiceStatus InvoiceStatus { get; set; } = InvoiceStatus.Pending;
    public DateTime? InvoiceDueDateUtc { get; set; }

    // Early Exit Tracking (<= 90 days)
    public bool IsActiveEmployee { get; set; } = true;
    public DateTime? CandidateLeftDateUtc { get; set; }
    public string? CandidateExitReason { get; set; }
    public Guid? ReplacementJobId { get; set; }

    public Application? Application { get; set; }
    public Offer? Offer { get; set; }
    public ICollection<GuaranteeClaim> GuaranteeClaims { get; set; } = new List<GuaranteeClaim>();
}

public class GuaranteeClaim : BaseTenantEntity
{
    public Guid PlacementId { get; set; }
    public GuaranteeClaimType ClaimType { get; set; } = GuaranteeClaimType.Replacement;
    public string ClaimStatus { get; set; } = "Initiated"; // Initiated, InProgress, Resolved, CreditIssued
    public DateTime OriginalJoiningDateUtc { get; set; }
    public DateTime ExitDateUtc { get; set; }
    public int DaysEmployed { get; set; }
    public decimal? CreditNoteAmount { get; set; }
    public Guid? ReplacementJobId { get; set; }
    public Guid? ReplacementApplicationId { get; set; }
    public string? ResolutionNotes { get; set; }

    public Placement? Placement { get; set; }
}

