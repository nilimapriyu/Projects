using ClosedXML.Excel;
using FinDavos.Reporting.Application.DTOs;
using FinDavos.Reporting.Application.Interfaces;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace FinDavos.Reporting.Infrastructure.Export;

public sealed class ReportExportService : IReportExportService
{
    static ReportExportService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public byte[] ExportToPdf(ReportPreviewDto report)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(24);
                page.Header().Text($"FinDavos Report: {report.Title}").FontSize(18).SemiBold();

                page.Content().PaddingVertical(12).Table(table =>
                {
                    var cols = report.Columns.Count > 0 ? report.Columns : ["Info"];
                    table.ColumnsDefinition(def =>
                    {
                        foreach (var _ in cols)
                        {
                            def.RelativeColumn();
                        }
                    });

                    table.Header(header =>
                    {
                        foreach (var col in cols)
                        {
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text(col).SemiBold();
                        }
                    });

                    if (report.Columns.Count == 0)
                    {
                        table.Cell().Padding(4).Text("No dataset bound to this report.");
                    }
                    else
                    {
                        foreach (var row in report.Rows)
                        {
                            foreach (var col in cols)
                            {
                                var val = row.GetValueOrDefault(col)?.ToString() ?? string.Empty;
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(val);
                            }
                        }
                    }
                });

                page.Footer().AlignRight().Text($"Generated {report.GeneratedAt:u}");
            });
        }).GeneratePdf();
    }

    public byte[] ExportToExcel(ReportPreviewDto report)
    {
        using var workbook = new XLWorkbook();
        var sheetName = string.IsNullOrWhiteSpace(report.Title)
            ? "Report"
            : new string(report.Title.Where(c => !"[]:*?/\\".Contains(c)).Take(31).ToArray());

        var ws = workbook.Worksheets.Add(string.IsNullOrWhiteSpace(sheetName) ? "Report" : sheetName);

        for (var c = 0; c < report.Columns.Count; c++)
        {
            var cell = ws.Cell(1, c + 1);
            cell.Value = report.Columns[c];
            cell.Style.Font.Bold = true;
        }

        for (var r = 0; r < report.Rows.Count; r++)
        {
            for (var c = 0; c < report.Columns.Count; c++)
            {
                var val = report.Rows[r].GetValueOrDefault(report.Columns[c]);
                ws.Cell(r + 2, c + 1).Value = val?.ToString() ?? string.Empty;
            }
        }

        ws.Columns().AdjustToContents();
        using var ms = new MemoryStream();
        workbook.SaveAs(ms);
        return ms.ToArray();
    }
}
