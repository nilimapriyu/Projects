using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FinDavos.Identity.Contracts;
using FinDavos.Identity.Application.Interfaces;
using FinDavos.Shared.Contracts.Models;
using FinDavos.Shared.Contracts.Security;
using FinDavos.Shared.Security;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace FinDavos.Identity.API.Controllers;

public record DevLoginRequestDto(string Email, string FullName, string Role = "Admin");
public record DevLoginResponseDto(string AccessToken, UserProfileDto Profile);

[ApiController]
[Route("api/auth")]
[Route("api/v1/auth")]
[Authorize(Policy = FinDavosPolicies.RequireAuthenticated)]
public class AuthController(
    IIdentityService identityService,
    ICurrentUserService currentUser) : ControllerBase
{
    [HttpGet("me")]
    public async Task<ActionResult<ApiResponse<UserProfileDto>>> Me(CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(currentUser.OktaSubjectId) || string.IsNullOrWhiteSpace(currentUser.Email))
        {
            return Unauthorized(ApiResponse<UserProfileDto>.Fail("Missing required identity claims."));
        }

        var profile = await identityService.GetOrProvisionCurrentUserAsync(
            currentUser.OktaSubjectId,
            currentUser.Email,
            currentUser.FullName ?? currentUser.Email,
            currentUser.Roles,
            cancellationToken);

        return Ok(ApiResponse<UserProfileDto>.Ok(profile));
    }

    [HttpGet("me/access-grants")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<HealthcareAccessGrantDto>>>> GetMyAccessGrants(
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(currentUser.OktaSubjectId) || string.IsNullOrWhiteSpace(currentUser.Email))
        {
            return Unauthorized(ApiResponse<IReadOnlyList<HealthcareAccessGrantDto>>.Fail(
                "Missing required identity claims."));
        }

        var profile = await identityService.GetOrProvisionCurrentUserAsync(
            currentUser.OktaSubjectId,
            currentUser.Email,
            currentUser.FullName ?? currentUser.Email,
            currentUser.Roles,
            cancellationToken);
        var grants = await identityService.GetAccessGrantsAsync(profile.Id, cancellationToken);

        return Ok(ApiResponse<IReadOnlyList<HealthcareAccessGrantDto>>.Ok(grants));
    }

    [HttpPut("me")]
    public async Task<ActionResult<ApiResponse<UserProfileDto>>> UpdateProfile(
        [FromBody] UpdateProfileDto dto,
        [FromServices] IValidator<UpdateProfileDto> validator,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
        {
            return BadRequest(ApiResponse<UserProfileDto>.Fail(
                "Validation failed.",
                validation.Errors.Select(e => e.ErrorMessage).ToList()));
        }

        var me = await identityService.GetOrProvisionCurrentUserAsync(
            currentUser.OktaSubjectId!,
            currentUser.Email!,
            currentUser.FullName ?? currentUser.Email!,
            currentUser.Roles,
            cancellationToken);

        var updated = await identityService.UpdateProfileAsync(me.Id, dto, cancellationToken);
        return Ok(ApiResponse<UserProfileDto>.Ok(updated, "Profile updated."));
    }

    [HttpPost("dev-login")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<DevLoginResponseDto>>> DevLogin(
        [FromBody] DevLoginRequestDto dto,
        [FromServices] IHostEnvironment env,
        [FromServices] IOptions<DevJwtOptions> devJwtOptions,
        CancellationToken cancellationToken)
    {
        if (!env.IsDevelopment())
        {
            return NotFound();
        }

        if (string.IsNullOrWhiteSpace(dto.Email))
        {
            return BadRequest(ApiResponse<DevLoginResponseDto>.Fail("Email is required."));
        }

        var allowedRoles = FinDavosRoles.All.Append(HealthcareRoles.PlatformAdmin).ToArray();
        var role = allowedRoles.Contains(dto.Role, StringComparer.OrdinalIgnoreCase)
            ? allowedRoles.First(r => r.Equals(dto.Role, StringComparison.OrdinalIgnoreCase))
            : FinDavosRoles.Admin;

        var email = dto.Email.Trim().ToLowerInvariant();
        var fullName = string.IsNullOrWhiteSpace(dto.FullName) ? email : dto.FullName.Trim();
        var subjectId = $"dev-{email}";

        var profile = await identityService.GetOrProvisionCurrentUserAsync(
            subjectId,
            email,
            fullName,
            [role],
            cancellationToken);

        var rolesToEmit = profile.Roles.Count > 0 ? profile.Roles : [role];
        var jwtCfg = devJwtOptions.Value;
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtCfg.SigningKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new("sub", subjectId),
            new("email", email),
            new("name", fullName)
        };
        claims.AddRange(rolesToEmit.Select(r => new Claim("groups", r)));

        var token = new JwtSecurityToken(
            issuer: jwtCfg.Issuer,
            audience: jwtCfg.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: creds);

        var jwt = new JwtSecurityTokenHandler().WriteToken(token);
        return Ok(ApiResponse<DevLoginResponseDto>.Ok(new DevLoginResponseDto(jwt, profile), "Signed in."));
    }
}
