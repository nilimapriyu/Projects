using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using RecruitmentCrm.Application.Common;
using RecruitmentCrm.Domain.Enums;

namespace RecruitmentCrm.WebApi.Middleware;

public class TenantResolutionMiddleware
{
    private readonly RequestDelegate _next;

    public TenantResolutionMiddleware(RequestDelegate _next)
    {
        this._next = _next;
    }

    public async Task InvokeAsync(HttpContext context, ICurrentTenantService tenantService)
    {
        Guid? tenantId = null;
        Guid? userId = null;
        UserRole? role = null;
        Guid? clientId = null;
        Guid? candidateId = null;

        var user = context.User;
        if (user.Identity?.IsAuthenticated == true)
        {
            var orgClaim = user.FindFirst("OrganizationId")?.Value;
            if (!string.IsNullOrEmpty(orgClaim) && Guid.TryParse(orgClaim, out var tid))
            {
                tenantId = tid;
            }

            var subClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                        ?? user.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
            if (!string.IsNullOrEmpty(subClaim) && Guid.TryParse(subClaim, out var uid))
            {
                userId = uid;
            }

            var roleClaim = user.FindFirst(ClaimTypes.Role)?.Value;
            if (!string.IsNullOrEmpty(roleClaim) && Enum.TryParse<UserRole>(roleClaim, true, out var r))
            {
                role = r;
            }

            var clientClaim = user.FindFirst("ClientId")?.Value;
            if (!string.IsNullOrEmpty(clientClaim) && Guid.TryParse(clientClaim, out var cid))
            {
                clientId = cid;
            }

            var candClaim = user.FindFirst("CandidateId")?.Value;
            if (!string.IsNullOrEmpty(candClaim) && Guid.TryParse(candClaim, out var canId))
            {
                candidateId = canId;
            }
        }

        // Allow X-Tenant-Id header for dev/testing or SuperAdmin tenant switching
        if (context.Request.Headers.TryGetValue("X-Tenant-Id", out var headerTenant) &&
            Guid.TryParse(headerTenant, out var headerTenantId))
        {
            if (role == UserRole.SuperAdmin || tenantId == null)
            {
                tenantId = headerTenantId;
            }
        }

        if (tenantId == null && role != UserRole.SuperAdmin)
        {
            // Default seed tenant for evaluation
            tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        }

        tenantService.SetCurrentUser(userId, role, tenantId, clientId, candidateId);

        await _next(context);
    }
}

