using FinDavos.AI.Application.DTOs;
using FinDavos.AI.Application.Interfaces;
using FinDavos.AI.Application.Services;
using FinDavos.AI.Infrastructure.Persistence;
using FinDavos.AI.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace FinDavos.AI.Tests;

public class AIOrchestrationTests : IDisposable
{
    private readonly AIDbContext _db;
    private readonly AIConversationRepository _repo;

    public AIOrchestrationTests()
    {
        var options = new DbContextOptionsBuilder<AIDbContext>()
            .UseInMemoryDatabase($"AITestDb_{Guid.NewGuid()}")
            .Options;
        _db = new AIDbContext(options);
        _db.Database.EnsureCreated();
        _repo = new AIConversationRepository(_db);
    }

    private sealed class StubOpenAI(string fixedResponse) : IOpenAIClientService
    {
        public string LastSystemPrompt { get; private set; } = string.Empty;

        public Task<(string Content, int TokensUsed)> CompleteAsync(string systemPrompt, string userPrompt, CancellationToken cancellationToken = default)
        {
            LastSystemPrompt = systemPrompt;
            return Task.FromResult((fixedResponse, 42));
        }
    }

    private sealed class StubDataContext : IAuthorizedDataContextClient
    {
        public Task<IReadOnlyList<AuthorizedDatasetSchemaDto>> GetAuthorizedSchemasAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<AuthorizedDatasetSchemaDto>>(
                [new AuthorizedDatasetSchemaDto(Guid.NewGuid(), "MonthlyRevenue", ["Region", "Month", "Revenue"])]);
    }

    private sealed class StubSqlExecutor : IReadOnlySqlExecutor
    {
        public Task<(IReadOnlyList<string> Columns, IReadOnlyList<Dictionary<string, object?>> Rows)> ExecuteReadOnlyAsync(
            string validatedSql,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<(IReadOnlyList<string>, IReadOnlyList<Dictionary<string, object?>>)>(
                (["Region", "Total"], [new() { ["Region"] = "North", ["Total"] = 50000m }]));
    }

    [Theory]
    [InlineData("SELECT TOP 10 Company, Revenue FROM dbo.Companies ORDER BY Revenue DESC")]
    [InlineData("WITH CTE AS (SELECT Region, Revenue FROM dbo.Sales) SELECT Region, SUM(Revenue) FROM CTE GROUP BY Region")]
    public void SqlSafetyValidator_AllowsReadOnlySelectQueries(string sql)
    {
        var (isValid, error) = SqlSafetyValidator.ValidateReadOnlySql(sql);
        Assert.True(isValid, error);
    }

    [Theory]
    [InlineData("DROP TABLE Users")]
    [InlineData("DELETE FROM Reports WHERE 1=1")]
    [InlineData("SELECT * FROM Sales; DROP TABLE Sales")]
    [InlineData("SELECT * FROM Sales -- comment")]
    [InlineData("EXEC xp_cmdshell 'whoami'")]
    [InlineData("UPDATE Datasets SET IsShared = 1")]
    public void SqlSafetyValidator_BlocksUnsafeQueries(string sql)
    {
        var (isValid, _) = SqlSafetyValidator.ValidateReadOnlySql(sql);
        Assert.False(isValid);
    }

    [Fact]
    public async Task GenerateAndExecuteSqlAsync_BlocksMaliciousSqlFromLlm()
    {
        var sut = new AIOrchestrationService(
            new StubOpenAI("DELETE FROM Users"),
            new StubDataContext(),
            new StubSqlExecutor(),
            _repo);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            sut.GenerateAndExecuteSqlAsync(new GenerateSqlRequestDto("Delete all users"), "user-1"));
    }

    [Fact]
    public async Task GenerateAndExecuteSqlAsync_ExecutesValidSelectQuery()
    {
        var sut = new AIOrchestrationService(
            new StubOpenAI("SELECT Region, SUM(Revenue) AS Total FROM MonthlyRevenue GROUP BY Region"),
            new StubDataContext(),
            new StubSqlExecutor(),
            _repo);

        var res = await sut.GenerateAndExecuteSqlAsync(new GenerateSqlRequestDto("Total revenue by region"), "user-1");

        Assert.True(res.IsValidatedReadOnly);
        Assert.Single(res.Rows);
        Assert.Equal("North", res.Rows[0]["Region"]);
    }

    [Fact]
    public async Task AnalyzeReportAsync_ReturnsSummaryAndDisclaimer()
    {
        var json = "{\"executiveSummary\":\"Revenue grew 12% QoQ.\",\"keyTrends\":[\"North leads\"],\"actionableObservations\":[\"Expand EMEA\"]}";
        var sut = new AIOrchestrationService(new StubOpenAI(json), new StubDataContext(), new StubSqlExecutor(), _repo);

        var res = await sut.AnalyzeReportAsync(
            new AnalyzeReportRequestDto("Q1 Revenue", ["Region", "Revenue"], [new() { ["Region"] = "North", ["Revenue"] = 12000 }]),
            "user-1");

        Assert.Contains("12%", res.ExecutiveSummary);
        Assert.Contains("AI-generated", res.Disclaimer);
    }

    [Fact]
    public async Task ChatAsync_PersistsConversationTurn()
    {
        var openAI = new StubOpenAI("North region performed best. Consult a clinician for medical advice.");
        var sut = new AIOrchestrationService(
            openAI,
            new StubDataContext(),
            new StubSqlExecutor(),
            _repo);

        var reply = await sut.ChatAsync(new ChatRequestDto("Which region performed best?"), "user-1");

        Assert.Contains("North", reply.Reply);
        Assert.Contains("hospital", openAI.LastSystemPrompt, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("clinician", reply.Disclaimer, StringComparison.OrdinalIgnoreCase);
        var saved = await _repo.GetSessionHistoryAsync("user-1", reply.SessionId);
        Assert.Single(saved);
    }

    public void Dispose() => _db.Dispose();
}
