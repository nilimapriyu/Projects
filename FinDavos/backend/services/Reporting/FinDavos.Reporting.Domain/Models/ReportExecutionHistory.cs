using FinDavos.Reporting.Domain.Enums;
using FinDavos.Shared.Contracts.Models;

namespace FinDavos.Reporting.Domain.Models;

public class ReportExecutionHistory : BaseEntity
{
    public Guid ReportId { get; set; }
    public Report Report { get; set; } = null!;
    public string ExecutedBySubjectId { get; set; } = string.Empty;
    public ExecutionStatus Status { get; set; } = ExecutionStatus.Succeeded;
    public string? ExportFormat { get; set; }
    public int DurationMs { get; set; }
    public DateTime ExecutedAt { get; set; } = DateTime.UtcNow;
}
