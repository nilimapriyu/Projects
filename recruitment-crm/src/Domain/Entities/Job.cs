using RecruitmentCrm.Domain.Common;
using RecruitmentCrm.Domain.Enums;

namespace RecruitmentCrm.Domain.Entities;

public class Job : BaseTenantEntity
{
    public Guid ClientId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    
    // Day 1 Multi-Country Experience requirement correction
    public decimal MinExperienceYears { get; set; }
    public decimal MaxExperienceYears { get; set; }

    // Openings & Fill tracking
    public int OpeningsCount { get; set; } = 1;
    public int FilledCount { get; set; } = 0;
    public int RemainingOpenings => Math.Max(0, OpeningsCount - FilledCount);

    // Loop Limits & Review Triggers (Max 3 Rejections)
    public int RejectionCount { get; set; } = 0;
    public bool RequiresRequirementReview { get; set; } = false;

    // Location & Multi-Country
    public string LocationCity { get; set; } = string.Empty;
    public string LocationCountry { get; set; } = "US";
    public bool IsRemote { get; set; }
    public int TargetNoticePeriodDays { get; set; } = 30;

    // Multi-Currency (decimal(18,2))
    public string CurrencyCode { get; set; } = "USD";
    public decimal MinBudget { get; set; }
    public decimal MaxBudget { get; set; }
    public decimal MinBudgetNormalized { get; set; } // in Base Tenant Currency
    public decimal MaxBudgetNormalized { get; set; }

    public JobStatus Status { get; set; } = JobStatus.Open;
    public Guid? OwnerRecruiterId { get; set; }

    public Client? Client { get; set; }
    public User? OwnerRecruiter { get; set; }
    public ICollection<JobSkill> Skills { get; set; } = new List<JobSkill>();
    public ICollection<Application> Applications { get; set; } = new List<Application>();
}

public class JobSkill : BaseTenantEntity
{
    public Guid JobId { get; set; }
    public Guid SkillId { get; set; }
    public bool IsMustHave { get; set; } = true;
    public decimal MinYearsRequired { get; set; }

    public Job? Job { get; set; }
    public Skill? Skill { get; set; }
}

