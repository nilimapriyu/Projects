using FinDavos.Data.Domain.Enums;

namespace FinDavos.Data.Application.DTOs;

public record DatasetColumnDto(
    string ColumnName,
    string DataType,
    int OrdinalPosition,
    bool IsNullable);

public record DatasetDto(
    Guid Id,
    string Name,
    DatasetSourceType SourceType,
    long RowCount,
    string OwnerSubjectId,
    bool IsShared,
    IReadOnlyList<DatasetColumnDto> Columns,
    DateTime CreatedAt);

public record DatasetPreviewDto(
    Guid DatasetId,
    string Name,
    IReadOnlyList<DatasetColumnDto> Columns,
    IReadOnlyList<Dictionary<string, object?>> Rows,
    long TotalRows);

public record ParsedDatasetResult(
    IReadOnlyList<DatasetColumnDto> Columns,
    IReadOnlyList<Dictionary<string, object?>> Rows,
    long TotalRows);
