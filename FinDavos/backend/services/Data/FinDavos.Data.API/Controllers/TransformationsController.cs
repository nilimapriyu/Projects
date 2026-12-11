using System.Text.Json;
using FinDavos.Data.Application.DTOs;
using FinDavos.Data.Application.Interfaces;
using FinDavos.Data.Domain.Enums;
using FinDavos.Shared.Contracts.Models;
using FinDavos.Shared.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinDavos.Data.API.Controllers;

public record SingleTransformationRequestDto(Guid DatasetId, JsonElement Config);

[ApiController]
[Route("api/transformations")]
[Authorize(Policy = FinDavosPolicies.RequireAnalystOrAdmin)]
public class TransformationsController(
    ITransformationService transformationService,
    ICurrentUserService currentUser) : ControllerBase
{
    [HttpPost("pivot")]
    public Task<ActionResult<ApiResponse<TransformationResultDto>>> Pivot([FromBody] SingleTransformationRequestDto req, CancellationToken ct) =>
        RunSingle(req, TransformationType.Pivot, ct);

    [HttpPost("unpivot")]
    public Task<ActionResult<ApiResponse<TransformationResultDto>>> Unpivot([FromBody] SingleTransformationRequestDto req, CancellationToken ct) =>
        RunSingle(req, TransformationType.Unpivot, ct);

    [HttpPost("group")]
    public Task<ActionResult<ApiResponse<TransformationResultDto>>> Group([FromBody] SingleTransformationRequestDto req, CancellationToken ct) =>
        RunSingle(req, TransformationType.Group, ct);

    [HttpPost("join")]
    public Task<ActionResult<ApiResponse<TransformationResultDto>>> Join([FromBody] SingleTransformationRequestDto req, CancellationToken ct) =>
        RunSingle(req, TransformationType.MultiJoin, ct);

    [HttpPost("preview")]
    public async Task<ActionResult<ApiResponse<TransformationResultDto>>> PreviewPipeline(
        [FromBody] TransformationPreviewRequestDto req,
        CancellationToken ct)
    {
        var result = await transformationService.PreviewPipelineAsync(
            req,
            currentUser.OktaSubjectId!,
            currentUser.IsInRole(FinDavosRoles.Admin),
            ct);

        return Ok(ApiResponse<TransformationResultDto>.Ok(result));
    }

    [HttpPost("save")]
    public async Task<ActionResult<ApiResponse<SavedTransformationDto>>> SavePipeline(
        [FromBody] SaveTransformationRequestDto req,
        CancellationToken ct)
    {
        var saved = await transformationService.SavePipelineAsync(
            req,
            currentUser.OktaSubjectId!,
            currentUser.IsInRole(FinDavosRoles.Admin),
            ct);

        return Ok(ApiResponse<SavedTransformationDto>.Ok(saved, "Transformation pipeline saved."));
    }

    private async Task<ActionResult<ApiResponse<TransformationResultDto>>> RunSingle(
        SingleTransformationRequestDto req,
        TransformationType type,
        CancellationToken ct)
    {
        var result = await transformationService.ExecuteSingleAsync(
            req.DatasetId,
            type,
            req.Config,
            currentUser.OktaSubjectId!,
            currentUser.IsInRole(FinDavosRoles.Admin),
            ct);

        return Ok(ApiResponse<TransformationResultDto>.Ok(result));
    }
}
