using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecruitmentCrm.Application.Common;
using RecruitmentCrm.Application.DTOs;
using RecruitmentCrm.Domain.Entities;
using RecruitmentCrm.Domain.Enums;
using RecruitmentCrm.Infrastructure.Data;
using JobApplication = RecruitmentCrm.Domain.Entities.Application;

namespace RecruitmentCrm.WebApi.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class ApplicationsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ICurrentTenantService _tenantService;

    public ApplicationsController(ApplicationDbContext context, ICurrentTenantService tenantService)
    {
        _context = context;
        _tenantService = tenantService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ApplicationDto>>> GetApplications([FromQuery] Guid? jobId = null)
    {
        var query = _context.Applications
            .Include(a => a.Job).ThenInclude(j => j!.Client)
            .Include(a => a.Candidate)
            .AsQueryable();

        // 1. Candidate: Only their own applications
        if (_tenantService.Role == UserRole.Candidate && _tenantService.CandidateId.HasValue)
        {
            query = query.Where(a => a.CandidateId == _tenantService.CandidateId.Value);
        }
        // 2. Client: Only submitted candidates for their company's jobs
        else if (_tenantService.Role == UserRole.Client && _tenantService.ClientId.HasValue)
        {
            var clientId = _tenantService.ClientId.Value;
            query = query.Where(a => a.Job != null && a.Job.ClientId == clientId && a.CurrentStage >= RecruitmentStage.Submission);
        }
        // 3. Corporate HR: Candidates for their company's jobs
        else if (_tenantService.Role == UserRole.CorporateHr && _tenantService.ClientId.HasValue)
        {
            var clientId = _tenantService.ClientId.Value;
            query = query.Where(a => a.Job != null && a.Job.ClientId == clientId);
        }

        if (jobId.HasValue)
        {
            query = query.Where(a => a.JobId == jobId.Value);
        }

        var isClient = _tenantService.Role == UserRole.Client;

        var list = await query.Select(a => new ApplicationDto(
            a.Id,
            a.JobId,
            a.Job != null ? a.Job.Title : "Job",
            a.Job != null && a.Job.Client != null ? a.Job.Client.Name : "Client",
            a.CandidateId,
            a.Candidate != null ? (isClient ? (a.Candidate.FullName.Length > 3 ? a.Candidate.FullName.Substring(0, 3) + "***" : a.Candidate.FullName) : a.Candidate.FullName) : "Candidate",
            a.Candidate != null ? (isClient ? "protected@portal.com" : a.Candidate.Email) : "",
            a.Candidate != null ? a.Candidate.TotalExperienceYears : 0,
            a.CurrentStage,
            a.Status,
            a.RejectionReason,
            a.MatchScore,
            a.ConsentGranted,
            a.ConsentGrantedAtUtc,
            a.TelephonicScreeningPassed,
            a.SlaStatus,
            a.ProfileViewCount,
            a.CreatedAtUtc
        )).ToListAsync();

        return Ok(list);
    }

    [HttpPost]
    public async Task<ActionResult<ApplicationDto>> CreateApplication([FromBody] CreateApplicationRequest request)
    {
        var existing = await _context.Applications
            .FirstOrDefaultAsync(a => a.JobId == request.JobId && a.CandidateId == request.CandidateId);

        if (existing != null)
        {
            return Conflict(new { message = "Candidate already has an active application for this job." });
        }

        var app = new JobApplication
        {
            Id = Guid.NewGuid(),
            JobId = request.JobId,
            CandidateId = request.CandidateId,
            CurrentStage = request.InitialStage,
            Status = ApplicationStatus.Shortlisted,
            MatchScore = 85.0m
        };

        _context.Applications.Add(app);

        // Auto-create Activity log
        _context.Activities.Add(new Activity
        {
            OrganizationId = app.OrganizationId,
            EntityType = "Application",
            EntityId = app.Id,
            ActivityType = ActivityType.StageChange,
            Title = "Application Created",
            Description = $"Candidate mapped to Job at stage '{request.InitialStage}'."
        });

        await _context.SaveChangesAsync();

        var job = await _context.Jobs.Include(j => j.Client).FirstOrDefaultAsync(j => j.Id == request.JobId);
        var candidate = await _context.Candidates.FirstOrDefaultAsync(c => c.Id == request.CandidateId);

        return Ok(new ApplicationDto(
            app.Id,
            app.JobId,
            job?.Title ?? "Job",
            job?.Client?.Name ?? "Client",
            app.CandidateId,
            candidate?.FullName ?? "Candidate",
            candidate?.Email ?? "",
            candidate?.TotalExperienceYears ?? 0,
            app.CurrentStage,
            app.Status,
            null,
            app.MatchScore,
            app.ConsentGranted,
            app.ConsentGrantedAtUtc,
            app.TelephonicScreeningPassed,
            app.SlaStatus,
            app.ProfileViewCount,
            app.CreatedAtUtc
        ));
    }

    [HttpPatch("{id}/stage")]
    public async Task<ActionResult<ApplicationDto>> UpdateStage(Guid id, [FromBody] UpdateApplicationStageRequest request)
    {
        var app = await _context.Applications
            .Include(a => a.Job).ThenInclude(j => j!.Client)
            .Include(a => a.Candidate)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (app == null)
        {
            return NotFound(new { message = "Application not found" });
        }

        // Phase 2: Candidate Consent Validation before Client Submission
        if ((request.NewStage == RecruitmentStage.Submission || request.NewStatus == ApplicationStatus.Submitted) && !app.ConsentGranted)
        {
            return BadRequest(new
            {
                message = "Candidate DPDP consent is required before profile can be submitted to client.",
                consentGranted = false
            });
        }

        if (request.NewStage == RecruitmentStage.Submission && !app.ClientSubmissionDateUtc.HasValue)
        {
            app.ClientSubmissionDateUtc = DateTime.UtcNow;
            app.LastClientActivityDateUtc = DateTime.UtcNow;
        }

        var oldStage = app.CurrentStage;
        app.CurrentStage = request.NewStage;
        app.Status = request.NewStatus;
        app.RejectionReason = request.RejectionReason;

        // Stage history row
        _context.ApplicationStageHistories.Add(new ApplicationStageHistory
        {
            OrganizationId = app.OrganizationId,
            ApplicationId = app.Id,
            FromStage = oldStage,
            ToStage = request.NewStage,
            ChangedByUserId = app.OwnerRecruiterId,
            Comments = request.Comments ?? $"Stage advanced from {oldStage} to {request.NewStage}"
        });

        // Activity log
        _context.Activities.Add(new Activity
        {
            OrganizationId = app.OrganizationId,
            EntityType = "Application",
            EntityId = app.Id,
            ActivityType = ActivityType.StageChange,
            Title = $"Stage Changed to {request.NewStage}",
            Description = $"Application for {app.Candidate?.FullName} transitioned to {request.NewStage}. Status: {request.NewStatus}. {request.Comments}"
        });

        // 1. Loop limits: Track rejections (max 3 rejections triggers Job Requirement Review)
        if (request.NewStatus == ApplicationStatus.Rejected && app.Job != null)
        {
            app.Job.RejectionCount++;
            if (app.Job.RejectionCount >= 3)
            {
                app.Job.RequiresRequirementReview = true;
                _context.Activities.Add(new Activity
                {
                    OrganizationId = app.OrganizationId,
                    EntityType = "Job",
                    EntityId = app.Job.Id,
                    ActivityType = ActivityType.SystemAlert,
                    Title = "⚠️ Job Requirement Review Triggered",
                    Description = $"Job '{app.Job.Title}' has reached 3 candidate rejections ({app.Job.RejectionCount} total). Requirement review triggered for Agency Admin & Hiring Manager."
                });
            }
        }

        // 2. New End States activity tagging
        if (request.NewStatus == ApplicationStatus.CandidateNoShow ||
            request.NewStatus == ApplicationStatus.OfferDeclined ||
            request.NewStatus == ApplicationStatus.NotJoined ||
            request.NewStatus == ApplicationStatus.Ghosted)
        {
            _context.Activities.Add(new Activity
            {
                OrganizationId = app.OrganizationId,
                EntityType = "Application",
                EntityId = app.Id,
                ActivityType = ActivityType.SystemAlert,
                Title = $"Pipeline End State: {request.NewStatus}",
                Description = $"Application for {app.Candidate?.FullName ?? "Candidate"} reached end state '{request.NewStatus}'. Reason: {request.RejectionReason ?? request.Comments ?? "None provided"}. Opening released for sourcing."
            });
        }

        // 3. Multi-opening handling: Auto-close job if all openings are filled
        if ((request.NewStatus == ApplicationStatus.Placed || request.NewStage == RecruitmentStage.ClosureInvoicing) 
            && app.Status != ApplicationStatus.Placed && app.Job != null)
        {
            app.Job.FilledCount++;
            if (app.Job.FilledCount >= app.Job.OpeningsCount)
            {
                app.Job.Status = JobStatus.Filled;
                _context.Activities.Add(new Activity
                {
                    OrganizationId = app.OrganizationId,
                    EntityType = "Job",
                    EntityId = app.Job.Id,
                    ActivityType = ActivityType.StageChange,
                    Title = "Job Auto-Closed (Filled)",
                    Description = $"Job '{app.Job.Title}' auto-closed as all {app.Job.OpeningsCount} openings are filled ({app.Job.FilledCount}/{app.Job.OpeningsCount})."
                });
            }
        }

        await _context.SaveChangesAsync();

        return Ok(new ApplicationDto(
            app.Id,
            app.JobId,
            app.Job?.Title ?? "Job",
            app.Job?.Client?.Name ?? "Client",
            app.CandidateId,
            app.Candidate?.FullName ?? "Candidate",
            app.Candidate?.Email ?? "",
            app.Candidate?.TotalExperienceYears ?? 0,
            app.CurrentStage,
            app.Status,
            app.RejectionReason,
            app.MatchScore,
            app.ConsentGranted,
            app.ConsentGrantedAtUtc,
            app.TelephonicScreeningPassed,
            app.SlaStatus,
            app.ProfileViewCount,
            app.CreatedAtUtc
        ));
    }

    // ==========================================
    // Phase 2: Candidate Consent Endpoint
    // ==========================================
    [HttpPost("{id}/grant-consent")]
    public async Task<ActionResult> GrantCandidateConsent(Guid id, [FromBody] GrantConsentRequest request)
    {
        var app = await _context.Applications
            .Include(a => a.Candidate)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (app == null) return NotFound(new { message = "Application not found" });

        app.ConsentGranted = true;
        app.ConsentGrantedAtUtc = DateTime.UtcNow;
        app.ConsentIpAddress = request.IpAddress ?? "127.0.0.1";
        app.ConsentChannel = request.Channel ?? "Portal";

        // Auto-advance stage to Submission if telephonic screening is already cleared
        if (app.TelephonicScreeningPassed == true || app.CurrentStage < RecruitmentStage.Submission)
        {
            app.CurrentStage = RecruitmentStage.Submission;
            app.Status = ApplicationStatus.Submitted;
            if (!app.ClientSubmissionDateUtc.HasValue)
            {
                app.ClientSubmissionDateUtc = DateTime.UtcNow;
                app.LastClientActivityDateUtc = DateTime.UtcNow;
            }
        }

        _context.Activities.Add(new Activity
        {
            OrganizationId = app.OrganizationId,
            EntityType = "Application",
            EntityId = app.Id,
            ActivityType = ActivityType.StageChange,
            Title = "Candidate DPDP Consent Granted",
            Description = $"Candidate {app.Candidate?.FullName} granted consent via {app.ConsentChannel} (IP: {app.ConsentIpAddress}). Profile unlocked for client submission."
        });

        await _context.SaveChangesAsync();
        return Ok(new
        {
            message = "Candidate consent granted and timestamp logged.",
            consentGranted = true,
            timestampUtc = app.ConsentGrantedAtUtc,
            ipAddress = app.ConsentIpAddress
        });
    }

    // ==========================================
    // Phase 2: Telephonic Screening Endpoint
    // ==========================================
    [HttpPost("{id}/telephonic-screening")]
    public async Task<ActionResult> RecordTelephonicScreening(Guid id, [FromBody] TelephonicScreeningRequest request)
    {
        var app = await _context.Applications
            .Include(a => a.Candidate)
            .Include(a => a.Job)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (app == null) return NotFound(new { message = "Application not found" });

        app.TelephonicScreeningPassed = request.Passed;
        app.TelephonicScreeningNotes = request.Notes;
        app.TelephonicScreenedAtUtc = DateTime.UtcNow;

        if (request.Passed)
        {
            app.Status = ApplicationStatus.ConsentPending;
            app.CurrentStage = RecruitmentStage.Submission;
            _context.Activities.Add(new Activity
            {
                OrganizationId = app.OrganizationId,
                EntityType = "Application",
                EntityId = app.Id,
                ActivityType = ActivityType.Call,
                Title = "Telephonic Screening Cleared",
                Description = $"Candidate {app.Candidate?.FullName} cleared telephonic screening. Notes: {request.Notes}. Moving to Consent Verification."
            });
        }
        else
        {
            app.Status = ApplicationStatus.Rejected;
            app.RejectionReason = $"Telephonic screening failed: {request.Notes}";
            if (app.Job != null)
            {
                app.Job.RejectionCount++;
                if (app.Job.RejectionCount >= 3)
                {
                    app.Job.RequiresRequirementReview = true;
                }
            }
            _context.Activities.Add(new Activity
            {
                OrganizationId = app.OrganizationId,
                EntityType = "Application",
                EntityId = app.Id,
                ActivityType = ActivityType.Call,
                Title = "Telephonic Screening Failed",
                Description = $"Candidate {app.Candidate?.FullName} did not pass telephonic screening. Reason: {request.Notes}."
            });
        }

        await _context.SaveChangesAsync();
        return Ok(new
        {
            message = request.Passed ? "Screening cleared. Awaiting consent." : "Screening failed. Candidate rejected.",
            passed = request.Passed,
            status = app.Status
        });
    }

    // ==========================================
    // Phase 2: Strong Masking & Profile View Tracking
    // ==========================================
    [HttpGet("{id}/masked-profile")]
    public async Task<ActionResult<MaskedProfileDto>> GetMaskedProfile(Guid id)
    {
        var app = await _context.Applications
            .Include(a => a.Candidate).ThenInclude(c => c!.Skills).ThenInclude(cs => cs.Skill)
            .Include(a => a.Job)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (app == null || app.Candidate == null) return NotFound(new { message = "Profile not found" });

        var c = app.Candidate;

        // Strong Masking
        var nameParts = c.FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var maskedName = nameParts.Length > 1 
            ? $"{nameParts[0][0]}. {nameParts[^1][0]}." 
            : (c.FullName.Length > 2 ? c.FullName.Substring(0, 2) + "***" : "C***");

        var maskedCompany = !string.IsNullOrEmpty(c.CurrentLocationCity)
            ? $"Top MNC in {c.CurrentLocationCity}"
            : "Leading Technology Enterprise";

        // Dynamic Watermark
        var watermarkToken = Guid.NewGuid().ToString("N");
        var viewerName = _tenantService.Role == UserRole.Client ? "Client Reviewer" : "Internal Reviewer";
        var watermarkText = $"CONFIDENTIAL ATS WATERMARK • VIEWED BY {viewerName} ON {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC • TOKEN: {watermarkToken.Substring(0, 8)}";

        // Audit Profile View
        app.ProfileViewCount++;
        app.LastClientActivityDateUtc = DateTime.UtcNow;

        _context.ProfileViewLogs.Add(new ProfileViewLog
        {
            Id = Guid.NewGuid(),
            OrganizationId = app.OrganizationId,
            ApplicationId = app.Id,
            CandidateId = c.Id,
            ViewedByUserId = _tenantService.UserId ?? Guid.Empty,
            ViewerRole = _tenantService.Role.ToString(),
            ViewedAtUtc = DateTime.UtcNow,
            ViewerIpAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1",
            WatermarkToken = watermarkToken
        });

        await _context.SaveChangesAsync();

        var skills = c.Skills.Select(s => s.Skill?.Name ?? "Skill").ToList();

        return Ok(new MaskedProfileDto(
            app.Id,
            c.Id,
            maskedName,
            maskedCompany,
            c.TotalExperienceYears,
            c.CurrentLocationCity,
            c.CurrentLocationCountry,
            c.ExpectedSalary,
            c.ExpectedCurrencyCode,
            c.NoticePeriodDays,
            skills,
            app.MatchScore,
            watermarkText,
            watermarkToken,
            app.ProfileViewCount,
            "Interviews must be scheduled exclusively through platform video links. Direct exchange of contact details is strictly prohibited."
        ));
    }

    // ==========================================
    // Phase 2: SLA Timers (3 Days Reminder / 5 Days Escalation)
    // ==========================================
    [HttpPost("check-slas")]
    public async Task<ActionResult> CheckSlas()
    {
        var submittedApps = await _context.Applications
            .Include(a => a.Candidate)
            .Include(a => a.Job).ThenInclude(j => j!.Client)
            .Where(a => a.CurrentStage == RecruitmentStage.Submission || a.Status == ApplicationStatus.Submitted)
            .ToListAsync();

        var now = DateTime.UtcNow;
        var remindersCount = 0;
        var escalationsCount = 0;

        foreach (var app in submittedApps)
        {
            var baseDate = app.LastClientActivityDateUtc ?? app.ClientSubmissionDateUtc ?? app.CreatedAtUtc;
            var daysInactive = (now - baseDate).Days;

            if (daysInactive >= 5 && app.SlaStatus != SlaStatus.EscalatedToAdmin_5Days)
            {
                app.SlaStatus = SlaStatus.EscalatedToAdmin_5Days;
                escalationsCount++;
                _context.Activities.Add(new Activity
                {
                    OrganizationId = app.OrganizationId,
                    EntityType = "Application",
                    EntityId = app.Id,
                    ActivityType = ActivityType.SystemAlert,
                    Title = "🚨 SLA Escalated to Admin (5+ Days Inactive)",
                    Description = $"Client '{app.Job?.Client?.Name}' has taken no action on {app.Candidate?.FullName} for {daysInactive} days. Escalated to Agency Admin."
                });
            }
            else if (daysInactive >= 3 && daysInactive < 5 && app.SlaStatus == SlaStatus.OnTrack)
            {
                app.SlaStatus = SlaStatus.ReminderSent_3Days;
                remindersCount++;
                _context.Activities.Add(new Activity
                {
                    OrganizationId = app.OrganizationId,
                    EntityType = "Application",
                    EntityId = app.Id,
                    ActivityType = ActivityType.SystemAlert,
                    Title = "⏰ SLA Reminder Sent (3+ Days Inactive)",
                    Description = $"Profile review for {app.Candidate?.FullName} has been pending with client for {daysInactive} days. Automated reminder dispatched."
                });
            }
        }

        await _context.SaveChangesAsync();
        return Ok(new
        {
            scannedCount = submittedApps.Count,
            remindersSent = remindersCount,
            escalationsSent = escalationsCount
        });
    }

    // ==========================================
    // Phase 2: Parallel BGV Results & Minor Discrepancy
    // ==========================================
    [HttpPost("{id}/bgv-result")]
    public async Task<ActionResult> SubmitBgvResult(Guid id, [FromBody] BgvResultRequest request)
    {
        var app = await _context.Applications
            .Include(a => a.Candidate)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (app == null) return NotFound(new { message = "Application not found" });

        if (request.Status == BgvStatus.MinorDiscrepancy)
        {
            app.Status = ApplicationStatus.BgvMinorDiscrepancy;
            _context.Activities.Add(new Activity
            {
                OrganizationId = app.OrganizationId,
                EntityType = "Application",
                EntityId = app.Id,
                ActivityType = ActivityType.SystemAlert,
                Title = "⚠️ BGV Minor Discrepancy Detected",
                Description = $"BGV check for {app.Candidate?.FullName} returned minor discrepancy: {request.Notes}. Awaiting Client hiring manager decision."
            });
        }
        else if (request.Status == BgvStatus.Verified)
        {
            app.Status = ApplicationStatus.OfferAccepted;
            _context.Activities.Add(new Activity
            {
                OrganizationId = app.OrganizationId,
                EntityType = "Application",
                EntityId = app.Id,
                ActivityType = ActivityType.StageChange,
                Title = "BGV Verification Passed",
                Description = $"All background checks for {app.Candidate?.FullName} passed successfully. Candidate ready for Day 1 Joining."
            });
        }
        else if (request.Status == BgvStatus.Failed)
        {
            app.Status = ApplicationStatus.Rejected;
            app.RejectionReason = $"BGV Failed: {request.Notes}";
            _context.Activities.Add(new Activity
            {
                OrganizationId = app.OrganizationId,
                EntityType = "Application",
                EntityId = app.Id,
                ActivityType = ActivityType.SystemAlert,
                Title = "❌ BGV Check Failed (Offer Revoked)",
                Description = $"Major discrepancy/fraud detected for {app.Candidate?.FullName}. Offer revoked. Reason: {request.Notes}."
            });
        }

        await _context.SaveChangesAsync();
        return Ok(new { message = "BGV result updated", status = app.Status, bgvStatus = request.Status });
    }

    [HttpPost("{id}/client-bgv-decision")]
    public async Task<ActionResult> ClientBgvDecision(Guid id, [FromBody] ClientBgvDecisionRequest request)
    {
        var app = await _context.Applications
            .Include(a => a.Candidate)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (app == null) return NotFound(new { message = "Application not found" });

        if (request.AcceptAndProceed)
        {
            app.Status = ApplicationStatus.OfferAccepted;
            _context.Activities.Add(new Activity
            {
                OrganizationId = app.OrganizationId,
                EntityType = "Application",
                EntityId = app.Id,
                ActivityType = ActivityType.StageChange,
                Title = "Client Approved Minor BGV Discrepancy",
                Description = $"Client reviewed and formally accepted the BGV discrepancy for {app.Candidate?.FullName}. Notes: {request.Notes}. Proceeding to Day 1 Joining."
            });
        }
        else
        {
            app.Status = ApplicationStatus.Rejected;
            app.RejectionReason = $"Client rejected BGV discrepancy: {request.Notes}";
            _context.Activities.Add(new Activity
            {
                OrganizationId = app.OrganizationId,
                EntityType = "Application",
                EntityId = app.Id,
                ActivityType = ActivityType.SystemAlert,
                Title = "Client Revoked Offer on BGV Discrepancy",
                Description = $"Client declined to override BGV discrepancy for {app.Candidate?.FullName}. Offer revoked."
            });
        }

        await _context.SaveChangesAsync();
        return Ok(new { message = "Client BGV decision recorded", status = app.Status });
    }

    // ==========================================
    // Automated Process Pipeline Engine
    // Automatically advances candidates across the 12 stages based on process triggers
    // ==========================================
    [HttpPost("auto-advance-pipeline")]
    public async Task<ActionResult> AutoAdvancePipeline([FromQuery] Guid? jobId = null)
    {
        var query = _context.Applications
            .Include(a => a.Candidate)
            .Include(a => a.Job).ThenInclude(j => j!.Client)
            .Include(a => a.Offers)
            .Where(a => a.Status != ApplicationStatus.Rejected && 
                        a.Status != ApplicationStatus.CandidateNoShow && 
                        a.Status != ApplicationStatus.OfferDeclined && 
                        a.Status != ApplicationStatus.NotJoined && 
                        a.Status != ApplicationStatus.Ghosted)
            .AsQueryable();

        if (jobId.HasValue)
        {
            query = query.Where(a => a.JobId == jobId.Value);
        }

        var apps = await query.ToListAsync();
        var placedAppIds = await _context.Placements.Select(p => p.ApplicationId).ToListAsync();

        var advancedCount = 0;
        var messages = new List<string>();

        foreach (var app in apps)
        {
            var oldStage = app.CurrentStage;
            var changed = false;

            // Rule 1: High Fit Score (>= 75%) Sourced candidates -> Auto-Advance to Matching & Shortlist (Stage 6)
            if (app.CurrentStage < RecruitmentStage.MatchingShortlist && app.MatchScore >= 75.0m)
            {
                app.CurrentStage = RecruitmentStage.MatchingShortlist;
                app.Status = ApplicationStatus.Shortlisted;
                changed = true;
                messages.Add($"⚡ {app.Candidate?.FullName}: Auto-Shortlisted (Fit score {app.MatchScore:F0}% >= 75%) -> Stage 6 (Matching + Shortlist)");
            }
            // Rule 2: Telephonic Screening Cleared & Consent Granted -> Auto-Advance to Client Submission (Stage 7)
            else if (app.CurrentStage == RecruitmentStage.MatchingShortlist && app.TelephonicScreeningPassed == true && app.ConsentGranted)
            {
                app.CurrentStage = RecruitmentStage.Submission;
                app.Status = ApplicationStatus.Submitted;
                if (!app.ClientSubmissionDateUtc.HasValue)
                {
                    app.ClientSubmissionDateUtc = DateTime.UtcNow;
                    app.LastClientActivityDateUtc = DateTime.UtcNow;
                }
                changed = true;
                messages.Add($"⚡ {app.Candidate?.FullName}: Screening passed & DPDP Consent verified -> Stage 7 (Client Submission)");
            }
            // Rule 3: Client Viewed Profile -> Auto-Advance to Interview Stage (Stage 8)
            else if (app.CurrentStage == RecruitmentStage.Submission && app.ProfileViewCount > 0)
            {
                app.CurrentStage = RecruitmentStage.ScreeningInterview;
                app.Status = ApplicationStatus.InterviewScheduled;
                changed = true;
                messages.Add($"⚡ {app.Candidate?.FullName}: Masked profile viewed by Client -> Stage 8 (Screening & Interview)");
            }
            // Rule 4: Active Approved Offer Exists -> Auto-Advance to Offer & Negotiation (Stage 9)
            else if (app.CurrentStage == RecruitmentStage.ScreeningInterview && app.Offers.Any(o => o.IsAdminApproved || o.Status == OfferStatus.AdminApproved || o.Status == OfferStatus.Sent))
            {
                app.CurrentStage = RecruitmentStage.OfferNegotiation;
                app.Status = ApplicationStatus.OfferExtended;
                changed = true;
                messages.Add($"⚡ {app.Candidate?.FullName}: Admin-Approved Offer Extended -> Stage 9 (Offer + Negotiation)");
            }
            // Rule 5: Offer Accepted -> Auto-Advance to Joining & BGV (Stage 10)
            else if (app.CurrentStage == RecruitmentStage.OfferNegotiation && app.Offers.Any(o => o.Status == OfferStatus.Accepted))
            {
                app.CurrentStage = RecruitmentStage.JoiningBgv;
                app.Status = ApplicationStatus.OfferAccepted;
                changed = true;
                messages.Add($"⚡ {app.Candidate?.FullName}: Offer Accepted & Relieving Docs Signed -> Stage 10 (Joining + BGV)");
            }
            // Rule 6: Placement Logged -> Auto-Advance to Closure & Invoicing (Stage 11)
            else if (app.CurrentStage == RecruitmentStage.JoiningBgv && placedAppIds.Contains(app.Id))
            {
                app.CurrentStage = RecruitmentStage.ClosureInvoicing;
                app.Status = ApplicationStatus.Placed;
                changed = true;
                messages.Add($"⚡ {app.Candidate?.FullName}: Day 1 Joined & Guarantee Timer Active -> Stage 11 (Closure -> Invoicing)");

                // Sync job openings
                if (app.Job != null && app.Job.FilledCount >= app.Job.OpeningsCount)
                {
                    app.Job.Status = JobStatus.Filled;
                }
            }

            if (changed)
            {
                advancedCount++;
                _context.ApplicationStageHistories.Add(new ApplicationStageHistory
                {
                    OrganizationId = app.OrganizationId,
                    ApplicationId = app.Id,
                    FromStage = oldStage,
                    ToStage = app.CurrentStage,
                    ChangedByUserId = app.OwnerRecruiterId,
                    Comments = $"Auto-advanced by Automated Process Engine from {oldStage} to {app.CurrentStage}"
                });

                _context.Activities.Add(new Activity
                {
                    OrganizationId = app.OrganizationId,
                    EntityType = "Application",
                    EntityId = app.Id,
                    ActivityType = ActivityType.StageChange,
                    Title = $"⚡ Auto-Advanced to {app.CurrentStage}",
                    Description = $"Automated Process Engine moved {app.Candidate?.FullName} to {app.CurrentStage} according to process progression rules."
                });
            }
        }

        if (advancedCount > 0)
        {
            await _context.SaveChangesAsync();
        }

        return Ok(new
        {
            count = advancedCount,
            totalScanned = apps.Count,
            messages
        });
    }
}
