using FinDavos.Reporting.Domain.Enums;
using FinDavos.Shared.Contracts.Models;

namespace FinDavos.Reporting.Domain.Models;

public class FolderPermission : BaseEntity
{
    public Guid FolderId { get; set; }
    public Folder Folder { get; set; } = null!;
    public string UserSubjectId { get; set; } = string.Empty;
    public AccessLevel AccessLevel { get; set; } = AccessLevel.Read;
}
