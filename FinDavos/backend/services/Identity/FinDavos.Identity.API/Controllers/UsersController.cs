using FinDavos.Identity.Contracts;
using FinDavos.Identity.Application.Interfaces;
using FinDavos.Shared.Contracts.Models;
using FinDavos.Shared.Security;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinDavos.Identity.API.Controllers;

[ApiController]
[Route("api/users")]
[Route("api/v1/users")]
[Authorize(Policy = FinDavosPolicies.RequireAdmin)]
public class UsersController(
    IIdentityService identityService,
    ICurrentUserService currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<UserProfileDto>>>> GetAll(CancellationToken cancellationToken)
    {
        var users = await identityService.GetAllUsersAsync(cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<UserProfileDto>>.Ok(users));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<UserProfileDto>>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var user = await identityService.GetUserByIdAsync(id, cancellationToken);
        return user is null
            ? NotFound(ApiResponse<UserProfileDto>.Fail("User not found."))
            : Ok(ApiResponse<UserProfileDto>.Ok(user));
    }

    [HttpPost("{id:guid}/roles")]
    public async Task<ActionResult<ApiResponse<UserProfileDto>>> AssignRole(
        Guid id,
        [FromBody] AssignRoleDto dto,
        [FromServices] IValidator<AssignRoleDto> validator,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
        {
            return BadRequest(ApiResponse<UserProfileDto>.Fail(
                "Validation failed.",
                validation.Errors.Select(e => e.ErrorMessage).ToList()));
        }

        var actor = await identityService.GetOrProvisionCurrentUserAsync(
            currentUser.OktaSubjectId!,
            currentUser.Email!,
            currentUser.FullName ?? currentUser.Email!,
            currentUser.Roles,
            cancellationToken);

        var updated = await identityService.AssignRoleAsync(id, dto, actor.Id, cancellationToken);
        return Ok(ApiResponse<UserProfileDto>.Ok(updated, $"Role '{dto.RoleName}' assigned."));
    }

    [HttpGet("{id:guid}/access-grants")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<HealthcareAccessGrantDto>>>> GetAccessGrants(
        Guid id,
        CancellationToken cancellationToken)
    {
        var grants = await identityService.GetAccessGrantsAsync(id, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<HealthcareAccessGrantDto>>.Ok(grants));
    }

    [HttpPost("{id:guid}/access-grants")]
    public async Task<ActionResult<ApiResponse<HealthcareAccessGrantDto>>> AssignAccessGrant(
        Guid id,
        [FromBody] AssignHealthcareAccessGrantRequest request,
        [FromServices] IValidator<AssignHealthcareAccessGrantRequest> validator,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return BadRequest(ApiResponse<HealthcareAccessGrantDto>.Fail(
                "Validation failed.",
                validation.Errors.Select(error => error.ErrorMessage).ToList()));
        }

        var actor = await identityService.GetOrProvisionCurrentUserAsync(
            currentUser.OktaSubjectId!,
            currentUser.Email!,
            currentUser.FullName ?? currentUser.Email!,
            currentUser.Roles,
            cancellationToken);
        var grant = await identityService.AssignAccessGrantAsync(id, request, actor.Id, cancellationToken);

        return Ok(ApiResponse<HealthcareAccessGrantDto>.Ok(grant, "Healthcare access granted."));
    }

    [HttpDelete("{id:guid}/access-grants/{grantId:guid}")]
    public async Task<ActionResult<ApiResponse<HealthcareAccessGrantDto>>> RevokeAccessGrant(
        Guid id,
        Guid grantId,
        CancellationToken cancellationToken)
    {
        var actor = await identityService.GetOrProvisionCurrentUserAsync(
            currentUser.OktaSubjectId!,
            currentUser.Email!,
            currentUser.FullName ?? currentUser.Email!,
            currentUser.Roles,
            cancellationToken);
        var grant = await identityService.RevokeAccessGrantAsync(id, grantId, actor.Id, cancellationToken);

        return Ok(ApiResponse<HealthcareAccessGrantDto>.Ok(grant, "Healthcare access revoked."));
    }
}
