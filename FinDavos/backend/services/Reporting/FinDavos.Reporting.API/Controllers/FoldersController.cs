using FinDavos.Reporting.Application.DTOs;
using FinDavos.Reporting.Application.Interfaces;
using FinDavos.Shared.Contracts.Models;
using FinDavos.Shared.Security;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinDavos.Reporting.API.Controllers;

[ApiController]
[Route("api/folders")]
[Authorize(Policy = FinDavosPolicies.RequireAuthenticated)]
public class FoldersController(
    IFolderService folderService,
    ICurrentUserService currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<FolderDto>>>> GetAll(
        [FromQuery] string? search,
        CancellationToken cancellationToken)
    {
        var folders = await folderService.GetFoldersAsync(
            currentUser.OktaSubjectId!,
            currentUser.IsInRole(FinDavosRoles.Admin),
            search,
            cancellationToken);

        return Ok(ApiResponse<IReadOnlyList<FolderDto>>.Ok(folders));
    }

    [HttpPost]
    [Authorize(Policy = FinDavosPolicies.RequireAnalystOrAdmin)]
    public async Task<ActionResult<ApiResponse<FolderDto>>> Create(
        [FromBody] CreateFolderDto dto,
        [FromServices] IValidator<CreateFolderDto> validator,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
        {
            return BadRequest(ApiResponse<FolderDto>.Fail(
                "Validation failed.",
                validation.Errors.Select(e => e.ErrorMessage).ToList()));
        }

        var folder = await folderService.CreateFolderAsync(dto, currentUser.OktaSubjectId!, cancellationToken);
        return CreatedAtAction(nameof(GetAll), new { id = folder.Id }, ApiResponse<FolderDto>.Ok(folder, "Folder created."));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = FinDavosPolicies.RequireAnalystOrAdmin)]
    public async Task<ActionResult<ApiResponse<FolderDto>>> Rename(
        Guid id,
        [FromBody] UpdateFolderDto dto,
        [FromServices] IValidator<UpdateFolderDto> validator,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
        {
            return BadRequest(ApiResponse<FolderDto>.Fail(
                "Validation failed.",
                validation.Errors.Select(e => e.ErrorMessage).ToList()));
        }

        var updated = await folderService.RenameFolderAsync(
            id,
            dto,
            currentUser.OktaSubjectId!,
            currentUser.IsInRole(FinDavosRoles.Admin),
            cancellationToken);

        return Ok(ApiResponse<FolderDto>.Ok(updated, "Folder renamed."));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = FinDavosPolicies.RequireAnalystOrAdmin)]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id, CancellationToken cancellationToken)
    {
        await folderService.DeleteFolderAsync(
            id,
            currentUser.OktaSubjectId!,
            currentUser.IsInRole(FinDavosRoles.Admin),
            cancellationToken);

        return Ok(ApiResponse<object>.Ok(new { id }, "Folder deleted."));
    }

    [HttpPost("{id:guid}/permissions")]
    [Authorize(Policy = FinDavosPolicies.RequireAnalystOrAdmin)]
    public async Task<ActionResult<ApiResponse<object>>> GrantPermission(
        Guid id,
        [FromBody] GrantFolderPermissionDto dto,
        CancellationToken cancellationToken)
    {
        await folderService.GrantPermissionAsync(
            id,
            dto,
            currentUser.OktaSubjectId!,
            currentUser.IsInRole(FinDavosRoles.Admin),
            cancellationToken);

        return Ok(ApiResponse<object>.Ok(new { id, dto.UserSubjectId, dto.AccessLevel }, "Permission updated."));
    }
}
