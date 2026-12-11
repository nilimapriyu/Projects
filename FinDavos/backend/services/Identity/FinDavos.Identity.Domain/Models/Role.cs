using FinDavos.Shared.Contracts.Models;

namespace FinDavos.Identity.Domain.Models;

public class Role : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public ICollection<UserRole> UserRoles { get; set; } = [];
}
