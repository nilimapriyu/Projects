using FinDavos.Reporting.Domain.Enums;

namespace FinDavos.Reporting.Application.DTOs;

public record FolderDto(
    Guid Id,
    string Name,
    Guid? ParentFolderId,
    string OwnerSubjectId,
    int ReportCount,
    DateTime CreatedAt);

public record CreateFolderDto(string Name, Guid? ParentFolderId);
public record UpdateFolderDto(string Name);
public record GrantFolderPermissionDto(string UserSubjectId, AccessLevel AccessLevel);

public record ReportDto(
    Guid Id,
    string Title,
    string? Description,
    Guid FolderId,
    string OwnerSubjectId,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public record CreateReportDto(string Title, string? Description, Guid FolderId, string? LayoutJson, Guid? DatasetId);
public record UpdateReportDto(string Title, string? Description, Guid FolderId);

public record SaveReportConfigurationDto(string LayoutJson, Guid? DatasetId);

public record ReportConfigurationDto(
    Guid Id,
    Guid ReportId,
    int Version,
    string LayoutJson,
    Guid? DatasetId,
    bool IsActive,
    DateTime CreatedAt);

public record ReportDatasetPreviewDto(
    IReadOnlyList<string> Columns,
    IReadOnlyList<Dictionary<string, object?>> Rows);

public record ReportPreviewDto(
    Guid ReportId,
    string Title,
    string LayoutJson,
    Guid? DatasetId,
    IReadOnlyList<string> Columns,
    IReadOnlyList<Dictionary<string, object?>> Rows,
    DateTime GeneratedAt);

public enum ExportFormat
{
    Pdf = 1,
    Excel = 2
}

public record ExportReportRequestDto(ExportFormat Format);

public record ExportFileDto(byte[] Content, string ContentType, string FileName);

public record DashboardMetricsDto(
    int TotalReports,
    int TotalFolders,
    int RecentExecutionsCount,
    IReadOnlyList<RecentExecutionDto> RecentExecutions);

public record RecentExecutionDto(
    Guid ReportId,
    string ReportTitle,
    string ExecutedBySubjectId,
    string Status,
    string? ExportFormat,
    int DurationMs,
    DateTime ExecutedAt);
