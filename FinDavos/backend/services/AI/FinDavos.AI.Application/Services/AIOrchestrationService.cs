using System.Text.Json;
using FinDavos.AI.Application.DTOs;
using FinDavos.AI.Application.Interfaces;
using FinDavos.AI.Domain.Interfaces;
using FinDavos.AI.Domain.Models;

namespace FinDavos.AI.Application.Services;

public sealed class AIOrchestrationService(
    IOpenAIClientService openAI,
    IAuthorizedDataContextClient dataContextClient,
    IReadOnlySqlExecutor sqlExecutor,
    IAIConversationRepository conversationRepository) : IAIOrchestrationService
{
    public async Task<GeneratedReportDraftDto> GenerateReportAsync(
        GenerateReportRequestDto request,
        string userSubjectId,
        CancellationToken cancellationToken = default)
    {
        var schemas = await dataContextClient.GetAuthorizedSchemasAsync(cancellationToken);
        if (schemas.Count == 0)
        {
            return new GeneratedReportDraftDto(
                NeedsClarification: true,
                ClarificationQuestion: "No authorized hospital datasets were found. Please upload or request access to a dataset first.",
                SuggestedTitle: null,
                DatasetId: null,
                LayoutJson: null);
        }

        var schemaText = string.Join("\n", schemas.Select(s => $"- {s.Name} ({s.Id}): [{string.Join(", ", s.Columns)}]"));
        var systemPrompt = """
            You are a hospital reporting assistant. Use only the authorized hospital dataset schemas.
            Return strict JSON with keys: needsClarification (bool), clarificationQuestion (string|null),
            suggestedTitle (string), datasetId (guid), layoutJson (string containing {"widgets":[...]}).
            Do not make diagnoses or recommend treatment. A qualified clinician must review clinical content.
            """;

        var userPrompt = $"User request: {request.Prompt}\nPreferredDatasetId: {request.PreferredDatasetId}\nSchemas:\n{schemaText}";
        var (content, tokens) = await openAI.CompleteAsync(systemPrompt, userPrompt, cancellationToken);

        await SaveTurnAsync(userSubjectId, Guid.NewGuid(), request.Prompt, content, null, tokens, cancellationToken);

        try
        {
            using var doc = JsonDocument.Parse(content);
            var root = doc.RootElement;
            return new GeneratedReportDraftDto(
                root.TryGetProperty("needsClarification", out var nc) && nc.GetBoolean(),
                root.TryGetProperty("clarificationQuestion", out var cq) ? cq.GetString() : null,
                root.TryGetProperty("suggestedTitle", out var st) ? st.GetString() : "AI Generated Hospital Report",
                root.TryGetProperty("datasetId", out var ds) && Guid.TryParse(ds.GetString(), out var dsId) ? dsId : schemas[0].Id,
                root.TryGetProperty("layoutJson", out var lj) ? lj.GetString() : "{\"widgets\":[{\"type\":\"table\",\"title\":\"Summary\"}]}");
        }
        catch
        {
            return new GeneratedReportDraftDto(
                false,
                null,
                "AI Generated Hospital Report",
                request.PreferredDatasetId ?? schemas[0].Id,
                "{\"widgets\":[{\"type\":\"table\",\"title\":\"Hospital Data\"}]}");
        }
    }

    public async Task<GenerateSqlResponseDto> GenerateAndExecuteSqlAsync(
        GenerateSqlRequestDto request,
        string userSubjectId,
        CancellationToken cancellationToken = default)
    {
        var schemas = await dataContextClient.GetAuthorizedSchemasAsync(cancellationToken);
        var schemaText = string.Join("\n", schemas.Select(s => $"- {s.Name}: [{string.Join(", ", s.Columns)}]"));

        var systemPrompt = """
            Generate a single read-only T-SQL SELECT query for authorized hospital datasets in Microsoft SQL Server.
            Never use INSERT, UPDATE, DELETE, DROP, ALTER, EXEC, comments, or semicolons.
            Do not provide diagnoses or treatment recommendations.
            Return ONLY the SQL query text.
            """;

        var (generatedSql, tokens) = await openAI.CompleteAsync(
            systemPrompt,
            $"Question: {request.Question}\nAuthorized schemas:\n{schemaText}",
            cancellationToken);

        var cleanSql = generatedSql.Replace("```sql", "", StringComparison.OrdinalIgnoreCase)
                                   .Replace("```", "")
                                   .Trim();

        var (isValid, error) = SqlSafetyValidator.ValidateReadOnlySql(cleanSql);
        if (!isValid)
        {
            throw new UnauthorizedAccessException($"Generated SQL blocked by read-only guardrail: {error}");
        }

        IReadOnlyList<string> columns = [];
        IReadOnlyList<Dictionary<string, object?>> rows = [];
        if (request.Execute)
        {
            (columns, rows) = await sqlExecutor.ExecuteReadOnlyAsync(cleanSql, cancellationToken);
        }

        await SaveTurnAsync(userSubjectId, Guid.NewGuid(), request.Question, $"Executed SQL ({rows.Count} rows)", cleanSql, tokens, cancellationToken);
        return new GenerateSqlResponseDto(cleanSql, true, columns, rows);
    }

    public async Task<ReportAnalysisResponseDto> AnalyzeReportAsync(
        AnalyzeReportRequestDto request,
        string userSubjectId,
        CancellationToken cancellationToken = default)
    {
        var sampleRows = JsonSerializer.Serialize(request.Rows.Take(50));
        var systemPrompt = """
            Analyze the hospital operational or clinical report data and return strict JSON with keys:
            executiveSummary (string), keyTrends (string[]), actionableObservations (string[]).
            Use only the supplied data. Do not infer diagnoses or recommend treatment; clinical content must be
            reviewed by a qualified clinician.
            """;

        var (content, tokens) = await openAI.CompleteAsync(
            systemPrompt,
            $"Report: {request.ReportTitle}\nColumns: {string.Join(", ", request.Columns)}\nData: {sampleRows}",
            cancellationToken);

        await SaveTurnAsync(userSubjectId, Guid.NewGuid(), $"Analyze: {request.ReportTitle}", content, null, tokens, cancellationToken);

        try
        {
            using var doc = JsonDocument.Parse(content);
            var root = doc.RootElement;
            var summary = root.TryGetProperty("executiveSummary", out var es) ? es.GetString() ?? content : content;
            var trends = root.TryGetProperty("keyTrends", out var kt)
                ? kt.EnumerateArray().Select(x => x.GetString() ?? string.Empty).Where(s => !string.IsNullOrWhiteSpace(s)).ToList()
                : [];
            var obs = root.TryGetProperty("actionableObservations", out var ao)
                ? ao.EnumerateArray().Select(x => x.GetString() ?? string.Empty).Where(s => !string.IsNullOrWhiteSpace(s)).ToList()
                : [];

            return new ReportAnalysisResponseDto(summary, trends, obs);
        }
        catch
        {
            return new ReportAnalysisResponseDto(content, [], []);
        }
    }

    public async Task<ChatResponseDto> ChatAsync(
        ChatRequestDto request,
        string userSubjectId,
        CancellationToken cancellationToken = default)
    {
        var sessionId = request.SessionId ?? Guid.NewGuid();
        var history = await conversationRepository.GetSessionHistoryAsync(userSubjectId, sessionId, 10, cancellationToken);
        var schemas = await dataContextClient.GetAuthorizedSchemasAsync(cancellationToken);

        var schemaText = string.Join("\n", schemas.Select(s => $"- {s.Name}: [{string.Join(", ", s.Columns)}]"));
        var historyText = string.Join("\n", history.Select(h => $"User: {h.Prompt}\nAssistant: {h.Response}"));

        var systemPrompt = """
            You are AarogyaCare's hospital operations and clinical data assistant, not a medical professional.
            Answer strictly using the user's authorized dataset schemas and conversation context.
            If data is unavailable, state what is missing rather than fabricating numbers.
            Do not diagnose or recommend treatment. Direct patient-specific clinical questions to a qualified clinician.
            """;

        var userPrompt = $"Authorized Datasets:\n{schemaText}\n\nRecent History:\n{historyText}\n\nQuestion: {request.Message}";
        var (reply, tokens) = await openAI.CompleteAsync(systemPrompt, userPrompt, cancellationToken);

        await SaveTurnAsync(userSubjectId, sessionId, request.Message, reply, null, tokens, cancellationToken);
        return new ChatResponseDto(sessionId, reply, null);
    }

    private async Task SaveTurnAsync(
        string userSubjectId,
        Guid sessionId,
        string prompt,
        string response,
        string? generatedSql,
        int tokensUsed,
        CancellationToken cancellationToken)
    {
        await conversationRepository.AddAsync(new AIConversationHistory
        {
            UserSubjectId = userSubjectId,
            SessionId = sessionId,
            Role = "Assistant",
            Prompt = prompt,
            Response = response,
            GeneratedSql = generatedSql,
            TokensUsed = tokensUsed
        }, cancellationToken);
        await conversationRepository.SaveChangesAsync(cancellationToken);
    }
}
