using System.Globalization;
using System.Text.Json;

namespace FinDavos.Data.Application.Services.TransformEngine;

internal static class TransformationHelpers
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static T DeserializeConfig<T>(JsonElement config) =>
        config.Deserialize<T>(JsonOptions)
        ?? throw new ArgumentException($"Invalid configuration for {typeof(T).Name}.");

    public static decimal ToDecimal(object? value) => value switch
    {
        null => 0m,
        decimal d => d,
        double dbl => (decimal)dbl,
        float f => (decimal)f,
        int i => i,
        long l => l,
        string s when decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var parsed) => parsed,
        _ => 0m
    };

    public static bool TryToDecimal(object? value, out decimal result)
    {
        switch (value)
        {
            case decimal d: result = d; return true;
            case double dbl: result = (decimal)dbl; return true;
            case float f: result = (decimal)f; return true;
            case int i: result = i; return true;
            case long l: result = l; return true;
            case string s: return decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out result);
            default: result = 0m; return false;
        }
    }

    public static object? ComputeAggregate(IEnumerable<object?> values, string function)
    {
        var list = values.Where(v => v is not null).ToList();
        return function.Trim().ToUpperInvariant() switch
        {
            "COUNT" => list.Count,
            "SUM" => list.Sum(ToDecimal),
            "AVG" => list.Count == 0 ? 0m : list.Average(ToDecimal),
            "MIN" => list.Count == 0 ? null : list.Min(ToDecimal),
            "MAX" => list.Count == 0 ? null : list.Max(ToDecimal),
            _ => throw new ArgumentException($"Unsupported aggregation function '{function}'.")
        };
    }

    public static Dictionary<string, object?> CloneRow(Dictionary<string, object?> row) =>
        new(row, StringComparer.OrdinalIgnoreCase);
}
