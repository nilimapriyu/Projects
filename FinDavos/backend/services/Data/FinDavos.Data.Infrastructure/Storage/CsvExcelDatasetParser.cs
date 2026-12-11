using System.Globalization;
using ClosedXML.Excel;
using FinDavos.Data.Application.DTOs;
using FinDavos.Data.Application.Interfaces;
using FinDavos.Data.Domain.Enums;
using Microsoft.VisualBasic.FileIO;

namespace FinDavos.Data.Infrastructure.Storage;

public sealed class CsvExcelDatasetParser : IDatasetParser
{
    public Task<ParsedDatasetResult> ParseAsync(
        Stream fileStream,
        DatasetSourceType sourceType,
        int maxPreviewRows = 100,
        CancellationToken cancellationToken = default)
    {
        return sourceType switch
        {
            DatasetSourceType.Csv => Task.FromResult(ParseCsv(fileStream, maxPreviewRows)),
            DatasetSourceType.Excel => Task.FromResult(ParseExcel(fileStream, maxPreviewRows)),
            _ => throw new NotSupportedException($"Source type '{sourceType}' is not supported for file parsing.")
        };
    }

    private static ParsedDatasetResult ParseCsv(Stream stream, int maxPreviewRows)
    {
        using var parser = new TextFieldParser(stream, System.Text.Encoding.UTF8, detectEncoding: true, leaveOpen: true);
        parser.TextFieldType = FieldType.Delimited;
        parser.SetDelimiters(",");
        parser.HasFieldsEnclosedInQuotes = true;

        if (parser.EndOfData)
        {
            return new ParsedDatasetResult([], [], 0);
        }

        var headers = (parser.ReadFields() ?? [])
            .Select((h, idx) => string.IsNullOrWhiteSpace(h) ? $"Column{idx + 1}" : h.Trim())
            .ToArray();

        var previewRows = new List<Dictionary<string, object?>>();
        long totalRows = 0;

        while (!parser.EndOfData)
        {
            var fields = parser.ReadFields();
            if (fields is null) continue;

            totalRows++;
            if (previewRows.Count < maxPreviewRows)
            {
                var row = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
                for (var i = 0; i < headers.Length; i++)
                {
                    var raw = i < fields.Length ? fields[i] : null;
                    row[headers[i]] = ParseCellValue(raw);
                }
                previewRows.Add(row);
            }
        }

        var columns = InferColumns(headers, previewRows);
        return new ParsedDatasetResult(columns, previewRows, totalRows);
    }

    private static ParsedDatasetResult ParseExcel(Stream stream, int maxPreviewRows)
    {
        using var workbook = new XLWorkbook(stream);
        var worksheet = workbook.Worksheets.FirstOrDefault()
                        ?? throw new ArgumentException("Excel workbook contains no worksheets.");

        var range = worksheet.RangeUsed();
        if (range is null)
        {
            return new ParsedDatasetResult([], [], 0);
        }

        var firstRow = range.FirstRow();
        var headers = firstRow.Cells()
            .Select((c, idx) => string.IsNullOrWhiteSpace(c.GetString()) ? $"Column{idx + 1}" : c.GetString().Trim())
            .ToArray();

        var previewRows = new List<Dictionary<string, object?>>();
        long totalRows = 0;

        foreach (var dataRow in range.RowsUsed().Skip(1))
        {
            totalRows++;
            if (previewRows.Count < maxPreviewRows)
            {
                var row = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
                for (var i = 0; i < headers.Length; i++)
                {
                    var cellValue = dataRow.Cell(i + 1).Value;
                    row[headers[i]] = cellValue.IsBlank ? null : ParseCellValue(cellValue.ToString());
                }
                previewRows.Add(row);
            }
        }

        var columns = InferColumns(headers, previewRows);
        return new ParsedDatasetResult(columns, previewRows, totalRows);
    }

    private static IReadOnlyList<DatasetColumnDto> InferColumns(
        string[] headers,
        List<Dictionary<string, object?>> sampleRows)
    {
        var columns = new List<DatasetColumnDto>(headers.Length);
        for (var i = 0; i < headers.Length; i++)
        {
            var header = headers[i];
            var values = sampleRows.Select(r => r.GetValueOrDefault(header)).ToList();
            var isNullable = values.Any(v => v is null);
            var nonNull = values.Where(v => v is not null).ToList();

            var dataType = "string";
            if (nonNull.Count > 0)
            {
                if (nonNull.All(v => v is decimal or double or int or long))
                    dataType = "number";
                else if (nonNull.All(v => v is DateTime))
                    dataType = "datetime";
                else if (nonNull.All(v => v is bool))
                    dataType = "boolean";
            }

            columns.Add(new DatasetColumnDto(header, dataType, i + 1, isNullable));
        }
        return columns;
    }

    private static object? ParseCellValue(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return null;
        if (decimal.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out var num)) return num;
        if (bool.TryParse(raw, out var b)) return b;
        if (DateTime.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt)) return dt;
        return raw.Trim();
    }
}
