using FinDavos.Reporting.Application.DTOs;

namespace FinDavos.Reporting.Application.Interfaces;

public interface IFolderService
{
    Task<IReadOnlyList<FolderDto>> GetFoldersAsync(string userSubjectId, bool isAdmin, string? search, CancellationToken cancellationToken = default);
    Task<FolderDto> CreateFolderAsync(CreateFolderDto dto, string userSubjectId, CancellationToken cancellationToken = default);
    Task<FolderDto> RenameFolderAsync(Guid id, UpdateFolderDto dto, string userSubjectId, bool isAdmin, CancellationToken cancellationToken = default);
    Task DeleteFolderAsync(Guid id, string userSubjectId, bool isAdmin, CancellationToken cancellationToken = default);
    Task GrantPermissionAsync(Guid folderId, GrantFolderPermissionDto dto, string actorSubjectId, bool isAdmin, CancellationToken cancellationToken = default);
}

public interface IReportService
{
    Task<IReadOnlyList<ReportDto>> GetReportsAsync(string userSubjectId, bool isAdmin, Guid? folderId, string? search, CancellationToken cancellationToken = default);
    Task<ReportDto?> GetReportByIdAsync(Guid id, string userSubjectId, bool isAdmin, CancellationToken cancellationToken = default);
    Task<ReportDto> CreateReportAsync(CreateReportDto dto, string userSubjectId, bool isAdmin, CancellationToken cancellationToken = default);
    Task<ReportDto> UpdateReportAsync(Guid id, UpdateReportDto dto, string userSubjectId, bool isAdmin, CancellationToken cancellationToken = default);
    Task DeleteReportAsync(Guid id, string userSubjectId, bool isAdmin, CancellationToken cancellationToken = default);
    Task<ReportConfigurationDto> SaveConfigurationAsync(Guid reportId, SaveReportConfigurationDto dto, string userSubjectId, bool isAdmin, CancellationToken cancellationToken = default);
    Task<ReportConfigurationDto?> GetActiveConfigurationAsync(Guid reportId, string userSubjectId, bool isAdmin, CancellationToken cancellationToken = default);
    Task<ReportPreviewDto> PreviewReportAsync(Guid reportId, string userSubjectId, bool isAdmin, CancellationToken cancellationToken = default);
    Task<ExportFileDto> ExportReportAsync(Guid reportId, ExportFormat format, string userSubjectId, bool isAdmin, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RecentExecutionDto>> GetReportHistoryAsync(Guid reportId, string userSubjectId, bool isAdmin, CancellationToken cancellationToken = default);
}

public interface IReportExportService
{
    byte[] ExportToPdf(ReportPreviewDto report);
    byte[] ExportToExcel(ReportPreviewDto report);
}

public interface IDataServiceClient
{
    Task<ReportDatasetPreviewDto> GetDatasetPreviewAsync(Guid datasetId, int maxRows = 100, CancellationToken cancellationToken = default);
}

public interface IDashboardService
{
    Task<DashboardMetricsDto> GetMetricsAsync(string userSubjectId, bool isAdmin, CancellationToken cancellationToken = default);
}
