using AutoMapper;
using FinDavos.Reporting.Application.DTOs;
using FinDavos.Reporting.Application.Interfaces;
using FinDavos.Reporting.Domain.Interfaces;

namespace FinDavos.Reporting.Application.Services;

public sealed class DashboardService(
    IReportRepository reportRepository,
    IMapper mapper) : IDashboardService
{
    public async Task<DashboardMetricsDto> GetMetricsAsync(
        string userSubjectId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var totalReports = await reportRepository.CountAccessibleReportsAsync(userSubjectId, isAdmin, cancellationToken);
        var totalFolders = await reportRepository.CountAccessibleFoldersAsync(userSubjectId, isAdmin, cancellationToken);
        var recent = await reportRepository.GetRecentExecutionsAsync(userSubjectId, isAdmin, 10, cancellationToken);

        return new DashboardMetricsDto(
            totalReports,
            totalFolders,
            recent.Count,
            mapper.Map<IReadOnlyList<RecentExecutionDto>>(recent));
    }
}
