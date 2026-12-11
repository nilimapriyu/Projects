namespace FinDavos.AI.Application.DTOs;

public record GenerateReportRequestDto(string Prompt, Guid? PreferredDatasetId = null);

public record GeneratedReportDraftDto(
    bool NeedsClarification,
    string? ClarificationQuestion,
    string? SuggestedTitle,
    Guid? DatasetId,
    string? LayoutJson,
    string Disclaimer = "AI-generated configuration — review and approve before saving.");

public record GenerateSqlRequestDto(string Question, bool Execute = true);

public record GenerateSqlResponseDto(
    string GeneratedSql,
    bool IsValidatedReadOnly,
    IReadOnlyList<string> Columns,
    IReadOnlyList<Dictionary<string, object?>> Rows,
    string Disclaimer = "AI-generated SQL executed in read-only mode.");

public record AnalyzeReportRequestDto(
    string ReportTitle,
    IReadOnlyList<string> Columns,
    IReadOnlyList<Dictionary<string, object?>> Rows);

public record ReportAnalysisResponseDto(
    string ExecutiveSummary,
    IReadOnlyList<string> KeyTrends,
    IReadOnlyList<string> ActionableObservations,
    string Disclaimer = "AI-generated hospital insights; verify against authoritative records. Clinical content requires clinician review.");

public record ChatRequestDto(string Message, Guid? SessionId = null);

public record ChatResponseDto(
    Guid SessionId,
    string Reply,
    string? GeneratedSql,
    string Disclaimer = "AI-generated response grounded only in authorized datasets; not a diagnosis or treatment recommendation. Patient-specific clinical content requires clinician review.");

public record AuthorizedDatasetSchemaDto(
    Guid Id,
    string Name,
    IReadOnlyList<string> Columns);
