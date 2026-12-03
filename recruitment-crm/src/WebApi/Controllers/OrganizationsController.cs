using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecruitmentCrm.Application.Common;
using RecruitmentCrm.Infrastructure.Data;

namespace RecruitmentCrm.WebApi.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class OrganizationsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ICurrentTenantService _tenantService;

    public OrganizationsController(ApplicationDbContext context, ICurrentTenantService tenantService)
    {
        _context = context;
        _tenantService = tenantService;
    }

    [HttpGet]
    public async Task<ActionResult> GetOrganizations()
    {
        // Super Admin sees all organizations across platform
        if (!_tenantService.IsSuperAdmin)
        {
            var current = await _context.Organizations
                .Where(o => o.Id == _tenantService.TenantId)
                .Select(o => new
                {
                    o.Id,
                    o.Name,
                    o.Code,
                    o.BaseCurrency,
                    o.DefaultTimeZoneId,
                    o.IsActive,
                    JobCount = _context.Jobs.Count(j => j.OrganizationId == o.Id),
                    CandidateCount = _context.Candidates.Count(c => c.OrganizationId == o.Id)
                })
                .ToListAsync();

            return Ok(current);
        }

        var orgs = await _context.Organizations
            .IgnoreQueryFilters()
            .Select(o => new
            {
                o.Id,
                o.Name,
                o.Code,
                o.BaseCurrency,
                o.DefaultTimeZoneId,
                o.IsActive,
                JobCount = _context.Jobs.IgnoreQueryFilters().Count(j => j.OrganizationId == o.Id),
                CandidateCount = _context.Candidates.IgnoreQueryFilters().Count(c => c.OrganizationId == o.Id)
            })
            .ToListAsync();

        return Ok(orgs);
    }

    [HttpGet("current")]
    public async Task<ActionResult> GetCurrentTenant()
    {
        var tenantId = _tenantService.TenantId;
        if (!tenantId.HasValue)
        {
            return NotFound(new { message = "No active tenant" });
        }

        var org = await _context.Organizations
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(o => o.Id == tenantId.Value);

        if (org == null)
        {
            return NotFound(new { message = "Tenant not found" });
        }

        return Ok(new
        {
            org.Id,
            org.Name,
            org.Code,
            org.BaseCurrency,
            org.DefaultTimeZoneId,
            org.IsActive
        });
    }
}

