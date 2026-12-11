using System.Data;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FinDavos.AI.Application.DTOs;
using FinDavos.AI.Application.Interfaces;
using FinDavos.AI.Application.Services;
using FinDavos.Shared.Contracts.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace FinDavos.AI.Infrastructure.Services;

public sealed class AuthorizedDataContextClient(
    HttpClient httpClient,
    IHttpContextAccessor httpContextAccessor) : IAuthorizedDataContextClient
{
    private sealed record UpstreamCol(string ColumnName);
    private sealed record UpstreamDataset(Guid Id, string Name, IReadOnlyList<UpstreamCol> Columns);

    public async Task<IReadOnlyList<AuthorizedDatasetSchemaDto>> GetAuthorizedSchemasAsync(CancellationToken cancellationToken = default)
    {
        var authHeader = httpContextAccessor.HttpContext?.Request.Headers.Authorization.ToString();
        if (!string.IsNullOrWhiteSpace(authHeader) && AuthenticationHeaderValue.TryParse(authHeader, out var parsed))
        {
            httpClient.DefaultRequestHeaders.Authorization = parsed;
        }

        var response = await httpClient.GetFromJsonAsync<ApiResponse<IReadOnlyList<UpstreamDataset>>>(
            "/api/datasets",
            cancellationToken);

        return response?.Data?
            .Select(d => new AuthorizedDatasetSchemaDto(d.Id, d.Name, d.Columns.Select(c => c.ColumnName).ToList()))
            .ToList() ?? [];
    }
}

public sealed class ReadOnlySqlExecutor(IConfiguration configuration) : IReadOnlySqlExecutor
{
    public async Task<(IReadOnlyList<string> Columns, IReadOnlyList<Dictionary<string, object?>> Rows)> ExecuteReadOnlyAsync(
        string validatedSql,
        CancellationToken cancellationToken = default)
    {
        var (isValid, error) = SqlSafetyValidator.ValidateReadOnlySql(validatedSql);
        if (!isValid)
        {
            throw new UnauthorizedAccessException($"Blocked unsafe SQL: {error}");
        }

        var connStr = configuration.GetConnectionString("ReadOnlyAnalyticsDb");
        if (string.IsNullOrWhiteSpace(connStr))
        {
            throw new InvalidOperationException("ReadOnlyAnalyticsDb connection string is not configured.");
        }

        await using var conn = new SqlConnection(connStr);
        await conn.OpenAsync(cancellationToken);

        await using var cmd = new SqlCommand(validatedSql, conn)
        {
            CommandType = CommandType.Text,
            CommandTimeout = 15
        };

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        var columns = Enumerable.Range(0, reader.FieldCount).Select(reader.GetName).ToList();
        var rows = new List<Dictionary<string, object?>>();

        while (await reader.ReadAsync(cancellationToken) && rows.Count < 200)
        {
            var row = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
            for (var i = 0; i < columns.Count; i++)
            {
                row[columns[i]] = reader.IsDBNull(i) ? null : reader.GetValue(i);
            }
            rows.Add(row);
        }

        return (columns, rows);
    }
}
