using RecruitmentCrm.Domain.Common;
using RecruitmentCrm.Domain.Enums;

namespace RecruitmentCrm.Domain.Entities;

public class Candidate : BaseTenantEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string NormalizedEmailHash { get; set; } = string.Empty;
    public string PhoneE164 { get; set; } = string.Empty;
    public string NormalizedPhoneHash { get; set; } = string.Empty;

    public decimal TotalExperienceYears { get; set; }
    public string CurrentLocationCity { get; set; } = string.Empty;
    public string CurrentLocationCountry { get; set; } = "US";
    public bool WillingToRelocate { get; set; }

    // Multi-Currency Compensation
    public string CurrentCurrencyCode { get; set; } = "USD";
    public decimal CurrentSalary { get; set; }
    public string ExpectedCurrencyCode { get; set; } = "USD";
    public decimal ExpectedSalary { get; set; }
    public decimal ExpectedSalaryNormalized { get; set; }

    public int NoticePeriodDays { get; set; } = 30;

    // Multi-Country & Visa Tracking
    public string Nationality { get; set; } = string.Empty;
    public VisaStatus VisaStatus { get; set; } = VisaStatus.Citizen;
    public bool RequiresVisaSponsorship { get; set; }

    public string? CurrentCompany { get; set; }
    public string? CurrentDesignation { get; set; }
    public string? ResumeBlobUrl { get; set; }
    public string? RawResumeText { get; set; }
    public string Source { get; set; } = "Portal"; // Sourcing channel

    // Compliance (GDPR / India DPDP)
    public bool ConsentGiven { get; set; } = true;
    public DateTime? ConsentTimestampUtc { get; set; }

    public ICollection<CandidateSkill> Skills { get; set; } = new List<CandidateSkill>();
    public ICollection<Application> Applications { get; set; } = new List<Application>();
}

public class CandidateSkill : BaseTenantEntity
{
    public Guid CandidateId { get; set; }
    public Guid SkillId { get; set; }
    public decimal YearsOfExperience { get; set; }
    public string ProficiencyLevel { get; set; } = "Intermediate"; // Beginner, Intermediate, Expert

    public Candidate? Candidate { get; set; }
    public Skill? Skill { get; set; }
}

