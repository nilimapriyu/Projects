namespace RecruitmentCrm.Application.DTOs;

public record ResumeEnhancementRequest(
    Guid? CandidateId,
    Guid? TargetJobId,
    string? FullName,
    string? CurrentDesignation,
    decimal? ExperienceYears,
    string? LocationCity,
    string? Email,
    string? Phone,
    List<string>? CurrentSkills,
    string? RawResumeText
);

public record QuantifiedBulletPoint(
    string Category,
    string OriginalDraft,
    string EnhancedWithMetrics,
    string MetricImpact
);

public record WorkExperienceSection(
    string Company,
    string Role,
    string Duration,
    string ProjectName,
    List<string> EnhancedBulletPoints
);

public record ResumeEnhancementResultDto(
    Guid CandidateId,
    string FullName,
    int OriginalAtsScore,
    int EnhancedAtsScore,
    int ScoreImprovementPercent,
    string EnhancedExecutiveSummary,
    List<QuantifiedBulletPoint> QuantifiedBulletPoints,
    Dictionary<string, List<string>> CategorizedCompetencies,
    List<WorkExperienceSection> WorkExperience,
    string Education,
    List<string> InjectedAtsKeywords,
    string RecruiterClientPitch,
    string FormattedAtsResumeMarkdown,
    string? Email = null,
    string? Phone = null,
    string? LocationCity = null,
    string? RoleTitle = null
);
