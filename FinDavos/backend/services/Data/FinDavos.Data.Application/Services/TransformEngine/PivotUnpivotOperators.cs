using System.Text.Json;
using FinDavos.Data.Application.DTOs;
using FinDavos.Data.Application.Interfaces;
using FinDavos.Data.Domain.Enums;

namespace FinDavos.Data.Application.Services.TransformEngine;

public sealed class PivotOperator : ITransformationOperator
{
    public TransformationType Type => TransformationType.Pivot;

    public Task<TransformationResultDto> ApplyAsync(
        TransformationResultDto input,
        JsonElement config,
        Func<Guid, CancellationToken, Task<TransformationResultDto>> datasetLoader,
        CancellationToken cancellationToken = default)
    {
        var cfg = TransformationHelpers.DeserializeConfig<PivotConfig>(config);
        var pivotKeys = input.Rows
            .Select(r => r.GetValueOrDefault(cfg.PivotColumn)?.ToString() ?? "Unknown")
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(k => k)
            .ToList();

        var columns = new List<string> { cfg.RowKeyColumn };
        columns.AddRange(pivotKeys);

        var rows = input.Rows
            .GroupBy(r => r.GetValueOrDefault(cfg.RowKeyColumn)?.ToString() ?? string.Empty)
            .Select(group =>
            {
                var row = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase)
                {
                    [cfg.RowKeyColumn] = group.Key
                };

                foreach (var pKey in pivotKeys)
                {
                    var matchingValues = group
                        .Where(r => string.Equals(r.GetValueOrDefault(cfg.PivotColumn)?.ToString() ?? "Unknown", pKey, StringComparison.OrdinalIgnoreCase))
                        .Select(r => r.GetValueOrDefault(cfg.ValueColumn));

                    row[pKey] = TransformationHelpers.ComputeAggregate(matchingValues, cfg.Aggregation);
                }

                return row;
            })
            .ToList();

        return Task.FromResult(new TransformationResultDto(columns, rows, rows.Count));
    }
}

public sealed class UnpivotOperator : ITransformationOperator
{
    public TransformationType Type => TransformationType.Unpivot;

    public Task<TransformationResultDto> ApplyAsync(
        TransformationResultDto input,
        JsonElement config,
        Func<Guid, CancellationToken, Task<TransformationResultDto>> datasetLoader,
        CancellationToken cancellationToken = default)
    {
        var cfg = TransformationHelpers.DeserializeConfig<UnpivotConfig>(config);
        var columns = new List<string>(cfg.IdColumns)
        {
            cfg.AttributeColumnName,
            cfg.ValueColumnName
        };

        var rows = new List<Dictionary<string, object?>>();
        foreach (var sourceRow in input.Rows)
        {
            foreach (var valCol in cfg.ValueColumns)
            {
                var newRow = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
                foreach (var idCol in cfg.IdColumns)
                {
                    newRow[idCol] = sourceRow.GetValueOrDefault(idCol);
                }
                newRow[cfg.AttributeColumnName] = valCol;
                newRow[cfg.ValueColumnName] = sourceRow.GetValueOrDefault(valCol);
                rows.Add(newRow);
            }
        }

        return Task.FromResult(new TransformationResultDto(columns, rows, rows.Count));
    }
}
