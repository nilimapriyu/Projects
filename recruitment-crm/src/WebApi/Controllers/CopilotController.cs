using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecruitmentCrm.Application.DTOs;
using RecruitmentCrm.Application.Services;
using RecruitmentCrm.Domain.Entities;
using RecruitmentCrm.Infrastructure.Data;

namespace RecruitmentCrm.WebApi.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class CopilotController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IRecruiterCopilotService _copilotService;

    public CopilotController(ApplicationDbContext context, IRecruiterCopilotService copilotService)
    {
        _context = context;
        _copilotService = copilotService;
    }

    [HttpPost("query")]
    public async Task<ActionResult<CopilotQueryResponse>> Query([FromBody] CopilotQueryRequest request)
    {
        var candidates = await _context.Candidates
            .Include(c => c.Skills).ThenInclude(cs => cs.Skill)
            .ToListAsync();

        Job? contextJob = null;
        if (request.ContextJobId.HasValue)
        {
            contextJob = await _context.Jobs
                .Include(j => j.Client)
                .FirstOrDefaultAsync(j => j.Id == request.ContextJobId.Value);
        }
        else
        {
            contextJob = await _context.Jobs.Include(j => j.Client).FirstOrDefaultAsync();
        }

        var response = _copilotService.ProcessQuery(request.Query, candidates, contextJob);
        return Ok(response);
    }
}
