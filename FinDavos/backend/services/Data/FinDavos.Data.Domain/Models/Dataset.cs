using FinDavos.Data.Domain.Enums;
using FinDavos.Shared.Contracts.Models;

namespace FinDavos.Data.Domain.Models;

public class Dataset : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public DatasetSourceType SourceType { get; set; }
    public string StoragePath { get; set; } = string.Empty;
    public long RowCount { get; set; }
    public string OwnerSubjectId { get; set; } = string.Empty;
    public bool IsShared { get; set; }

    public ICollection<DatasetColumn> Columns { get; set; } = [];
    public ICollection<DataTransformation> Transformations { get; set; } = [];
}
