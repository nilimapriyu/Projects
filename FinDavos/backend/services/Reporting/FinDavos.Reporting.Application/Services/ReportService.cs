using System.Diagnostics;
using AutoMapper;
using FinDavos.Reporting.Application.DTOs;
using FinDavos.Reporting.Application.Interfaces;
using FinDavos.Reporting.Domain.Enums;
using FinDavos.Reporting.Domain.Interfaces;
using FinDavos.Reporting.Domain.Models;

namespace FinDavos.Reporting.Application.Services;

public sealed class ReportService(
    IReportRepository reportRepository,
    IFolderRepository folderRepository,
    IDataServiceClient dataServiceClient,
    IReportExportService reportExportService,
    IMapper mapper) : IReportService
{
    public async Task<IReadOnlyList<ReportDto>> GetReportsAsync(
        string userSubjectId,
        bool isAdmin,
        Guid? folderId,
        string? search,
        CancellationToken cancellationToken = default)
    {
        var reports = await reportRepository.GetAccessibleAsync(userSubjectId, isAdmin, folderId, search, cancellationToken);
        return mapper.Map<IReadOnlyList<ReportDto>>(reports);
    }

    public async Task<ReportDto?> GetReportByIdAsync(
        Guid id,
        string userSubjectId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var report = await reportRepository.GetByIdAsync(id, cancellationToken);
        if (report is null)
        {
            return null;
        }

        if (!isAdmin
            && !string.Equals(report.OwnerSubjectId, userSubjectId, StringComparison.Ordinal)
            && !FolderService.HasReadAccess(report.Folder, userSubjectId, isAdmin))
        {
            throw new UnauthorizedAccessException("You do not have access to this report.");
        }

        return mapper.Map<ReportDto>(report);
    }

    public async Task<ReportDto> CreateReportAsync(
        CreateReportDto dto,
        string userSubjectId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var folder = await folderRepository.GetByIdAsync(dto.FolderId, cancellationToken)
                     ?? throw new KeyNotFoundException($"Folder {dto.FolderId} not found.");

        FolderService.EnsureWriteAccess(folder, userSubjectId, isAdmin);

        var report = new Report
        {
            Title = dto.Title.Trim(),
            Description = dto.Description?.Trim(),
            FolderId = dto.FolderId,
            OwnerSubjectId = userSubjectId,
            Configurations =
            [
                new ReportConfiguration
                {
                    Version = 1,
                    LayoutJson = string.IsNullOrWhiteSpace(dto.LayoutJson) ? "{}" : dto.LayoutJson,
                    DatasetId = dto.DatasetId,
                    IsActive = true
                }
            ]
        };

        await reportRepository.AddAsync(report, cancellationToken);
        await reportRepository.SaveChangesAsync(cancellationToken);

        return mapper.Map<ReportDto>(report);
    }

    public async Task<ReportDto> UpdateReportAsync(
        Guid id,
        UpdateReportDto dto,
        string userSubjectId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var report = await reportRepository.GetByIdAsync(id, cancellationToken)
                     ?? throw new KeyNotFoundException($"Report {id} not found.");

        FolderService.EnsureWriteAccess(report.Folder, userSubjectId, isAdmin);

        if (dto.FolderId != report.FolderId)
        {
            var targetFolder = await folderRepository.GetByIdAsync(dto.FolderId, cancellationToken)
                               ?? throw new KeyNotFoundException($"Target folder {dto.FolderId} not found.");
            FolderService.EnsureWriteAccess(targetFolder, userSubjectId, isAdmin);
            report.FolderId = dto.FolderId;
        }

        report.Title = dto.Title.Trim();
        report.Description = dto.Description?.Trim();
        report.UpdatedAt = DateTime.UtcNow;

        await reportRepository.UpdateAsync(report, cancellationToken);
        await reportRepository.SaveChangesAsync(cancellationToken);

        return mapper.Map<ReportDto>(report);
    }

    public async Task DeleteReportAsync(
        Guid id,
        string userSubjectId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var report = await reportRepository.GetByIdAsync(id, cancellationToken)
                     ?? throw new KeyNotFoundException($"Report {id} not found.");

        if (!isAdmin && !string.Equals(report.OwnerSubjectId, userSubjectId, StringComparison.Ordinal))
        {
            throw new UnauthorizedAccessException("Only the report owner or an Admin can delete this report.");
        }

        report.IsDeleted = true;
        report.UpdatedAt = DateTime.UtcNow;

        await reportRepository.UpdateAsync(report, cancellationToken);
        await reportRepository.SaveChangesAsync(cancellationToken);
    }

    public async Task<ReportConfigurationDto> SaveConfigurationAsync(
        Guid reportId,
        SaveReportConfigurationDto dto,
        string userSubjectId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var report = await reportRepository.GetByIdAsync(reportId, cancellationToken)
                     ?? throw new KeyNotFoundException($"Report {reportId} not found.");

        FolderService.EnsureWriteAccess(report.Folder, userSubjectId, isAdmin);

        foreach (var existing in report.Configurations.Where(c => c.IsActive))
        {
            existing.IsActive = false;
            existing.UpdatedAt = DateTime.UtcNow;
        }

        var nextVersion = report.Configurations.Count == 0 ? 1 : report.Configurations.Max(c => c.Version) + 1;
        var newConfig = new ReportConfiguration
        {
            ReportId = reportId,
            Version = nextVersion,
            LayoutJson = string.IsNullOrWhiteSpace(dto.LayoutJson) ? "{}" : dto.LayoutJson,
            DatasetId = dto.DatasetId,
            IsActive = true
        };

        await reportRepository.AddConfigurationAsync(newConfig, cancellationToken);
        await reportRepository.SaveChangesAsync(cancellationToken);

        return mapper.Map<ReportConfigurationDto>(newConfig);
    }

    public async Task<ReportConfigurationDto?> GetActiveConfigurationAsync(
        Guid reportId,
        string userSubjectId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var report = await reportRepository.GetByIdAsync(reportId, cancellationToken)
                     ?? throw new KeyNotFoundException($"Report {reportId} not found.");

        if (!isAdmin
            && !string.Equals(report.OwnerSubjectId, userSubjectId, StringComparison.Ordinal)
            && !FolderService.HasReadAccess(report.Folder, userSubjectId, isAdmin))
        {
            throw new UnauthorizedAccessException("You do not have access to this report.");
        }

        var active = report.Configurations
            .Where(c => c.IsActive)
            .OrderByDescending(c => c.Version)
            .FirstOrDefault();

        return active is null ? null : mapper.Map<ReportConfigurationDto>(active);
    }

    public async Task<ReportPreviewDto> PreviewReportAsync(
        Guid reportId,
        string userSubjectId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var sw = Stopwatch.StartNew();
        var report = await reportRepository.GetByIdAsync(reportId, cancellationToken)
                     ?? throw new KeyNotFoundException($"Report {reportId} not found.");

        if (!isAdmin
            && !string.Equals(report.OwnerSubjectId, userSubjectId, StringComparison.Ordinal)
            && !FolderService.HasReadAccess(report.Folder, userSubjectId, isAdmin))
        {
            throw new UnauthorizedAccessException("You do not have access to this report.");
        }

        var activeConfig = report.Configurations
            .Where(c => c.IsActive)
            .OrderByDescending(c => c.Version)
            .FirstOrDefault();

        ReportDatasetPreviewDto datasetPreview = new([], []);
        if (activeConfig?.DatasetId is Guid dsId)
        {
            datasetPreview = await dataServiceClient.GetDatasetPreviewAsync(dsId, 100, cancellationToken);
        }

        sw.Stop();
        await reportRepository.AddExecutionHistoryAsync(new ReportExecutionHistory
        {
            ReportId = reportId,
            ExecutedBySubjectId = userSubjectId,
            Status = ExecutionStatus.Succeeded,
            ExportFormat = "Preview",
            DurationMs = (int)sw.ElapsedMilliseconds,
            ExecutedAt = DateTime.UtcNow
        }, cancellationToken);
        await reportRepository.SaveChangesAsync(cancellationToken);

        return new ReportPreviewDto(
            report.Id,
            report.Title,
            activeConfig?.LayoutJson ?? "{}",
            activeConfig?.DatasetId,
            datasetPreview.Columns,
            datasetPreview.Rows,
            DateTime.UtcNow);
    }

    public async Task<ExportFileDto> ExportReportAsync(
        Guid reportId,
        ExportFormat format,
        string userSubjectId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var sw = Stopwatch.StartNew();
        var preview = await PreviewReportAsync(reportId, userSubjectId, isAdmin, cancellationToken);

        var (bytes, contentType, ext) = format switch
        {
            ExportFormat.Pdf => (reportExportService.ExportToPdf(preview), "application/pdf", "pdf"),
            ExportFormat.Excel => (reportExportService.ExportToExcel(preview), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "xlsx"),
            _ => throw new ArgumentException($"Unsupported export format '{format}'.")
        };

        sw.Stop();
        await reportRepository.AddExecutionHistoryAsync(new ReportExecutionHistory
        {
            ReportId = reportId,
            ExecutedBySubjectId = userSubjectId,
            Status = ExecutionStatus.Succeeded,
            ExportFormat = format.ToString(),
            DurationMs = (int)sw.ElapsedMilliseconds,
            ExecutedAt = DateTime.UtcNow
        }, cancellationToken);
        await reportRepository.SaveChangesAsync(cancellationToken);

        var safeTitle = string.Concat(preview.Title.Select(c => char.IsLetterOrDigit(c) ? c : '_'));
        return new ExportFileDto(bytes, contentType, $"{safeTitle}_{DateTime.UtcNow:yyyyMMdd}.{ext}");
    }

    public async Task<IReadOnlyList<RecentExecutionDto>> GetReportHistoryAsync(
        Guid reportId,
        string userSubjectId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        // Verify access first
        _ = await GetReportByIdAsync(reportId, userSubjectId, isAdmin, cancellationToken)
            ?? throw new KeyNotFoundException($"Report {reportId} not found.");

        var allRecent = await reportRepository.GetRecentExecutionsAsync(userSubjectId, isAdmin, 50, cancellationToken);
        var filtered = allRecent.Where(h => h.ReportId == reportId).ToList();
        return mapper.Map<IReadOnlyList<RecentExecutionDto>>(filtered);
    }
}
