using RecruitmentCrm.Domain.Enums;

namespace RecruitmentCrm.Application.DTOs;

public record LoginRequest(string Email, string Password);
public record LoginResponse(
    string Token, 
    Guid UserId, 
    string FullName, 
    string Email, 
    UserRole Role, 
    Guid OrganizationId, 
    string OrganizationName,
    Guid? ClientId = null,
    Guid? CandidateId = null
);

public record ClientDto(
    Guid Id,
    string Name,
    string Code,
    string Industry,
    string CountryCode,
    string City,
    string BillingAddress,
    decimal DefaultFeePercentage,
    int DefaultPaymentTermsDays,
    int ReplacementGuaranteeDays,
    int ActiveJobsCount
);

public record CreateClientRequest(
    string Name,
    string Code,
    string Industry,
    string CountryCode,
    string City,
    string BillingAddress,
    decimal DefaultFeePercentage,
    int DefaultPaymentTermsDays,
    int ReplacementGuaranteeDays
);

public record JobSkillDto(
    Guid SkillId,
    string SkillName,
    bool IsMustHave,
    decimal MinYearsRequired
);

public record JobDto(
    Guid Id,
    Guid ClientId,
    string ClientName,
    string Title,
    string Description,
    string Department,
    decimal MinExperienceYears,
    decimal MaxExperienceYears,
    int OpeningsCount,
    int FilledCount,
    int RemainingOpenings,
    int RejectionCount,
    bool RequiresRequirementReview,
    string LocationCity,
    string LocationCountry,
    bool IsRemote,
    int TargetNoticePeriodDays,
    string CurrencyCode,
    decimal MinBudget,
    decimal MaxBudget,
    decimal MinBudgetNormalized,
    decimal MaxBudgetNormalized,
    JobStatus Status,
    List<JobSkillDto> Skills,
    int TotalApplicationsCount
);

public record CreateJobRequest(
    Guid ClientId,
    string Title,
    string Description,
    string Department,
    decimal MinExperienceYears,
    decimal MaxExperienceYears,
    int OpeningsCount,
    string LocationCity,
    string LocationCountry,
    bool IsRemote,
    int TargetNoticePeriodDays,
    string CurrencyCode,
    decimal MinBudget,
    decimal MaxBudget,
    List<JobSkillDto> Skills
);

public record CandidateDto(
    Guid Id,
    string FullName,
    string Email,
    string PhoneE164,
    decimal TotalExperienceYears,
    string CurrentLocationCity,
    string CurrentLocationCountry,
    bool WillingToRelocate,
    string CurrentCurrencyCode,
    decimal CurrentSalary,
    string ExpectedCurrencyCode,
    decimal ExpectedSalary,
    decimal ExpectedSalaryNormalized,
    int NoticePeriodDays,
    string Nationality,
    VisaStatus VisaStatus,
    bool RequiresVisaSponsorship,
    string? CurrentCompany,
    string? CurrentDesignation,
    string Source,
    List<string> Skills
);

public record CandidateMatchResultDto(
    Guid CandidateId,
    string CandidateName,
    string Email,
    string PhoneE164,
    decimal ExperienceYears,
    string LocationCity,
    int NoticePeriodDays,
    decimal ExpectedSalary,
    string CurrencyCode,
    decimal TotalScore, // e.g. 95, 90, 75
    decimal MustHaveSkillsScore, // max 50
    decimal ExperienceScore, // max 20
    decimal LocationScore, // max 10
    decimal NoticePeriodScore, // max 10
    decimal SalaryFitScore, // max 10
    bool IsKnockedOut,
    string? KnockoutReason,
    string ExplainabilitySummary,
    List<string> MatchedSkills,
    List<string> MissingMustHaveSkills
);

public record ApplicationDto(
    Guid Id,
    Guid JobId,
    string JobTitle,
    string ClientName,
    Guid CandidateId,
    string CandidateName,
    string CandidateEmail,
    decimal CandidateExperience,
    RecruitmentStage CurrentStage,
    ApplicationStatus Status,
    string? RejectionReason,
    decimal MatchScore,
    bool ConsentGranted,
    DateTime? ConsentGrantedAtUtc,
    bool? TelephonicScreeningPassed,
    SlaStatus SlaStatus,
    int ProfileViewCount,
    DateTime CreatedAtUtc
);

public record CreateApplicationRequest(
    Guid JobId,
    Guid CandidateId,
    RecruitmentStage InitialStage = RecruitmentStage.MatchingShortlist
);

public record UpdateApplicationStageRequest(
    RecruitmentStage NewStage,
    ApplicationStatus NewStatus,
    string? Comments,
    string? RejectionReason
);

public record ActivityDto(
    Guid Id,
    string EntityType,
    Guid EntityId,
    ActivityType ActivityType,
    string Title,
    string Description,
    string? CreatedByName,
    DateTime CreatedAtUtc
);

public record CreateActivityRequest(
    string EntityType,
    Guid EntityId,
    ActivityType ActivityType,
    string Title,
    string Description
);

public record DashboardSummaryDto(
    int TotalOpenJobs,
    int TotalCandidates,
    int TotalActiveApplications,
    int PendingFollowUpsCount,
    decimal TotalPlacementsRevenueNormalized,
    Dictionary<string, int> StageBreakdown,
    List<ActivityDto> RecentActivities
);

public record CopilotQueryRequest(string Query, Guid? ContextJobId = null);
public record CopilotQueryResponse(
    string Answer,
    string Intent,
    List<CandidateMatchResultDto>? Candidates = null,
    string? DraftedText = null
);

public record ResumeParseResultDto(
    Guid ParseJobId,
    string Status,
    decimal OverallConfidenceScore,
    bool RequiresHumanReview,
    bool PromptInjectionDetected,
    string? SanitizedWarning,
    CandidateDto? ParsedCandidate,
    string? RawExtractedText = null
);

// ==========================================
// Phase 1: Offers, Placements & 90-Day Guarantee DTOs
// ==========================================

public record OfferDto(
    Guid Id,
    Guid ApplicationId,
    decimal OfferedCtc,
    string CurrencyCode,
    decimal OfferedCtcNormalized,
    DateTime JoiningDateUtc,
    int RevisionNumber,
    int MaxRevisionLimit,
    OfferStatus Status,
    bool RequiresAdminApproval,
    bool IsAdminApproved,
    Guid? AdminApprovedByUserId,
    DateTime? AdminApprovalDateUtc,
    string? AdminRejectionReason,
    string? Notes,
    DateTime CreatedAtUtc
);

public record CreateOfferRequest(
    Guid ApplicationId,
    decimal OfferedCtc,
    string CurrencyCode,
    DateTime JoiningDateUtc,
    string? Notes
);

public record CounterOfferRequest(
    decimal ProposedCtc,
    string? Notes
);

public record AdminOfferDecisionRequest(
    bool Approved,
    string? RejectionReason = null
);

public record GrantConsentRequest(
    string? Channel = "Portal",
    string? IpAddress = "127.0.0.1"
);

public record TelephonicScreeningRequest(
    bool Passed,
    string Notes
);

public record MaskedProfileDto(
    Guid ApplicationId,
    Guid CandidateId,
    string MaskedName,
    string MaskedCompany,
    decimal TotalExperienceYears,
    string CurrentLocationCity,
    string CurrentLocationCountry,
    decimal ExpectedSalary,
    string CurrencyCode,
    int NoticePeriodDays,
    List<string> Skills,
    decimal MatchScore,
    string WatermarkText,
    string WatermarkToken,
    int TotalViewsCount,
    string PlatformMeetingNotice
);

public record BgvResultRequest(
    BgvStatus Status,
    string? Notes = null
);

public record ClientBgvDecisionRequest(
    bool AcceptAndProceed,
    string? Notes = null
);

public record PlacementDto(
    Guid Id,
    Guid ApplicationId,
    Guid OfferId,
    DateTime ActualJoiningDateUtc,
    BgvStatus BgvStatus,
    DateTime GuaranteeExpiryDateUtc,
    GuaranteeStatus GuaranteeStatus,
    decimal InvoicedAmount,
    decimal CommissionAmount,
    InvoiceStatus InvoiceStatus,
    bool IsActiveEmployee,
    DateTime? CandidateLeftDateUtc,
    string? CandidateExitReason,
    Guid? ReplacementJobId,
    DateTime CreatedAtUtc
);

public record CreatePlacementRequest(
    Guid ApplicationId,
    Guid OfferId,
    DateTime ActualJoiningDateUtc,
    decimal InvoicedAmount,
    decimal CommissionAmount
);

public record LogCandidateExitRequest(
    DateTime ExitDateUtc,
    string ExitReason,
    GuaranteeClaimType ClaimType,
    decimal? CreditNoteAmount,
    string? ResolutionNotes
);

public record GuaranteeClaimDto(
    Guid Id,
    Guid PlacementId,
    GuaranteeClaimType ClaimType,
    string ClaimStatus,
    DateTime OriginalJoiningDateUtc,
    DateTime ExitDateUtc,
    int DaysEmployed,
    decimal? CreditNoteAmount,
    Guid? ReplacementJobId,
    string? ResolutionNotes,
    DateTime CreatedAtUtc
);


