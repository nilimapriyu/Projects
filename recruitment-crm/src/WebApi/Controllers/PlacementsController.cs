using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecruitmentCrm.Application.DTOs;
using RecruitmentCrm.Domain.Entities;
using RecruitmentCrm.Domain.Enums;
using RecruitmentCrm.Infrastructure.Data;

namespace RecruitmentCrm.WebApi.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class PlacementsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public PlacementsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult> GetPlacements()
    {
        var placements = await _context.Placements
            .Include(p => p.Application).ThenInclude(a => a!.Job).ThenInclude(j => j!.Client)
            .Include(p => p.Application).ThenInclude(a => a!.Candidate)
            .Include(p => p.GuaranteeClaims)
            .OrderByDescending(p => p.CreatedAtUtc)
            .ToListAsync();

        var now = DateTime.UtcNow;

        var result = placements.Select(p =>
        {
            var daysRemainingInGuarantee = Math.Max(0, (p.GuaranteeExpiryDateUtc - now).Days);
            var isExpired = now >= p.GuaranteeExpiryDateUtc;
            
            // Auto update guarantee status if expired without claims
            var effectiveGuaranteeStatus = p.GuaranteeStatus;
            if (isExpired && p.GuaranteeStatus == GuaranteeStatus.UnderGuarantee && p.IsActiveEmployee)
            {
                effectiveGuaranteeStatus = GuaranteeStatus.Completed;
            }

            // Auto check overdue invoice status (Sent / Pending / Overdue / Paid)
            var isOverdue = p.InvoiceDueDateUtc.HasValue && now > p.InvoiceDueDateUtc.Value && 
                            p.InvoiceStatus != InvoiceStatus.Paid && p.InvoiceStatus != InvoiceStatus.CreditNoteIssued;
            var effectiveInvoiceStatus = isOverdue ? InvoiceStatus.Overdue : p.InvoiceStatus;

            return new
            {
                p.Id,
                p.ApplicationId,
                CandidateName = p.Application?.Candidate?.FullName ?? "Candidate",
                JobTitle = p.Application?.Job?.Title ?? "Job",
                ClientName = p.Application?.Job?.Client?.Name ?? "Client",
                p.ActualJoiningDateUtc,
                p.GuaranteeExpiryDateUtc,
                DaysRemainingInGuarantee = isExpired ? 0 : daysRemainingInGuarantee,
                GuaranteeStatus = effectiveGuaranteeStatus,
                p.InvoicedAmount,
                p.CommissionAmount,
                InvoiceStatus = effectiveInvoiceStatus,
                p.InvoiceDueDateUtc,
                p.IsActiveEmployee,
                p.CandidateLeftDateUtc,
                p.CandidateExitReason,
                Claims = p.GuaranteeClaims.Select(c => new
                {
                    c.Id,
                    c.ClaimType,
                    c.ClaimStatus,
                    c.DaysEmployed,
                    c.CreditNoteAmount,
                    c.ResolutionNotes,
                    c.CreatedAtUtc
                }).ToList()
            };
        }).ToList();

        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult> CreatePlacement([FromBody] CreatePlacementRequest request)
    {
        var app = await _context.Applications
            .Include(a => a.Job)
            .Include(a => a.Candidate)
            .FirstOrDefaultAsync(a => a.Id == request.ApplicationId);

        if (app == null) return NotFound(new { message = "Application not found" });

        var offer = await _context.Offers.FirstOrDefaultAsync(o => o.Id == request.OfferId);
        if (offer == null) return NotFound(new { message = "Offer not found" });

        // 90-Day Guarantee starts on Day 1 Joining Date
        var joiningDate = request.ActualJoiningDateUtc;
        var guaranteeExpiry = joiningDate.AddDays(90);

        var placement = new Placement
        {
            Id = Guid.NewGuid(),
            OrganizationId = app.OrganizationId,
            ApplicationId = app.Id,
            OfferId = offer.Id,
            ActualJoiningDateUtc = joiningDate,
            GuaranteeExpiryDateUtc = guaranteeExpiry,
            GuaranteeStatus = GuaranteeStatus.UnderGuarantee,
            InvoicedAmount = request.InvoicedAmount,
            CommissionAmount = request.CommissionAmount,
            InvoiceStatus = InvoiceStatus.Pending,
            InvoiceDueDateUtc = joiningDate.AddDays(30), // Standard 30 days credit term
            IsActiveEmployee = true
        };

        _context.Placements.Add(placement);

        // Update Application Status & Stage
        app.CurrentStage = RecruitmentStage.ClosureInvoicing;
        app.Status = ApplicationStatus.Placed;

        // Multi-opening handling: Auto-increment filled count & auto-close if filled
        if (app.Job != null)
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
                    Title = "Job Auto-Closed (All Openings Filled)",
                    Description = $"Job '{app.Job.Title}' has filled all {app.Job.OpeningsCount} openings ({app.Job.FilledCount}/{app.Job.OpeningsCount}). Job closed."
                });
            }
        }

        // Activity log
        _context.Activities.Add(new Activity
        {
            OrganizationId = app.OrganizationId,
            EntityType = "Placement",
            EntityId = placement.Id,
            ActivityType = ActivityType.StageChange,
            Title = "Candidate Placed (Day 1 Joining Complete)",
            Description = $"Candidate {app.Candidate?.FullName} successfully joined. 90-Day Guarantee active through {guaranteeExpiry:dd MMM yyyy}. Invoice pending."
        });

        await _context.SaveChangesAsync();

        return Ok(new
        {
            placement.Id,
            placement.ApplicationId,
            placement.OfferId,
            placement.ActualJoiningDateUtc,
            placement.GuaranteeExpiryDateUtc,
            placement.GuaranteeStatus,
            placement.InvoicedAmount,
            placement.CommissionAmount,
            placement.InvoiceStatus
        });
    }

    [HttpPost("{id}/candidate-exit")]
    public async Task<ActionResult> LogCandidateEarlyExit(Guid id, [FromBody] LogCandidateExitRequest request)
    {
        var placement = await _context.Placements
            .Include(p => p.Application).ThenInclude(a => a!.Job)
            .Include(p => p.Application).ThenInclude(a => a!.Candidate)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (placement == null) return NotFound(new { message = "Placement not found" });

        var daysEmployed = (request.ExitDateUtc - placement.ActualJoiningDateUtc).Days;

        if (daysEmployed > 90)
        {
            return BadRequest(new
            {
                message = $"Candidate completed {daysEmployed} days, which exceeds the 90-day guarantee period. No replacement or credit note is applicable under contract."
            });
        }

        // Candidate left within 90 days
        placement.IsActiveEmployee = false;
        placement.CandidateLeftDateUtc = request.ExitDateUtc;
        placement.CandidateExitReason = request.ExitReason;

        placement.GuaranteeStatus = (request.ClaimType == GuaranteeClaimType.Replacement)
            ? GuaranteeStatus.ReplacementClaimed
            : GuaranteeStatus.CreditNoteIssued;

        if (request.ClaimType == GuaranteeClaimType.CreditNote)
        {
            placement.InvoiceStatus = InvoiceStatus.CreditNoteIssued;
        }

        // Create Guarantee Claim Record
        var claim = new GuaranteeClaim
        {
            Id = Guid.NewGuid(),
            OrganizationId = placement.OrganizationId,
            PlacementId = placement.Id,
            ClaimType = request.ClaimType,
            ClaimStatus = "Initiated",
            OriginalJoiningDateUtc = placement.ActualJoiningDateUtc,
            ExitDateUtc = request.ExitDateUtc,
            DaysEmployed = Math.Max(1, daysEmployed),
            CreditNoteAmount = request.CreditNoteAmount ?? placement.InvoicedAmount,
            ResolutionNotes = request.ResolutionNotes ?? $"Early exit after {daysEmployed} days. Claim type: {request.ClaimType}."
        };

        _context.GuaranteeClaims.Add(claim);

        // If replacement is requested, reopen an opening on the job if it was closed
        var job = placement.Application?.Job;
        if (request.ClaimType == GuaranteeClaimType.Replacement && job != null)
        {
            if (job.FilledCount > 0) job.FilledCount--;
            if (job.Status == JobStatus.Filled) job.Status = JobStatus.Open;
            claim.ReplacementJobId = job.Id;
        }

        // System Alert Activity
        _context.Activities.Add(new Activity
        {
            OrganizationId = placement.OrganizationId,
            EntityType = "Placement",
            EntityId = placement.Id,
            ActivityType = ActivityType.SystemAlert,
            Title = $"⚠️ 90-Day Guarantee Triggered ({request.ClaimType})",
            Description = $"Candidate {placement.Application?.Candidate?.FullName} left after {daysEmployed} days (within 90d guarantee). Claim generated: {request.ClaimType}. Reason: {request.ExitReason}."
        });

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = $"90-Day Guarantee claim logged successfully ({request.ClaimType}).",
            claimId = claim.Id,
            daysEmployed,
            guaranteeStatus = placement.GuaranteeStatus,
            invoiceStatus = placement.InvoiceStatus
        });
    }

    [HttpPost("{id}/invoice-status")]
    public async Task<ActionResult> UpdateInvoiceStatus(Guid id, [FromBody] InvoiceStatus status)
    {
        var placement = await _context.Placements.FirstOrDefaultAsync(p => p.Id == id);
        if (placement == null) return NotFound(new { message = "Placement not found" });

        placement.InvoiceStatus = status;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Invoice status updated", invoiceStatus = placement.InvoiceStatus });
    }

    [HttpPost("{id}/payment-status")]
    public async Task<ActionResult> UpdatePaymentStatus(Guid id, [FromBody] InvoiceStatus status)
    {
        var placement = await _context.Placements.FirstOrDefaultAsync(p => p.Id == id);
        if (placement == null) return NotFound(new { message = "Placement not found" });

        placement.InvoiceStatus = status;

        _context.Activities.Add(new Activity
        {
            OrganizationId = placement.OrganizationId,
            EntityType = "Placement",
            EntityId = placement.Id,
            ActivityType = ActivityType.StageChange,
            Title = $"Invoice Payment Status: {status}",
            Description = $"Placement commission invoice payment status updated to '{status}'."
        });

        await _context.SaveChangesAsync();
        return Ok(new
        {
            message = "Payment status updated",
            invoiceStatus = placement.InvoiceStatus,
            invoiceDueDate = placement.InvoiceDueDateUtc
        });
    }
}

