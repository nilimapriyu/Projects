using RecruitmentCrm.Domain.Common;
using RecruitmentCrm.Domain.Enums;

namespace RecruitmentCrm.Domain.Entities;

public class Activity : BaseTenantEntity
{
    public string EntityType { get; set; } = "Application"; // Candidate, Job, Application, Client
    public Guid EntityId { get; set; }

    public ActivityType ActivityType { get; set; } = ActivityType.Note;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid? CreatedByUserId { get; set; }

    public User? CreatedByUser { get; set; }
}

