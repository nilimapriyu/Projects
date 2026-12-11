using System.Text;
using AutoMapper;
using FinDavos.Reporting.Application.DTOs;
using FinDavos.Reporting.Application.Interfaces;
using FinDavos.Reporting.Application.Mappings;
using FinDavos.Reporting.Application.Services;
using FinDavos.Reporting.Domain.Enums;
using FinDavos.Reporting.Infrastructure.Export;
using FinDavos.Reporting.Infrastructure.Persistence;
using FinDavos.Reporting.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace FinDavos.Reporting.Tests;

public class ReportingServiceTests : IDisposable
{
    private readonly ReportingDbContext _db;
    private readonly FolderService _folderService;
    private readonly ReportService _reportService;
    private readonly DashboardService _dashboardService;

    private sealed class StubDataServiceClient : IDataServiceClient
    {
        public Task<ReportDatasetPreviewDto> GetDatasetPreviewAsync(Guid datasetId, int maxRows = 100, CancellationToken cancellationToken = default) =>
            Task.FromResult(new ReportDatasetPreviewDto(
                ["Region", "Revenue"],
                [new() { ["Region"] = "North", ["Revenue"] = 12000m }]));
    }

    public ReportingServiceTests()
    {
        var options = new DbContextOptionsBuilder<ReportingDbContext>()
            .UseInMemoryDatabase($"ReportingTestDb_{Guid.NewGuid()}")
            .Options;

        _db = new ReportingDbContext(options);
        _db.Database.EnsureCreated();

        var mapper = new MapperConfiguration(
            cfg => cfg.AddProfile<ReportingMappingProfile>(),
            NullLoggerFactory.Instance).CreateMapper();

        var folderRepo = new FolderRepository(_db);
        var reportRepo = new ReportRepository(_db);

        _folderService = new FolderService(folderRepo, mapper);
        _reportService = new ReportService(reportRepo, folderRepo, new StubDataServiceClient(), new ReportExportService(), mapper);
        _dashboardService = new DashboardService(reportRepo, mapper);
    }

    [Fact]
    public async Task CreateAndSearchFolder_ReturnsMatchingFolderForOwner()
    {
        await _folderService.CreateFolderAsync(new CreateFolderDto("Q1 Financials", null), "user-1");
        await _folderService.CreateFolderAsync(new CreateFolderDto("HR Metrics", null), "user-1");

        var results = await _folderService.GetFoldersAsync("user-1", isAdmin: false, search: "Financials");

        Assert.Single(results);
        Assert.Equal("Q1 Financials", results[0].Name);
    }

    [Fact]
    public async Task RenameFolder_ThrowsUnauthorized_ForNonOwnerWithoutWritePermission()
    {
        var folder = await _folderService.CreateFolderAsync(new CreateFolderDto("Private Folder", null), "owner-1");

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _folderService.RenameFolderAsync(folder.Id, new UpdateFolderDto("Hacked"), "attacker-2", isAdmin: false));
    }

    [Fact]
    public async Task GrantWritePermission_AllowsCollaboratorToCreateReport()
    {
        var folder = await _folderService.CreateFolderAsync(new CreateFolderDto("Shared Finance", null), "owner-1");
        await _folderService.GrantPermissionAsync(
            folder.Id,
            new GrantFolderPermissionDto("analyst-2", AccessLevel.Write),
            "owner-1",
            isAdmin: false);

        var report = await _reportService.CreateReportAsync(
            new CreateReportDto("Monthly Revenue", "Revenue by region", folder.Id, null, null),
            "analyst-2",
            isAdmin: false);

        Assert.Equal("Monthly Revenue", report.Title);
        Assert.Equal(folder.Id, report.FolderId);
    }

    [Fact]
    public async Task DashboardMetrics_CountsOnlyAccessibleFoldersAndReports()
    {
        var f1 = await _folderService.CreateFolderAsync(new CreateFolderDto("User1 Folder", null), "user-1");
        await _reportService.CreateReportAsync(new CreateReportDto("R1", null, f1.Id, null, null), "user-1", false);
        await _folderService.CreateFolderAsync(new CreateFolderDto("User2 Folder", null), "user-2");

        var metrics = await _dashboardService.GetMetricsAsync("user-1", isAdmin: false);

        Assert.Equal(1, metrics.TotalFolders);
        Assert.Equal(1, metrics.TotalReports);
    }

    [Fact]
    public async Task SaveConfigurationAndPreview_CreatesVersion2AndLogsExecution()
    {
        var folder = await _folderService.CreateFolderAsync(new CreateFolderDto("Board Reports", null), "analyst-1");
        var report = await _reportService.CreateReportAsync(
            new CreateReportDto("Q4 Revenue", null, folder.Id, null, null),
            "analyst-1",
            isAdmin: false);

        var datasetId = Guid.NewGuid();
        var config = await _reportService.SaveConfigurationAsync(
            report.Id,
            new SaveReportConfigurationDto("{\"widgets\":[{\"type\":\"BarChart\"}]}", datasetId),
            "analyst-1",
            isAdmin: false);

        Assert.Equal(2, config.Version);
        Assert.True(config.IsActive);

        var preview = await _reportService.PreviewReportAsync(report.Id, "analyst-1", isAdmin: false);
        Assert.Equal("Q4 Revenue", preview.Title);
        Assert.Single(preview.Rows);
        Assert.Equal(1, await _db.ReportExecutionHistory.CountAsync(h => h.ReportId == report.Id));
    }

    [Fact]
    public async Task ExportReportAsync_GeneratesValidPdfAndExcelAndRecordsHistory()
    {
        var folder = await _folderService.CreateFolderAsync(new CreateFolderDto("Exports", null), "analyst-1");
        var report = await _reportService.CreateReportAsync(
            new CreateReportDto("Annual Summary", null, folder.Id, null, Guid.NewGuid()),
            "analyst-1",
            isAdmin: false);

        var pdf = await _reportService.ExportReportAsync(report.Id, ExportFormat.Pdf, "analyst-1", false);
        Assert.Equal("application/pdf", pdf.ContentType);
        Assert.StartsWith("%PDF-", Encoding.ASCII.GetString(pdf.Content, 0, 5));

        var xlsx = await _reportService.ExportReportAsync(report.Id, ExportFormat.Excel, "analyst-1", false);
        Assert.Equal("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", xlsx.ContentType);
        Assert.Equal((byte)'P', xlsx.Content[0]);
        Assert.Equal((byte)'K', xlsx.Content[1]);

        var history = await _reportService.GetReportHistoryAsync(report.Id, "analyst-1", false);
        Assert.Contains(history, h => h.ExportFormat == "Pdf");
        Assert.Contains(history, h => h.ExportFormat == "Excel");
    }

    public void Dispose() => _db.Dispose();
}
