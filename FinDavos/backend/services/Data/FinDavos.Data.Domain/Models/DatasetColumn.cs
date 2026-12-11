using FinDavos.Shared.Contracts.Models;

namespace FinDavos.Data.Domain.Models;

public class DatasetColumn : BaseEntity
{
    public Guid DatasetId { get; set; }
    public Dataset Dataset { get; set; } = null!;
    public string ColumnName { get; set; } = string.Empty;
    public string DataType { get; set; } = "string";
    public int OrdinalPosition { get; set; }
    public bool IsNullable { get; set; } = true;
}
