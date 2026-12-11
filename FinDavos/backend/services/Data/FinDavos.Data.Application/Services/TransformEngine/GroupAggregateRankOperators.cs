using System.Text.Json;
using FinDavos.Data.Application.DTOs;
using FinDavos.Data.Application.Interfaces;
using FinDavos.Data.Domain.Enums;

namespace FinDavos.Data.Application.Services.TransformEngine;

public sealed class GroupOperator : ITransformationOperator
{
    public TransformationType Type => TransformationType.Group;

    public Task<TransformationResultDto> ApplyAsync(
        TransformationResultDto input,
        JsonElement config,
        Func<Guid, CancellationToken, Task<TransformationResultDto>> datasetLoader,
        CancellationToken cancellationToken = default)
    {
        var cfg = TransformationHelpers.DeserializeConfig<GroupConfig>(config);
        var columns = cfg.GroupByColumns.Concat(cfg.Aggregations.Select(a => a.Alias)).ToList();

        var grouped = input.Rows.GroupBy(r =>
            string.Join("\u001F", cfg.GroupByColumns.Select(c => r.GetValueOrDefault(c)?.ToString() ?? string.Empty)));

        var rows = grouped.Select(g =>
        {
            var first = g.First();
            var row = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
            foreach (var col in cfg.GroupByColumns)
            {
                row[col] = first.GetValueOrDefault(col);
            }

            foreach (var agg in cfg.Aggregations)
            {
                row[agg.Alias] = TransformationHelpers.ComputeAggregate(
                    g.Select(r => r.GetValueOrDefault(agg.Column)),
                    agg.Function);
            }

            return row;
        }).ToList();

        return Task.FromResult(new TransformationResultDto(columns, rows, rows.Count));
    }
}

public sealed class AggregateOperator : ITransformationOperator
{
    public TransformationType Type => TransformationType.Aggregate;

    public Task<TransformationResultDto> ApplyAsync(
        TransformationResultDto input,
        JsonElement config,
        Func<Guid, CancellationToken, Task<TransformationResultDto>> datasetLoader,
        CancellationToken cancellationToken = default)
    {
        var specs = TransformationHelpers.DeserializeConfig<IReadOnlyList<AggregateSpec>>(config);
        var columns = specs.Select(s => s.Alias).ToList();
        var row = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);

        foreach (var spec in specs)
        {
            row[spec.Alias] = TransformationHelpers.ComputeAggregate(
                input.Rows.Select(r => r.GetValueOrDefault(spec.Column)),
                spec.Function);
        }

        return Task.FromResult(new TransformationResultDto(columns, [row], 1));
    }
}

public sealed class RankOperator : ITransformationOperator
{
    public TransformationType Type => TransformationType.Rank;

    public Task<TransformationResultDto> ApplyAsync(
        TransformationResultDto input,
        JsonElement config,
        Func<Guid, CancellationToken, Task<TransformationResultDto>> datasetLoader,
        CancellationToken cancellationToken = default)
    {
        var cfg = TransformationHelpers.DeserializeConfig<RankConfig>(config);
        var columns = input.Columns.Contains(cfg.RankColumnName, StringComparer.OrdinalIgnoreCase)
            ? input.Columns.ToList()
            : [.. input.Columns, cfg.RankColumnName];

        var partitions = string.IsNullOrWhiteSpace(cfg.PartitionByColumn)
            ? [input.Rows.AsEnumerable()]
            : input.Rows.GroupBy(r => r.GetValueOrDefault(cfg.PartitionByColumn)?.ToString() ?? string.Empty)
                .Select(g => g.AsEnumerable());

        var resultRows = new List<Dictionary<string, object?>>();
        foreach (var partition in partitions)
        {
            var ordered = cfg.Descending
                ? partition.OrderByDescending(r => TransformationHelpers.ToDecimal(r.GetValueOrDefault(cfg.OrderByColumn)))
                : partition.OrderBy(r => TransformationHelpers.ToDecimal(r.GetValueOrDefault(cfg.OrderByColumn)));

            var rank = 1;
            foreach (var row in ordered)
            {
                var cloned = TransformationHelpers.CloneRow(row);
                cloned[cfg.RankColumnName] = rank++;
                resultRows.Add(cloned);
            }
        }

        return Task.FromResult(new TransformationResultDto(columns, resultRows, resultRows.Count));
    }
}
