using FinDavos.Data.Application.DTOs;
using FinDavos.Data.Application.Interfaces;
using FinDavos.Shared.Contracts.Models;
using FinDavos.Shared.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinDavos.Data.API.Controllers;

[ApiController]
[Route("api/datasets")]
[Authorize(Policy = FinDavosPolicies.RequireAuthenticated)]
public class DatasetsController(
    IDatasetService datasetService,
    ICurrentUserService currentUser) : ControllerBase
{
    [HttpPost("upload")]
    [Authorize(Policy = FinDavosPolicies.RequireAnalystOrAdmin)]
    [RequestSizeLimit(52_428_800)] // 50 MB
    public async Task<ActionResult<ApiResponse<DatasetDto>>> Upload(
        IFormFile file,
        [FromForm] string? name,
        [FromForm] bool isShared = false,
        CancellationToken cancellationToken = default)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest(ApiResponse<DatasetDto>.Fail("A non-empty CSV or Excel file is required."));
        }

        await using var stream = file.OpenReadStream();
        var dataset = await datasetService.UploadAsync(
            stream,
            file.FileName,
            name,
            isShared,
            currentUser.OktaSubjectId!,
            cancellationToken);

        return CreatedAtAction(nameof(Preview), new { id = dataset.Id }, ApiResponse<DatasetDto>.Ok(dataset, "Dataset uploaded."));
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<DatasetDto>>>> GetAll(CancellationToken cancellationToken)
    {
        var datasets = await datasetService.GetDatasetsAsync(
            currentUser.OktaSubjectId!,
            currentUser.IsInRole(FinDavosRoles.Admin),
            cancellationToken);

        return Ok(ApiResponse<IReadOnlyList<DatasetDto>>.Ok(datasets));
    }

    [HttpGet("{id:guid}/preview")]
    public async Task<ActionResult<ApiResponse<DatasetPreviewDto>>> Preview(
        Guid id,
        [FromQuery] int maxRows = 100,
        CancellationToken cancellationToken = default)
    {
        var boundedRows = Math.Clamp(maxRows, 1, 500);
        var preview = await datasetService.PreviewAsync(
            id,
            currentUser.OktaSubjectId!,
            currentUser.IsInRole(FinDavosRoles.Admin),
            boundedRows,
            cancellationToken);

        return Ok(ApiResponse<DatasetPreviewDto>.Ok(preview));
    }
}
