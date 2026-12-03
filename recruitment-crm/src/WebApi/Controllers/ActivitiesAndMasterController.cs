using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecruitmentCrm.Application.DTOs;
using RecruitmentCrm.Domain.Entities;
using RecruitmentCrm.Infrastructure.Data;

namespace RecruitmentCrm.WebApi.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class ActivitiesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ActivitiesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<ActivityDto>>> GetActivities([FromQuery] string? entityType = null, [FromQuery] Guid? entityId = null)
    {
        var query = _context.Activities
            .Include(a => a.CreatedByUser)
            .AsQueryable();

        if (!string.IsNullOrEmpty(entityType))
        {
            query = query.Where(a => a.EntityType == entityType);
        }
        if (entityId.HasValue)
        {
            query = query.Where(a => a.EntityId == entityId.Value);
        }

        var list = await query
            .OrderByDescending(a => a.CreatedAtUtc)
            .Take(50)
            .Select(a => new ActivityDto(
                a.Id,
                a.EntityType,
                a.EntityId,
                a.ActivityType,
                a.Title,
                a.Description,
                a.CreatedByUser != null ? a.CreatedByUser.FullName : "System",
                a.CreatedAtUtc
            ))
            .ToListAsync();

        return Ok(list);
    }

    [HttpPost]
    public async Task<ActionResult<ActivityDto>> CreateActivity([FromBody] CreateActivityRequest request)
    {
        var activity = new Activity
        {
            Id = Guid.NewGuid(),
            EntityType = request.EntityType,
            EntityId = request.EntityId,
            ActivityType = request.ActivityType,
            Title = request.Title,
            Description = request.Description
        };

        _context.Activities.Add(activity);
        await _context.SaveChangesAsync();

        return Ok(new ActivityDto(
            activity.Id,
            activity.EntityType,
            activity.EntityId,
            activity.ActivityType,
            activity.Title,
            activity.Description,
            "System",
            activity.CreatedAtUtc
        ));
    }
}

[ApiController]
[Route("api/v1/[controller]")]
public class MasterController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public MasterController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("skills")]
    public async Task<ActionResult> GetSkills()
    {
        var skills = await _context.Skills
            .Include(s => s.Aliases)
            .Select(s => new
            {
                s.Id,
                s.Name,
                s.Category,
                Aliases = s.Aliases.Select(a => a.Alias).ToList()
            })
            .ToListAsync();

        return Ok(skills);
    }

    [HttpGet("countries")]
    public async Task<ActionResult> GetCountries()
    {
        var countries = await _context.Countries.ToListAsync();
        return Ok(countries);
    }
}

