using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecruitmentCrm.Application.Common;
using RecruitmentCrm.Application.DTOs;
using RecruitmentCrm.Domain.Entities;
using RecruitmentCrm.Domain.Enums;
using RecruitmentCrm.Infrastructure.Data;

namespace RecruitmentCrm.WebApi.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class OffersController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ICurrentTenantService _tenantService;

    public OffersController(ApplicationDbContext context, ICurrentTenantService tenantService)
    {
        _context = context;
        _tenantService = tenantService;
    }

    [HttpGet]
    public async Task<ActionResult<List<OfferDto>>> GetOffers([FromQuery] Guid? applicationId = null)
    {
        var query = _context.Offers.AsQueryable();

        if (applicationId.HasValue)
        {
            query = query.Where(o => o.ApplicationId == applicationId.Value);
        }

        var list = await query
            .OrderByDescending(o => o.CreatedAtUtc)
            .Select(o => new OfferDto(
                o.Id,
                o.ApplicationId,
                o.OfferedCtc,
                o.CurrencyCode,
                o.OfferedCtcNormalized,
                o.JoiningDateUtc,
                o.RevisionNumber,
                o.MaxRevisionLimit,
                o.Status,
                o.RequiresAdminApproval,
                o.IsAdminApproved,
                o.AdminApprovedByUserId,
                o.AdminApprovalDateUtc,
                o.AdminRejectionReason,
                o.Notes,
                o.CreatedAtUtc
            ))
            .ToListAsync();

        return Ok(list);
    }

    [HttpPost]
    public async Task<ActionResult<OfferDto>> CreateOffer([FromBody] CreateOfferRequest request)
    {
        var app = await _context.Applications
            .Include(a => a.Job)
            .Include(a => a.Candidate)
            .FirstOrDefaultAsync(a => a.Id == request.ApplicationId);

        if (app == null)
        {
            return NotFound(new { message = "Application not found" });
        }

        // Budget Guardrail Validation (Offered CTC must stay within approved budget)
        if (app.Job != null)
        {
            if (request.OfferedCtc < app.Job.MinBudget || request.OfferedCtc > app.Job.MaxBudget)
            {
                return BadRequest(new
                {
                    message = $"Offered CTC ({request.OfferedCtc:N0} {request.CurrencyCode}) is outside client's approved budget range of {app.Job.MinBudget:N0} - {app.Job.MaxBudget:N0} {app.Job.CurrencyCode}.",
                    minBudget = app.Job.MinBudget,
                    maxBudget = app.Job.MaxBudget
                });
            }
        }

        var offer = new Offer
        {
            Id = Guid.NewGuid(),
            OrganizationId = app.OrganizationId,
            ApplicationId = app.Id,
            OfferedCtc = request.OfferedCtc,
            CurrencyCode = request.CurrencyCode,
            OfferedCtcNormalized = request.OfferedCtc,
            JoiningDateUtc = request.JoiningDateUtc,
            RevisionNumber = 1,
            MaxRevisionLimit = 3,
            RequiresAdminApproval = true,
            IsAdminApproved = false,
            Status = OfferStatus.PendingAdminApproval,
            Notes = request.Notes
        };

        _context.Offers.Add(offer);

        // Advance Application Stage
        app.CurrentStage = RecruitmentStage.OfferNegotiation;
        app.Status = ApplicationStatus.OfferExtended;

        // Log Activity
        _context.Activities.Add(new Activity
        {
            OrganizationId = app.OrganizationId,
            EntityType = "Offer",
            EntityId = offer.Id,
            ActivityType = ActivityType.OfferCreated,
            Title = "Offer Drafted (Pending Admin Approval)",
            Description = $"Offer of {offer.OfferedCtc:N0} {offer.CurrencyCode} drafted for {app.Candidate?.FullName}. Pending Agency Admin commercial approval before release."
        });

        await _context.SaveChangesAsync();

        return Ok(new OfferDto(
            offer.Id,
            offer.ApplicationId,
            offer.OfferedCtc,
            offer.CurrencyCode,
            offer.OfferedCtcNormalized,
            offer.JoiningDateUtc,
            offer.RevisionNumber,
            offer.MaxRevisionLimit,
            offer.Status,
            offer.RequiresAdminApproval,
            offer.IsAdminApproved,
            offer.AdminApprovedByUserId,
            offer.AdminApprovalDateUtc,
            offer.AdminRejectionReason,
            offer.Notes,
            offer.CreatedAtUtc
        ));
    }

    [HttpPost("{id}/approve")]
    public async Task<ActionResult<OfferDto>> ApproveOfferByAdmin(Guid id)
    {
        var offer = await _context.Offers
            .Include(o => o.Application).ThenInclude(a => a!.Candidate)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (offer == null) return NotFound(new { message = "Offer not found" });

        offer.IsAdminApproved = true;
        offer.Status = OfferStatus.Sent;
        offer.AdminApprovedByUserId = _tenantService.UserId;
        offer.AdminApprovalDateUtc = DateTime.UtcNow;

        _context.Activities.Add(new Activity
        {
            OrganizationId = offer.OrganizationId,
            EntityType = "Offer",
            EntityId = offer.Id,
            ActivityType = ActivityType.StageChange,
            Title = "Offer Approved by Agency Admin",
            Description = $"Agency Admin approved offer commercial terms ({offer.OfferedCtc:N0} {offer.CurrencyCode}). Official offer dispatched to {offer.Application?.Candidate?.FullName}."
        });

        await _context.SaveChangesAsync();

        return Ok(new OfferDto(
            offer.Id,
            offer.ApplicationId,
            offer.OfferedCtc,
            offer.CurrencyCode,
            offer.OfferedCtcNormalized,
            offer.JoiningDateUtc,
            offer.RevisionNumber,
            offer.MaxRevisionLimit,
            offer.Status,
            offer.RequiresAdminApproval,
            offer.IsAdminApproved,
            offer.AdminApprovedByUserId,
            offer.AdminApprovalDateUtc,
            offer.AdminRejectionReason,
            offer.Notes,
            offer.CreatedAtUtc
        ));
    }

    [HttpPost("{id}/reject-by-admin")]
    public async Task<ActionResult> RejectOfferByAdmin(Guid id, [FromBody] AdminOfferDecisionRequest request)
    {
        var offer = await _context.Offers
            .Include(o => o.Application).ThenInclude(a => a!.Candidate)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (offer == null) return NotFound(new { message = "Offer not found" });

        offer.IsAdminApproved = false;
        offer.Status = OfferStatus.AdminRejected;
        offer.AdminRejectionReason = request.RejectionReason ?? "Rejected by Agency Admin due to fee/margin discrepancy.";

        _context.Activities.Add(new Activity
        {
            OrganizationId = offer.OrganizationId,
            EntityType = "Offer",
            EntityId = offer.Id,
            ActivityType = ActivityType.SystemAlert,
            Title = "Offer Rejected by Agency Admin",
            Description = $"Offer terms rejected by Agency Admin for {offer.Application?.Candidate?.FullName}. Reason: {offer.AdminRejectionReason}."
        });

        await _context.SaveChangesAsync();
        return Ok(new { message = "Offer rejected by admin", status = offer.Status });
    }

    [HttpPost("{id}/counter")]
    public async Task<ActionResult<OfferDto>> CounterOffer(Guid id, [FromBody] CounterOfferRequest request)
    {
        var offer = await _context.Offers
            .Include(o => o.Application).ThenInclude(a => a!.Job)
            .Include(o => o.Application).ThenInclude(a => a!.Candidate)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (offer == null)
        {
            return NotFound(new { message = "Offer not found" });
        }

        // Admin Approval Check
        if (offer.RequiresAdminApproval && !offer.IsAdminApproved)
        {
            return BadRequest(new
            {
                message = "Offer is pending Agency Admin commercial approval before negotiation can proceed.",
                status = offer.Status
            });
        }

        var app = offer.Application;
        var job = app?.Job;

        // 1. Loop Limit Validation: Max 3 negotiation rounds per offer
        if (offer.RevisionNumber >= offer.MaxRevisionLimit)
        {
            offer.Status = OfferStatus.RevisionLimitExceeded;
            if (app != null)
            {
                app.Status = ApplicationStatus.OfferDeclined;
                app.RejectionReason = "Max 3 negotiation rounds exceeded.";
            }

            _context.Activities.Add(new Activity
            {
                OrganizationId = offer.OrganizationId,
                EntityType = "Offer",
                EntityId = offer.Id,
                ActivityType = ActivityType.SystemAlert,
                Title = "⚠️ Max Negotiation Limit Exceeded (3/3)",
                Description = $"Offer negotiations for {app?.Candidate?.FullName} blocked. Maximum 3 revisions reached. Offer marked as declined."
            });

            await _context.SaveChangesAsync();

            return BadRequest(new
            {
                message = "Maximum 3 negotiation rounds exceeded. Further counter-offers are blocked by policy.",
                revisionNumber = offer.RevisionNumber,
                maxRevisionLimit = offer.MaxRevisionLimit,
                status = offer.Status
            });
        }

        // 2. Budget Guardrail Validation on Counter Offer
        if (job != null)
        {
            if (request.ProposedCtc < job.MinBudget || request.ProposedCtc > job.MaxBudget)
            {
                return BadRequest(new
                {
                    message = $"Proposed CTC ({request.ProposedCtc:N0} {offer.CurrencyCode}) exceeds client's approved budget limit of {job.MinBudget:N0} - {job.MaxBudget:N0} {job.CurrencyCode}.",
                    minBudget = job.MinBudget,
                    maxBudget = job.MaxBudget
                });
            }
        }

        // Increment Revision Round
        offer.RevisionNumber++;
        offer.OfferedCtc = request.ProposedCtc;
        offer.OfferedCtcNormalized = request.ProposedCtc;
        offer.Status = OfferStatus.CounterOffered;
        if (!string.IsNullOrEmpty(request.Notes))
        {
            offer.Notes = (offer.Notes ?? "") + $" | Rev {offer.RevisionNumber}: {request.Notes}";
        }

        _context.Activities.Add(new Activity
        {
            OrganizationId = offer.OrganizationId,
            EntityType = "Offer",
            EntityId = offer.Id,
            ActivityType = ActivityType.StageChange,
            Title = $"Counter-Offer Round {offer.RevisionNumber} of 3",
            Description = $"Counter-offer proposed for {app?.Candidate?.FullName}: {offer.OfferedCtc:N0} {offer.CurrencyCode}. Revision {offer.RevisionNumber}/{offer.MaxRevisionLimit}."
        });

        await _context.SaveChangesAsync();

        return Ok(new OfferDto(
            offer.Id,
            offer.ApplicationId,
            offer.OfferedCtc,
            offer.CurrencyCode,
            offer.OfferedCtcNormalized,
            offer.JoiningDateUtc,
            offer.RevisionNumber,
            offer.MaxRevisionLimit,
            offer.Status,
            offer.RequiresAdminApproval,
            offer.IsAdminApproved,
            offer.AdminApprovedByUserId,
            offer.AdminApprovalDateUtc,
            offer.AdminRejectionReason,
            offer.Notes,
            offer.CreatedAtUtc
        ));
    }

    [HttpPost("{id}/accept")]
    public async Task<ActionResult> AcceptOffer(Guid id)
    {
        var offer = await _context.Offers
            .Include(o => o.Application).ThenInclude(a => a!.Candidate)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (offer == null) return NotFound(new { message = "Offer not found" });

        // Admin Approval Check
        if (offer.RequiresAdminApproval && !offer.IsAdminApproved)
        {
            return BadRequest(new
            {
                message = "Offer is pending Agency Admin commercial approval and cannot be accepted yet.",
                status = offer.Status
            });
        }

        offer.Status = OfferStatus.Accepted;

        if (offer.Application != null)
        {
            offer.Application.CurrentStage = RecruitmentStage.JoiningBgv;
            offer.Application.Status = ApplicationStatus.OfferAccepted;
        }

        _context.Activities.Add(new Activity
        {
            OrganizationId = offer.OrganizationId,
            EntityType = "Offer",
            EntityId = offer.Id,
            ActivityType = ActivityType.StageChange,
            Title = "Offer Accepted by Candidate",
            Description = $"Candidate {offer.Application?.Candidate?.FullName} officially accepted the offer. Advancing to BGV & Joining."
        });

        await _context.SaveChangesAsync();
        return Ok(new { message = "Offer successfully accepted", status = offer.Status });
    }

    [HttpPost("{id}/decline")]
    public async Task<ActionResult> DeclineOffer(Guid id, [FromBody] string? reason = null)
    {
        var offer = await _context.Offers
            .Include(o => o.Application).ThenInclude(a => a!.Candidate)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (offer == null) return NotFound(new { message = "Offer not found" });

        offer.Status = OfferStatus.Declined;

        if (offer.Application != null)
        {
            offer.Application.Status = ApplicationStatus.OfferDeclined;
            offer.Application.RejectionReason = reason ?? "Candidate declined offer.";
        }

        _context.Activities.Add(new Activity
        {
            OrganizationId = offer.OrganizationId,
            EntityType = "Offer",
            EntityId = offer.Id,
            ActivityType = ActivityType.SystemAlert,
            Title = "Pipeline End State: Offer Declined",
            Description = $"Candidate {offer.Application?.Candidate?.FullName} declined the offer. Reason: {reason ?? "None"}. Opening remains available for re-sourcing."
        });

        await _context.SaveChangesAsync();
        return Ok(new { message = "Offer declined", status = offer.Status });
    }
}
