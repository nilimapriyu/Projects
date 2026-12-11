using System.Text.Json;
using FinDavos.Data.Domain.Enums;

namespace FinDavos.Data.Application.DTOs;

public record TransformationStepDto(
    TransformationType Type,
    JsonElement Config);

public record TransformationPreviewRequestDto(
    Guid DatasetId,
    IReadOnlyList<TransformationStepDto> Steps,
    int MaxRows = 100);

public record SaveTransformationRequestDto(
    Guid DatasetId,
    string Name,
    IReadOnlyList<TransformationStepDto> Steps);

public record SavedTransformationDto(
    Guid Id,
    Guid DatasetId,
    string Name,
    string PipelineJson,
    DateTime CreatedAt);

public record TransformationResultDto(
    IReadOnlyList<string> Columns,
    IReadOnlyList<Dictionary<string, object?>> Rows,
    int TotalRows);

public record PivotConfig(string RowKeyColumn, string PivotColumn, string ValueColumn, string Aggregation = "Sum");
public record UnpivotConfig(IReadOnlyList<string> IdColumns, IReadOnlyList<string> ValueColumns, string AttributeColumnName = "Attribute", string ValueColumnName = "Value");
public record GroupConfig(IReadOnlyList<string> GroupByColumns, IReadOnlyList<AggregateSpec> Aggregations);
public record AggregateSpec(string Column, string Function, string Alias); // Sum, Avg, Count, Min, Max
public record RankConfig(string OrderByColumn, bool Descending = true, string? PartitionByColumn = null, string RankColumnName = "Rank");
public record FilterConfig(string Column, string Operator, string Value); // eq, neq, gt, gte, lt, lte, contains
public record SortConfig(IReadOnlyList<SortRule> Rules);
public record SortRule(string Column, bool Descending = false);
public record MultiJoinConfig(Guid RightDatasetId, string LeftKey, string RightKey, string JoinType = "Inner"); // Inner, Left
public record CalculatedColumnConfig(string NewColumnName, string Expression); // e.g. "Revenue - Cost" or "Revenue * 0.1"
public record DataMappingConfig(Dictionary<string, string> RenameColumns, IReadOnlyList<string>? DropColumns = null);
