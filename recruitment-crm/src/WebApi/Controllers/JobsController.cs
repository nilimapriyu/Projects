using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecruitmentCrm.Application.Common;
using RecruitmentCrm.Application.DTOs;
using RecruitmentCrm.Application.Services;
using RecruitmentCrm.Domain.Entities;
using RecruitmentCrm.Domain.Enums;
using RecruitmentCrm.Infrastructure.Data;

namespace RecruitmentCrm.WebApi.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class JobsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ICandidateMatchingService _matchingService;
    private readonly ICurrentTenantService _tenantService;

    public JobsController(
        ApplicationDbContext context,
        ICandidateMatchingService matchingService,
        ICurrentTenantService tenantService)
    {
        _context = context;
        _matchingService = matchingService;
        _tenantService = tenantService;
    }

    [HttpGet]
    public async Task<ActionResult<List<JobDto>>> GetJobs([FromQuery] bool? assignedToMeOnly = null)
    {
        var query = _context.Jobs.AsQueryable();

        // Corporate HR / Client: Can only view their own company's job requirements
        if ((_tenantService.Role == UserRole.CorporateHr || _tenantService.Role == UserRole.Client) && _tenantService.ClientId.HasValue)
        {
            query = query.Where(j => j.ClientId == _tenantService.ClientId.Value);
        }
        // Recruiter: Assigned jobs filter
        else if (_tenantService.Role == UserRole.Recruiter && assignedToMeOnly == true && _tenantService.UserId.HasValue)
        {
            query = query.Where(j => j.OwnerRecruiterId == _tenantService.UserId.Value);
        }

        var jobs = await query
            .Include(j => j.Client)
            .Include(j => j.Skills).ThenInclude(s => s.Skill)
            .Include(j => j.Applications)
            .Select(j => new JobDto(
                j.Id,
                j.ClientId,
                j.Client != null ? j.Client.Name : "Unknown Client",
                j.Title,
                j.Description,
                j.Department,
                j.MinExperienceYears,
                j.MaxExperienceYears,
                j.OpeningsCount,
                j.FilledCount,
                j.OpeningsCount - j.FilledCount > 0 ? j.OpeningsCount - j.FilledCount : 0,
                j.RejectionCount,
                j.RequiresRequirementReview,
                j.LocationCity,
                j.LocationCountry,
                j.IsRemote,
                j.TargetNoticePeriodDays,
                j.CurrencyCode,
                j.MinBudget,
                j.MaxBudget,
                j.MinBudgetNormalized,
                j.MaxBudgetNormalized,
                j.Status,
                j.Skills.Select(s => new JobSkillDto(
                    s.SkillId,
                    s.Skill != null ? s.Skill.Name : "Skill",
                    s.IsMustHave,
                    s.MinYearsRequired
                )).ToList(),
                j.Applications.Count
            ))
            .ToListAsync();

        return Ok(jobs);
    }

    [HttpPost]
    public async Task<ActionResult<JobDto>> CreateJob([FromBody] CreateJobRequest request)
    {
        var job = new Job
        {
            Id = Guid.NewGuid(),
            ClientId = request.ClientId,
            Title = request.Title,
            Description = request.Description,
            Department = request.Department,
            MinExperienceYears = request.MinExperienceYears,
            MaxExperienceYears = request.MaxExperienceYears,
            OpeningsCount = request.OpeningsCount,
            FilledCount = 0,
            LocationCity = request.LocationCity,
            LocationCountry = request.LocationCountry,
            IsRemote = request.IsRemote,
            TargetNoticePeriodDays = request.TargetNoticePeriodDays,
            CurrencyCode = request.CurrencyCode,
            MinBudget = request.MinBudget,
            MaxBudget = request.MaxBudget,
            MinBudgetNormalized = request.MinBudget, // normalized
            MaxBudgetNormalized = request.MaxBudget,
            Status = JobStatus.Open
        };

        foreach (var s in request.Skills)
        {
            job.Skills.Add(new JobSkill
            {
                JobId = job.Id,
                SkillId = s.SkillId,
                IsMustHave = s.IsMustHave,
                MinYearsRequired = s.MinYearsRequired
            });
        }

        _context.Jobs.Add(job);
        await _context.SaveChangesAsync();

        return Ok(new JobDto(
            job.Id,
            job.ClientId,
            "Client",
            job.Title,
            job.Description,
            job.Department,
            job.MinExperienceYears,
            job.MaxExperienceYears,
            job.OpeningsCount,
            job.FilledCount,
            job.RemainingOpenings,
            job.RejectionCount,
            job.RequiresRequirementReview,
            job.LocationCity,
            job.LocationCountry,
            job.IsRemote,
            job.TargetNoticePeriodDays,
            job.CurrencyCode,
            job.MinBudget,
            job.MaxBudget,
            job.MinBudgetNormalized,
            job.MaxBudgetNormalized,
            job.Status,
            request.Skills,
            0
        ));
    }

    [HttpGet("{id}/matches")]
    public async Task<ActionResult<List<CandidateMatchResultDto>>> GetJobMatches(Guid id)
    {
        var job = await _context.Jobs
            .Include(j => j.Skills).ThenInclude(s => s.Skill)
            .Include(j => j.Client)
            .FirstOrDefaultAsync(j => j.Id == id);

        if (job == null)
        {
            return NotFound(new { message = "Job not found" });
        }

        var candidates = await _context.Candidates
            .Include(c => c.Skills).ThenInclude(cs => cs.Skill)
            .ToListAsync();

        var masterSkills = await _context.Skills.ToListAsync();
        var aliases = await _context.SkillAliases.ToListAsync();

        var matches = _matchingService.RankCandidatesForJob(job, candidates, masterSkills, aliases);
        return Ok(matches);
    }
}

