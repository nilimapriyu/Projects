using RecruitmentCrm.Domain.Common;
using RecruitmentCrm.Domain.Enums;

namespace RecruitmentCrm.Domain.Entities;

public class User : BaseTenantEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Recruiter;
    public string? PhoneNumberE164 { get; set; }
    public string TimeZoneId { get; set; } = "UTC";
    public bool IsActive { get; set; } = true;

    public Guid? ClientId { get; set; }
    public Guid? CandidateId { get; set; }

    public Organization? Organization { get; set; }
    public Client? Client { get; set; }
    public Candidate? Candidate { get; set; }
}

