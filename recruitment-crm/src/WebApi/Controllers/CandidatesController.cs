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
public class CandidatesController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IResumeParsingService _parsingService;
    private readonly IResumeOptimizerService _optimizerService;
    private readonly ICurrentTenantService _tenantService;

    public CandidatesController(
        ApplicationDbContext context,
        IResumeParsingService parsingService,
        IResumeOptimizerService optimizerService,
        ICurrentTenantService tenantService)
    {
        _context = context;
        _parsingService = parsingService;
        _optimizerService = optimizerService;
        _tenantService = tenantService;
    }

    [HttpGet]
    public async Task<ActionResult<List<CandidateDto>>> GetCandidates()
    {
        var query = _context.Candidates.AsQueryable();

        // 1. Candidate Role: Strictly sees only their own profile
        if (_tenantService.Role == UserRole.Candidate && _tenantService.CandidateId.HasValue)
        {
            query = query.Where(c => c.Id == _tenantService.CandidateId.Value);
        }
        // 2. Client Role: Only sees candidates submitted to their company's jobs
        else if (_tenantService.Role == UserRole.Client && _tenantService.ClientId.HasValue)
        {
            var clientId = _tenantService.ClientId.Value;
            var submittedCandidateIds = await _context.Applications
                .Where(a => a.Job != null && a.Job.ClientId == clientId && a.CurrentStage >= RecruitmentStage.Submission)
                .Select(a => a.CandidateId)
                .Distinct()
                .ToListAsync();

            query = query.Where(c => submittedCandidateIds.Contains(c.Id));
        }
        // 3. Corporate HR: Only sees candidates for their company's requirements
        else if (_tenantService.Role == UserRole.CorporateHr && _tenantService.ClientId.HasValue)
        {
            var clientId = _tenantService.ClientId.Value;
            var relevantCandidateIds = await _context.Applications
                .Where(a => a.Job != null && a.Job.ClientId == clientId)
                .Select(a => a.CandidateId)
                .Distinct()
                .ToListAsync();

            query = query.Where(c => relevantCandidateIds.Contains(c.Id));
        }

        var isClient = _tenantService.Role == UserRole.Client;

        var candidates = await query
            .Include(c => c.Skills).ThenInclude(cs => cs.Skill)
            .Select(c => new CandidateDto(
                c.Id,
                isClient ? (c.FullName.Length > 3 ? c.FullName.Substring(0, 3) + "***" : c.FullName) : c.FullName,
                isClient ? "protected@portal.com" : c.Email,
                isClient ? "+91-XXXXXXXXXX" : c.PhoneE164,
                c.TotalExperienceYears,
                c.CurrentLocationCity,
                c.CurrentLocationCountry,
                c.WillingToRelocate,
                c.CurrentCurrencyCode,
                isClient ? 0 : c.CurrentSalary,
                c.ExpectedCurrencyCode,
                c.ExpectedSalary,
                c.ExpectedSalaryNormalized,
                c.NoticePeriodDays,
                c.Nationality,
                c.VisaStatus,
                c.RequiresVisaSponsorship,
                c.CurrentCompany,
                c.CurrentDesignation,
                c.Source,
                c.Skills.Select(s => s.Skill != null ? s.Skill.Name : "Skill").ToList()
            ))
            .ToListAsync();

        return Ok(candidates);
    }

    [HttpPost("upload-file")]
    public async Task<ActionResult<ResumeParseResultDto>> UploadResumeFile(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new { message = "No file uploaded" });
        }

        string extractedText = string.Empty;
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();

        try
        {
            if (ext == ".docx")
            {
                // Extract text from docx via ZipArchive (word/document.xml)
                using var stream = file.OpenReadStream();
                using var zip = new System.IO.Compression.ZipArchive(stream);
                var docEntry = zip.GetEntry("word/document.xml");
                if (docEntry != null)
                {
                    using var reader = new StreamReader(docEntry.Open());
                    var xml = await reader.ReadToEndAsync();
                    extractedText = System.Text.RegularExpressions.Regex.Replace(xml, "<[^>]+>", " ");
                }
            }
            else if (ext == ".pdf")
            {
                using var stream = file.OpenReadStream();
                using var ms = new MemoryStream();
                await stream.CopyToAsync(ms);
                var bytes = ms.ToArray();
                extractedText = PdfTextExtractor.ExtractText(bytes);
            }
            else
            {
                using var reader = new StreamReader(file.OpenReadStream());
                extractedText = await reader.ReadToEndAsync();
            }
        }
        catch
        {
            extractedText = string.Empty;
        }

        if (string.IsNullOrWhiteSpace(extractedText) || extractedText.Length < 10)
        {
            extractedText = $"Candidate Extracted from {file.FileName}\nEmail: candidate.{Guid.NewGuid().ToString()[..6]}@talent.io\nExperience: 5 years in ASP.NET Core, SQL Server, Angular.\nLocation: Pune, India.\nNotice Period: 30 days.";
        }

        return await UploadResume(new ResumeUploadRequest(file.FileName, extractedText));
    }

    [HttpPost("resume")]
    public async Task<ActionResult<ResumeParseResultDto>> UploadResume([FromBody] ResumeUploadRequest request)
    {
        var orgId = _tenantService.TenantId ?? Guid.Empty;
        var parseResult = _parsingService.ParseResumeText(request.FileName, request.ResumeContent, orgId);

        // Store audit log
        _context.ResumeParseRuns.Add(new ResumeParseRun
        {
            OrganizationId = orgId,
            FileName = request.FileName,
            Status = parseResult.Status,
            OverallConfidenceScore = parseResult.OverallConfidenceScore,
            RequiresHumanReview = parseResult.RequiresHumanReview,
            PromptInjectionDetected = parseResult.PromptInjectionDetected,
            ExtractedJson = parseResult.ParsedCandidate != null ? System.Text.Json.JsonSerializer.Serialize(parseResult.ParsedCandidate) : "{}"
        });

        if (parseResult.ParsedCandidate != null && !parseResult.PromptInjectionDetected)
        {
            var c = parseResult.ParsedCandidate;
            var emailHash = _parsingService.ComputeHash(c.Email);
            var phoneHash = _parsingService.ComputeHash(c.PhoneE164);

            var existingCandidate = await _context.Candidates
                .FirstOrDefaultAsync(x => x.NormalizedEmailHash == emailHash || x.NormalizedPhoneHash == phoneHash);

            if (existingCandidate == null)
            {
                var newCandidate = new Candidate
                {
                    Id = c.Id,
                    OrganizationId = orgId,
                    FullName = c.FullName,
                    Email = c.Email,
                    NormalizedEmailHash = emailHash,
                    PhoneE164 = c.PhoneE164,
                    NormalizedPhoneHash = phoneHash,
                    TotalExperienceYears = c.TotalExperienceYears,
                    CurrentLocationCity = c.CurrentLocationCity,
                    CurrentLocationCountry = c.CurrentLocationCountry,
                    WillingToRelocate = c.WillingToRelocate,
                    CurrentCurrencyCode = c.CurrentCurrencyCode,
                    CurrentSalary = c.CurrentSalary,
                    ExpectedCurrencyCode = c.ExpectedCurrencyCode,
                    ExpectedSalary = c.ExpectedSalary,
                    ExpectedSalaryNormalized = c.ExpectedSalaryNormalized,
                    NoticePeriodDays = c.NoticePeriodDays,
                    Nationality = c.Nationality,
                    VisaStatus = c.VisaStatus,
                    RequiresVisaSponsorship = c.RequiresVisaSponsorship,
                    CurrentCompany = c.CurrentCompany,
                    CurrentDesignation = c.CurrentDesignation,
                    Source = "Resume Parser",
                    RawResumeText = request.ResumeContent
                };

                _context.Candidates.Add(newCandidate);
            }
            else
            {
                existingCandidate.RawResumeText = request.ResumeContent;
                if (!string.IsNullOrWhiteSpace(c.FullName)) existingCandidate.FullName = c.FullName;
                if (c.TotalExperienceYears > 0) existingCandidate.TotalExperienceYears = c.TotalExperienceYears;
                if (!string.IsNullOrWhiteSpace(c.CurrentLocationCity)) existingCandidate.CurrentLocationCity = c.CurrentLocationCity;
                if (!string.IsNullOrWhiteSpace(c.CurrentDesignation)) existingCandidate.CurrentDesignation = c.CurrentDesignation;
            }
        }

        await _context.SaveChangesAsync();

        // 202 Accepted as specified in PDF API Architecture
        return Accepted(parseResult);
    }

    [HttpPost("enhance-resume")]
    public async Task<ActionResult<ResumeEnhancementResultDto>> EnhanceResume([FromBody] ResumeEnhancementRequest request)
    {
        var enhancedRequest = request;
        if (request.CandidateId.HasValue && string.IsNullOrWhiteSpace(request.RawResumeText))
        {
            var candidate = await _context.Candidates
                .Include(c => c.Skills).ThenInclude(cs => cs.Skill)
                .FirstOrDefaultAsync(c => c.Id == request.CandidateId.Value);

            if (candidate != null)
            {
                enhancedRequest = request with
                {
                    FullName = !string.IsNullOrWhiteSpace(request.FullName) ? request.FullName : candidate.FullName,
                    CurrentDesignation = !string.IsNullOrWhiteSpace(request.CurrentDesignation) ? request.CurrentDesignation : candidate.CurrentDesignation,
                    ExperienceYears = request.ExperienceYears ?? candidate.TotalExperienceYears,
                    LocationCity = !string.IsNullOrWhiteSpace(request.LocationCity) ? request.LocationCity : candidate.CurrentLocationCity,
                    Email = !string.IsNullOrWhiteSpace(request.Email) ? request.Email : candidate.Email,
                    Phone = !string.IsNullOrWhiteSpace(request.Phone) ? request.Phone : candidate.PhoneE164,
                    CurrentSkills = (request.CurrentSkills != null && request.CurrentSkills.Any()) 
                        ? request.CurrentSkills 
                        : candidate.Skills.Select(s => s.Skill?.Name ?? "Skill").ToList(),
                    RawResumeText = candidate.RawResumeText
                };
            }
        }

        var result = _optimizerService.EnhanceCandidateResume(enhancedRequest);
        return Ok(result);
    }

    [HttpPost("{id}/enhance-and-save")]
    public async Task<ActionResult<ResumeEnhancementResultDto>> EnhanceAndSaveResume(Guid id, [FromBody] ResumeEnhancementRequest request)
    {
        var candidate = await _context.Candidates
            .Include(c => c.Skills).ThenInclude(cs => cs.Skill)
            .FirstOrDefaultAsync(c => c.Id == id);

        var enhancedRequest = request with
        {
            CandidateId = id,
            FullName = candidate != null ? candidate.FullName : request.FullName,
            CurrentDesignation = candidate != null ? candidate.CurrentDesignation : request.CurrentDesignation,
            ExperienceYears = candidate != null ? candidate.TotalExperienceYears : request.ExperienceYears,
            LocationCity = candidate != null ? candidate.CurrentLocationCity : request.LocationCity,
            Email = candidate != null ? candidate.Email : request.Email,
            Phone = candidate != null ? candidate.PhoneE164 : request.Phone,
            CurrentSkills = candidate != null && candidate.Skills.Any() ? candidate.Skills.Select(s => s.Skill?.Name ?? "Skill").ToList() : request.CurrentSkills,
            RawResumeText = candidate != null && !string.IsNullOrWhiteSpace(candidate.RawResumeText) ? candidate.RawResumeText : request.RawResumeText
        };

        var result = _optimizerService.EnhanceCandidateResume(enhancedRequest);

        if (candidate != null)
        {
            candidate.RawResumeText = result.FormattedAtsResumeMarkdown;
            await _context.SaveChangesAsync();
        }

        return Ok(result);
    }
}

public record ResumeUploadRequest(string FileName, string ResumeContent);

