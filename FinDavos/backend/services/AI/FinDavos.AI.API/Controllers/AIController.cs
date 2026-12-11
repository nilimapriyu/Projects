using FinDavos.AI.Application.DTOs;
using FinDavos.AI.Application.Interfaces;
using FinDavos.Shared.Contracts.Models;
using FinDavos.Shared.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinDavos.AI.API.Controllers;

[ApiController]
[Route("api/ai")]
[Authorize(Policy = FinDavosPolicies.RequireAuthenticated)]
public class AIController(
    IAIOrchestrationService aiService,
    ICurrentUserService currentUser) : ControllerBase
{
    [HttpPost("generate-report")]
    [Authorize(Policy = FinDavosPolicies.RequireAnalystOrAdmin)]
    public async Task<ActionResult<ApiResponse<GeneratedReportDraftDto>>> GenerateReport(
        [FromBody] GenerateReportRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await aiService.GenerateReportAsync(request, currentUser.OktaSubjectId!, cancellationToken);
        return Ok(ApiResponse<GeneratedReportDraftDto>.Ok(result));
    }

    [HttpPost("generate-sql")]
    [Authorize(Policy = FinDavosPolicies.RequireAnalystOrAdmin)]
    public async Task<ActionResult<ApiResponse<GenerateSqlResponseDto>>> GenerateSql(
        [FromBody] GenerateSqlRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await aiService.GenerateAndExecuteSqlAsync(request, currentUser.OktaSubjectId!, cancellationToken);
        return Ok(ApiResponse<GenerateSqlResponseDto>.Ok(result));
    }

    [HttpPost("analyze-report")]
    public async Task<ActionResult<ApiResponse<ReportAnalysisResponseDto>>> AnalyzeReport(
        [FromBody] AnalyzeReportRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await aiService.AnalyzeReportAsync(request, currentUser.OktaSubjectId!, cancellationToken);
        return Ok(ApiResponse<ReportAnalysisResponseDto>.Ok(result));
    }

    [HttpPost("chat")]
    public async Task<ActionResult<ApiResponse<ChatResponseDto>>> Chat(
        [FromBody] ChatRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await aiService.ChatAsync(request, currentUser.OktaSubjectId!, cancellationToken);
        return Ok(ApiResponse<ChatResponseDto>.Ok(result));
    }
}
