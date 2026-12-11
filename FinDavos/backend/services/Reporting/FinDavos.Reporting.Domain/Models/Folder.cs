using FinDavos.Shared.Contracts.Models;

namespace FinDavos.Reporting.Domain.Models;

public class Folder : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public Guid? ParentFolderId { get; set; }
    public Folder? ParentFolder { get; set; }
    public string OwnerSubjectId { get; set; } = string.Empty;

    public ICollection<Folder> SubFolders { get; set; } = [];
    public ICollection<FolderPermission> Permissions { get; set; } = [];
    public ICollection<Report> Reports { get; set; } = [];
}
