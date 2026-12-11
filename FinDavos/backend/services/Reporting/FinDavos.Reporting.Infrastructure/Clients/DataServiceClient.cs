using System.Net.Http.Headers;
using System.Net.Http.Json;
using FinDavos.Reporting.Application.DTOs;
using FinDavos.Reporting.Application.Interfaces;
using FinDavos.Shared.Contracts.Models;
using Microsoft.AspNetCore.Http;

namespace FinDavos.Reporting.Infrastructure.Clients;

public sealed class DataServiceClient(
    HttpClient httpClient,
    IHttpContextAccessor httpContextAccessor) : IDataServiceClient
{
    private sealed record UpstreamColumn(string ColumnName);
    private sealed record UpstreamPreview(IReadOnlyList<UpstreamColumn> Columns, IReadOnlyList<Dictionary<string, object?>> Rows);

    public async Task<ReportDatasetPreviewDto> GetDatasetPreviewAsync(
        Guid datasetId,
        int maxRows = 100,
        CancellationToken cancellationToken = default)
    {
        var authHeader = httpContextAccessor.HttpContext?.Request.Headers.Authorization.ToString();
        if (!string.IsNullOrWhiteSpace(authHeader) && AuthenticationHeaderValue.TryParse(authHeader, out var parsed))
        {
            httpClient.DefaultRequestHeaders.Authorization = parsed;
        }

        var response = await httpClient.GetFromJsonAsync<ApiResponse<UpstreamPreview>>(
            $"/api/datasets/{datasetId}/preview?maxRows={maxRows}",
            cancellationToken);

        if (response?.Data is null)
        {
            return new ReportDatasetPreviewDto([], []);
        }

        var columns = response.Data.Columns.Select(c => c.ColumnName).ToList();
        return new ReportDatasetPreviewDto(columns, response.Data.Rows);
    }
}
