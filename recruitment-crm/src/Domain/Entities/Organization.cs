using RecruitmentCrm.Domain.Common;

namespace RecruitmentCrm.Domain.Entities;

public class Organization : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string BaseCurrency { get; set; } = "USD";
    public string DefaultTimeZoneId { get; set; } = "UTC";
    public bool IsActive { get; set; } = true;

    public ICollection<User> Users { get; set; } = new List<User>();
    public ICollection<Client> Clients { get; set; } = new List<Client>();
    public ICollection<Job> Jobs { get; set; } = new List<Job>();
    public ICollection<Candidate> Candidates { get; set; } = new List<Candidate>();
}

