using System.Data;
using System.Globalization;
using System.Text.Json;
using FinDavos.Data.Application.DTOs;
using FinDavos.Data.Application.Interfaces;
using FinDavos.Data.Domain.Enums;

namespace FinDavos.Data.Application.Services.TransformEngine;

public sealed class FilterOperator : ITransformationOperator
{
    public TransformationType Type => TransformationType.Filter;

    public Task<TransformationResultDto> ApplyAsync(
        TransformationResultDto input,
        JsonElement config,
        Func<Guid, CancellationToken, Task<TransformationResultDto>> datasetLoader,
        CancellationToken cancellationToken = default)
    {
        var cfg = TransformationHelpers.DeserializeConfig<FilterConfig>(config);
        var filtered = input.Rows.Where(row => Matches(row.GetValueOrDefault(cfg.Column), cfg.Operator, cfg.Value)).ToList();
        return Task.FromResult(new TransformationResultDto(input.Columns, filtered, filtered.Count));
    }

    private static bool Matches(object? cell, string op, string target)
    {
        var cellStr = cell?.ToString() ?? string.Empty;
        if (TransformationHelpers.TryToDecimal(cell, out var leftNum)
            && decimal.TryParse(target, NumberStyles.Any, CultureInfo.InvariantCulture, out var rightNum))
        {
            return op.ToLowerInvariant() switch
            {
                "eq" => leftNum == rightNum,
                "neq" => leftNum != rightNum,
                "gt" => leftNum > rightNum,
                "gte" => leftNum >= rightNum,
                "lt" => leftNum < rightNum,
                "lte" => leftNum <= rightNum,
                _ => false
            };
        }

        return op.ToLowerInvariant() switch
        {
            "eq" => string.Equals(cellStr, target, StringComparison.OrdinalIgnoreCase),
            "neq" => !string.Equals(cellStr, target, StringComparison.OrdinalIgnoreCase),
            "contains" => cellStr.Contains(target, StringComparison.OrdinalIgnoreCase),
            _ => false
        };
    }
}

public sealed class SortOperator : ITransformationOperator
{
    public TransformationType Type => TransformationType.Sort;

    public Task<TransformationResultDto> ApplyAsync(
        TransformationResultDto input,
        JsonElement config,
        Func<Guid, CancellationToken, Task<TransformationResultDto>> datasetLoader,
        CancellationToken cancellationToken = default)
    {
        var cfg = TransformationHelpers.DeserializeConfig<SortConfig>(config);
        if (cfg.Rules.Count == 0)
        {
            return Task.FromResult(input);
        }

        IOrderedEnumerable<Dictionary<string, object?>>? ordered = null;
        foreach (var rule in cfg.Rules)
        {
            object? KeySelector(Dictionary<string, object?> r)
            {
                var val = r.GetValueOrDefault(rule.Column);
                return TransformationHelpers.TryToDecimal(val, out var num) ? num : val?.ToString();
            }

            ordered = ordered is null
                ? (rule.Descending ? input.Rows.OrderByDescending(KeySelector) : input.Rows.OrderBy(KeySelector))
                : (rule.Descending ? ordered.ThenByDescending(KeySelector) : ordered.ThenBy(KeySelector));
        }

        var sorted = ordered!.ToList();
        return Task.FromResult(new TransformationResultDto(input.Columns, sorted, sorted.Count));
    }
}

public sealed class MultiJoinOperator : ITransformationOperator
{
    public TransformationType Type => TransformationType.MultiJoin;

    public async Task<TransformationResultDto> ApplyAsync(
        TransformationResultDto input,
        JsonElement config,
        Func<Guid, CancellationToken, Task<TransformationResultDto>> datasetLoader,
        CancellationToken cancellationToken = default)
    {
        var cfg = TransformationHelpers.DeserializeConfig<MultiJoinConfig>(config);
        var rightData = await datasetLoader(cfg.RightDatasetId, cancellationToken);

        var rightColumnsToAdd = rightData.Columns
            .Where(c => !string.Equals(c, cfg.RightKey, StringComparison.OrdinalIgnoreCase))
            .Select(c => input.Columns.Contains(c, StringComparer.OrdinalIgnoreCase) ? $"Right_{c}" : c)
            .ToList();

        var columns = input.Columns.Concat(rightColumnsToAdd).ToList();
        var rightLookup = rightData.Rows.ToLookup(r => r.GetValueOrDefault(cfg.RightKey)?.ToString() ?? string.Empty, StringComparer.OrdinalIgnoreCase);
        var isLeftJoin = cfg.JoinType.Equals("Left", StringComparison.OrdinalIgnoreCase);

        var joined = new List<Dictionary<string, object?>>();
        foreach (var leftRow in input.Rows)
        {
            var key = leftRow.GetValueOrDefault(cfg.LeftKey)?.ToString() ?? string.Empty;
            var matches = rightLookup[key].ToList();

            if (matches.Count == 0 && isLeftJoin)
            {
                joined.Add(TransformationHelpers.CloneRow(leftRow));
                continue;
            }

            foreach (var rightRow in matches)
            {
                var merged = TransformationHelpers.CloneRow(leftRow);
                foreach (var rCol in rightData.Columns.Where(c => !string.Equals(c, cfg.RightKey, StringComparison.OrdinalIgnoreCase)))
                {
                    var targetName = input.Columns.Contains(rCol, StringComparer.OrdinalIgnoreCase) ? $"Right_{rCol}" : rCol;
                    merged[targetName] = rightRow.GetValueOrDefault(rCol);
                }
                joined.Add(merged);
            }
        }

        return new TransformationResultDto(columns, joined, joined.Count);
    }
}

public sealed class CalculatedColumnOperator : ITransformationOperator
{
    public TransformationType Type => TransformationType.CalculatedColumn;

    public Task<TransformationResultDto> ApplyAsync(
        TransformationResultDto input,
        JsonElement config,
        Func<Guid, CancellationToken, Task<TransformationResultDto>> datasetLoader,
        CancellationToken cancellationToken = default)
    {
        var cfg = TransformationHelpers.DeserializeConfig<CalculatedColumnConfig>(config);
        var columns = input.Columns.Contains(cfg.NewColumnName, StringComparer.OrdinalIgnoreCase)
            ? input.Columns.ToList()
            : [.. input.Columns, cfg.NewColumnName];

        using var table = new DataTable();
        foreach (var col in input.Columns)
        {
            table.Columns.Add(col, typeof(decimal));
        }

        const string exprColName = "__FinDavosExprResult";
        table.Columns.Add(exprColName, typeof(decimal), cfg.Expression);

        var rows = new List<Dictionary<string, object?>>(input.Rows.Count);
        foreach (var row in input.Rows)
        {
            var dr = table.NewRow();
            foreach (var col in input.Columns)
            {
                dr[col] = TransformationHelpers.ToDecimal(row.GetValueOrDefault(col));
            }
            table.Rows.Add(dr);

            var computed = dr[exprColName];
            var cloned = TransformationHelpers.CloneRow(row);
            cloned[cfg.NewColumnName] = computed == DBNull.Value ? null : Convert.ToDecimal(computed);
            rows.Add(cloned);
            table.Rows.Clear();
        }

        return Task.FromResult(new TransformationResultDto(columns, rows, rows.Count));
    }
}

public sealed class DataMappingOperator : ITransformationOperator
{
    public TransformationType Type => TransformationType.DataMapping;

    public Task<TransformationResultDto> ApplyAsync(
        TransformationResultDto input,
        JsonElement config,
        Func<Guid, CancellationToken, Task<TransformationResultDto>> datasetLoader,
        CancellationToken cancellationToken = default)
    {
        var cfg = TransformationHelpers.DeserializeConfig<DataMappingConfig>(config);
        var dropSet = new HashSet<string>(cfg.DropColumns ?? [], StringComparer.OrdinalIgnoreCase);

        var columns = input.Columns
            .Where(c => !dropSet.Contains(c))
            .Select(c => cfg.RenameColumns.TryGetValue(c, out var renamed) ? renamed : c)
            .ToList();

        var rows = input.Rows.Select(row =>
        {
            var mapped = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
            foreach (var col in input.Columns)
            {
                if (dropSet.Contains(col)) continue;
                var targetCol = cfg.RenameColumns.TryGetValue(col, out var renamed) ? renamed : col;
                mapped[targetCol] = row.GetValueOrDefault(col);
            }
            return mapped;
        }).ToList();

        return Task.FromResult(new TransformationResultDto(columns, rows, rows.Count));
    }
}
