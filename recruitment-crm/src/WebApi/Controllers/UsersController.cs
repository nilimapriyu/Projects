using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecruitmentCrm.Application.Common;
using RecruitmentCrm.Application.DTOs;
using RecruitmentCrm.Domain.Enums;
using RecruitmentCrm.Infrastructure.Data;

namespace RecruitmentCrm.WebApi.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class UsersController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ICurrentTenantService _tenantService;

    public UsersController(ApplicationDbContext context, ICurrentTenantService tenantService)
    {
        _context = context;
        _tenantService = tenantService;
    }

    [HttpGet]
    public async Task<ActionResult> GetAgencyUsers()
    {
        // Agency Admin sees agency's recruiters and staff
        var users = await _context.Users
            .Include(u => u.Organization)
            .Select(u => new
            {
                u.Id,
                u.FullName,
                u.Email,
                Role = u.Role.ToString(),
                u.PhoneNumberE164,
                u.TimeZoneId,
                u.IsActive,
                OrganizationName = u.Organization != null ? u.Organization.Name : "N/A"
            })
            .ToListAsync();

        return Ok(users);
    }

    [HttpGet("all")]
    public async Task<ActionResult> GetAllPlatformUsers()
    {
        // Super Admin sees users across entire platform
        if (!_tenantService.IsSuperAdmin)
        {
            return Forbid();
        }

        var users = await _context.Users
            .IgnoreQueryFilters()
            .Include(u => u.Organization)
            .Select(u => new
            {
                u.Id,
                u.FullName,
                u.Email,
                Role = u.Role.ToString(),
                u.PhoneNumberE164,
                u.OrganizationId,
                OrganizationName = u.Organization != null ? u.Organization.Name : "Unknown Org",
                u.IsActive
            })
            .ToListAsync();

        return Ok(users);
    }

    [HttpGet("me")]
    public async Task<ActionResult> GetCurrentUser()
    {
        if (!_tenantService.UserId.HasValue)
        {
            return Unauthorized();
        }

        var user = await _context.Users
            .IgnoreQueryFilters()
            .Include(u => u.Organization)
            .Include(u => u.Client)
            .FirstOrDefaultAsync(u => u.Id == _tenantService.UserId.Value);

        if (user == null)
        {
            return NotFound();
        }

        return Ok(new
        {
            user.Id,
            user.FullName,
            user.Email,
            Role = user.Role.ToString(),
            user.OrganizationId,
            OrganizationName = user.Organization?.Name ?? "Apex Global",
            user.ClientId,
            ClientName = user.Client?.Name,
            user.CandidateId
        });
    }
}

