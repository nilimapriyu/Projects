using FinDavos.AI.Application.DTOs;

namespace FinDavos.AI.Application.Interfaces;

public interface IOpenAIClientService
{
    Task<(string Content, int TokensUsed)> CompleteAsync(
        string systemPrompt,
        string userPrompt,
        CancellationToken cancellationToken = default);
}

public interface IAuthorizedDataContextClient
{
    Task<IReadOnlyList<AuthorizedDatasetSchemaDto>> GetAuthorizedSchemasAsync(CancellationToken cancellationToken = default);
}

public interface IReadOnlySqlExecutor
{
    Task<(IReadOnlyList<string> Columns, IReadOnlyList<Dictionary<string, object?>> Rows)> ExecuteReadOnlyAsync(
        string validatedSql,
        CancellationToken cancellationToken = default);
}

public interface IAIOrchestrationService
{
    Task<GeneratedReportDraftDto> GenerateReportAsync(GenerateReportRequestDto request, string userSubjectId, CancellationToken cancellationToken = default);
    Task<GenerateSqlResponseDto> GenerateAndExecuteSqlAsync(GenerateSqlRequestDto request, string userSubjectId, CancellationToken cancellationToken = default);
    Task<ReportAnalysisResponseDto> AnalyzeReportAsync(AnalyzeReportRequestDto request, string userSubjectId, CancellationToken cancellationToken = default);
    Task<ChatResponseDto> ChatAsync(ChatRequestDto request, string userSubjectId, CancellationToken cancellationToken = default);
}
