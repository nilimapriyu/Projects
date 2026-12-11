using FinDavos.Shared.Contracts.Models;

namespace FinDavos.Reporting.Domain.Models;

public class ReportConfiguration : BaseEntity
{
    public Guid ReportId { get; set; }
    public Report Report { get; set; } = null!;
    public int Version { get; set; } = 1;
    public string LayoutJson { get; set; } = "{}";
    public Guid? DatasetId { get; set; }
    public bool IsActive { get; set; } = true;
}
