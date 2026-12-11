using FinDavos.Shared.Contracts.Models;

namespace FinDavos.Reporting.Domain.Models;

public class Report : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid FolderId { get; set; }
    public Folder Folder { get; set; } = null!;
    public string OwnerSubjectId { get; set; } = string.Empty;

    public ICollection<ReportConfiguration> Configurations { get; set; } = [];
    public ICollection<ReportExecutionHistory> ExecutionHistory { get; set; } = [];
}
