using FinDavos.Reporting.Application.DTOs;
using FinDavos.Reporting.Application.Interfaces;
using FinDavos.Shared.Contracts.Models;
using FinDavos.Shared.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinDavos.Reporting.API.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize(Policy = FinDavosPolicies.RequireAuthenticated)]
public class DashboardController(
    IDashboardService dashboardService,
    ICurrentUserService currentUser) : ControllerBase
{
    [HttpGet("metrics")]
    public async Task<ActionResult<ApiResponse<DashboardMetricsDto>>> GetMetrics(CancellationToken cancellationToken)
    {
        var metrics = await dashboardService.GetMetricsAsync(
            currentUser.OktaSubjectId!,
            currentUser.IsInRole(FinDavosRoles.Admin),
            cancellationToken);

        return Ok(ApiResponse<DashboardMetricsDto>.Ok(metrics));
    }
}
