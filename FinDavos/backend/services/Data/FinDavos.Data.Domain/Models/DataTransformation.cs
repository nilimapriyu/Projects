using FinDavos.Shared.Contracts.Models;

namespace FinDavos.Data.Domain.Models;

public class DataTransformation : BaseEntity
{
    public Guid DatasetId { get; set; }
    public Dataset Dataset { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public string PipelineJson { get; set; } = "[]";
    public string CreatedBySubjectId { get; set; } = string.Empty;
}
