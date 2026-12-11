using FinDavos.Reporting.Application.DTOs;
using FinDavos.Reporting.Application.Interfaces;
using FinDavos.Shared.Contracts.Models;
using FinDavos.Shared.Security;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinDavos.Reporting.API.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize(Policy = FinDavosPolicies.RequireAuthenticated)]
public class ReportsController(
    IReportService reportService,
    ICurrentUserService currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ReportDto>>>> GetAll(
        [FromQuery] Guid? folderId,
        [FromQuery] string? search,
        CancellationToken cancellationToken)
    {
        var reports = await reportService.GetReportsAsync(
            currentUser.OktaSubjectId!,
            currentUser.IsInRole(FinDavosRoles.Admin),
            folderId,
            search,
            cancellationToken);

        return Ok(ApiResponse<IReadOnlyList<ReportDto>>.Ok(reports));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<ReportDto>>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var report = await reportService.GetReportByIdAsync(
            id,
            currentUser.OktaSubjectId!,
            currentUser.IsInRole(FinDavosRoles.Admin),
            cancellationToken);

        return report is null
            ? NotFound(ApiResponse<ReportDto>.Fail("Report not found."))
            : Ok(ApiResponse<ReportDto>.Ok(report));
    }

    [HttpPost]
    [Authorize(Policy = FinDavosPolicies.RequireAnalystOrAdmin)]
    public async Task<ActionResult<ApiResponse<ReportDto>>> Create(
        [FromBody] CreateReportDto dto,
        [FromServices] IValidator<CreateReportDto> validator,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
        {
            return BadRequest(ApiResponse<ReportDto>.Fail(
                "Validation failed.",
                validation.Errors.Select(e => e.ErrorMessage).ToList()));
        }

        var report = await reportService.CreateReportAsync(
            dto,
            currentUser.OktaSubjectId!,
            currentUser.IsInRole(FinDavosRoles.Admin),
            cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = report.Id }, ApiResponse<ReportDto>.Ok(report, "Report created."));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = FinDavosPolicies.RequireAnalystOrAdmin)]
    public async Task<ActionResult<ApiResponse<ReportDto>>> Update(
        Guid id,
        [FromBody] UpdateReportDto dto,
        [FromServices] IValidator<UpdateReportDto> validator,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
        {
            return BadRequest(ApiResponse<ReportDto>.Fail(
                "Validation failed.",
                validation.Errors.Select(e => e.ErrorMessage).ToList()));
        }

        var updated = await reportService.UpdateReportAsync(
            id,
            dto,
            currentUser.OktaSubjectId!,
            currentUser.IsInRole(FinDavosRoles.Admin),
            cancellationToken);

        return Ok(ApiResponse<ReportDto>.Ok(updated, "Report updated."));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = FinDavosPolicies.RequireAnalystOrAdmin)]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id, CancellationToken cancellationToken)
    {
        await reportService.DeleteReportAsync(
            id,
            currentUser.OktaSubjectId!,
            currentUser.IsInRole(FinDavosRoles.Admin),
            cancellationToken);

        return Ok(ApiResponse<object>.Ok(new { id }, "Report deleted."));
    }

    [HttpGet("{id:guid}/configuration")]
    public async Task<ActionResult<ApiResponse<ReportConfigurationDto>>> GetConfiguration(Guid id, CancellationToken cancellationToken)
    {
        var config = await reportService.GetActiveConfigurationAsync(
            id,
            currentUser.OktaSubjectId!,
            currentUser.IsInRole(FinDavosRoles.Admin),
            cancellationToken);

        return config is null
            ? NotFound(ApiResponse<ReportConfigurationDto>.Fail("Configuration not found."))
            : Ok(ApiResponse<ReportConfigurationDto>.Ok(config));
    }

    [HttpPut("{id:guid}/configuration")]
    [Authorize(Policy = FinDavosPolicies.RequireAnalystOrAdmin)]
    public async Task<ActionResult<ApiResponse<ReportConfigurationDto>>> SaveConfiguration(
        Guid id,
        [FromBody] SaveReportConfigurationDto dto,
        CancellationToken cancellationToken)
    {
        var saved = await reportService.SaveConfigurationAsync(
            id,
            dto,
            currentUser.OktaSubjectId!,
            currentUser.IsInRole(FinDavosRoles.Admin),
            cancellationToken);

        return Ok(ApiResponse<ReportConfigurationDto>.Ok(saved, "Configuration saved."));
    }

    [HttpPost("{id:guid}/preview")]
    public async Task<ActionResult<ApiResponse<ReportPreviewDto>>> Preview(Guid id, CancellationToken cancellationToken)
    {
        var preview = await reportService.PreviewReportAsync(
            id,
            currentUser.OktaSubjectId!,
            currentUser.IsInRole(FinDavosRoles.Admin),
            cancellationToken);

        return Ok(ApiResponse<ReportPreviewDto>.Ok(preview));
    }

    [HttpPost("{id:guid}/export")]
    public async Task<IActionResult> Export(
        Guid id,
        [FromBody] ExportReportRequestDto dto,
        CancellationToken cancellationToken)
    {
        var file = await reportService.ExportReportAsync(
            id,
            dto.Format,
            currentUser.OktaSubjectId!,
            currentUser.IsInRole(FinDavosRoles.Admin),
            cancellationToken);

        return File(file.Content, file.ContentType, file.FileName);
    }

    [HttpGet("{id:guid}/history")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<RecentExecutionDto>>>> History(
        Guid id,
        CancellationToken cancellationToken)
    {
        var history = await reportService.GetReportHistoryAsync(
            id,
            currentUser.OktaSubjectId!,
            currentUser.IsInRole(FinDavosRoles.Admin),
            cancellationToken);

        return Ok(ApiResponse<IReadOnlyList<RecentExecutionDto>>.Ok(history));
    }
}
