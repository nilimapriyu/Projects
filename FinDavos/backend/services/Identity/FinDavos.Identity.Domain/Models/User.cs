using FinDavos.Shared.Contracts.Models;

namespace FinDavos.Identity.Domain.Models;

public class User : BaseEntity
{
    public string OktaSubjectId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime? LastLoginAt { get; set; }

    public ICollection<UserRole> UserRoles { get; set; } = [];
    public ICollection<UserAccessGrant> AccessGrants { get; set; } = [];
}
