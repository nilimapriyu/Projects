using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using EmailAutomation.Api.Models;

namespace EmailAutomation.Api.Services;

public interface IExcelService
{
    Task<List<ExcelRecipient>> ParseRecipientsAsync(Stream fileStream, string fileName);
    byte[] GenerateSampleCsv();
}

public class ExcelService : IExcelService
{
    private static readonly XNamespace NsMain = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";

    public async Task<List<ExcelRecipient>> ParseRecipientsAsync(Stream fileStream, string fileName)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        if (extension == ".csv" || extension == ".txt")
        {
            return await ParseCsvAsync(fileStream);
        }
        else if (extension == ".xlsx")
        {
            return await ParseXlsxAsync(fileStream);
        }
        else
        {
            throw new NotSupportedException($"Unsupported file format: {extension}. Please upload a .xlsx or .csv file.");
        }
    }

    private async Task<List<ExcelRecipient>> ParseCsvAsync(Stream stream)
    {
        var recipients = new List<ExcelRecipient>();
        using var reader = new StreamReader(stream, Encoding.UTF8);

        string? headerLine = await reader.ReadLineAsync();
        if (string.IsNullOrWhiteSpace(headerLine)) return recipients;

        var delimiter = headerLine.Contains('\t') ? '\t' : ',';
        var headers = SplitCsvLine(headerLine, delimiter)
            .Select(h => h.Trim().ToLowerInvariant())
            .ToList();

        int emailIdx = headers.FindIndex(h => h.Contains("email") || h.Contains("mail") || h.Contains("to"));
        int nameIdx = headers.FindIndex(h => h.Contains("name") || h.Contains("recipient") || h.Contains("contact"));
        int companyIdx = headers.FindIndex(h => h.Contains("company") || h.Contains("organization") || h.Contains("org"));
        int roleIdx = headers.FindIndex(h => h.Contains("role") || h.Contains("designation") || h.Contains("title"));

        if (emailIdx == -1)
        {
            // If no explicit header, assume first column with an '@' is email
            emailIdx = 0;
        }

        string? line;
        while ((line = await reader.ReadLineAsync()) != null)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var parts = SplitCsvLine(line, delimiter);

            var email = emailIdx >= 0 && emailIdx < parts.Count ? parts[emailIdx].Trim() : "";
            if (string.IsNullOrWhiteSpace(email) || !email.Contains('@')) continue;

            recipients.Add(new ExcelRecipient
            {
                Email = email,
                Name = nameIdx >= 0 && nameIdx < parts.Count ? parts[nameIdx].Trim() : "",
                Company = companyIdx >= 0 && companyIdx < parts.Count ? parts[companyIdx].Trim() : "",
                Role = roleIdx >= 0 && roleIdx < parts.Count ? parts[roleIdx].Trim() : "Hiring Team",
                Status = "Ready"
            });
        }

        return recipients;
    }

    private static List<string> SplitCsvLine(string line, char delimiter)
    {
        var result = new List<string>();
        var current = new StringBuilder();
        bool inQuotes = false;

        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];
            if (c == '\"')
            {
                if (inQuotes && i + 1 < line.Length && line[i + 1] == '\"')
                {
                    current.Append('\"');
                    i++;
                }
                else
                {
                    inQuotes = !inQuotes;
                }
            }
            else if (c == delimiter && !inQuotes)
            {
                result.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }
        result.Add(current.ToString());
        return result;
    }

    private async Task<List<ExcelRecipient>> ParseXlsxAsync(Stream stream)
    {
        var recipients = new List<ExcelRecipient>();

        using var memoryStream = new MemoryStream();
        await stream.CopyToAsync(memoryStream);
        memoryStream.Position = 0;

        using var zip = new ZipArchive(memoryStream, ZipArchiveMode.Read);

        // Read shared strings
        var sharedStrings = new List<string>();
        var sharedStringsEntry = zip.GetEntry("xl/sharedStrings.xml");
        if (sharedStringsEntry != null)
        {
            using var sStream = sharedStringsEntry.Open();
            var doc = XDocument.Load(sStream);
            foreach (var si in doc.Descendants(NsMain + "si"))
            {
                // Can have multiple <t> inside <r>
                var text = string.Concat(si.Descendants(NsMain + "t").Select(t => t.Value));
                sharedStrings.Add(text);
            }
        }

        // Read first sheet
        var sheetEntry = zip.GetEntry("xl/worksheets/sheet1.xml") 
                      ?? zip.Entries.FirstOrDefault(e => e.FullName.StartsWith("xl/worksheets/sheet") && e.FullName.EndsWith(".xml"));

        if (sheetEntry == null) return recipients;

        using var sheetStream = sheetEntry.Open();
        var sheetDoc = XDocument.Load(sheetStream);

        var rows = sheetDoc.Descendants(NsMain + "row").ToList();
        if (rows.Count == 0) return recipients;

        // Parse header row
        var headerCells = rows[0].Elements(NsMain + "c").ToList();
        var headerMap = new Dictionary<int, string>();

        foreach (var c in headerCells)
        {
            var colIndex = GetColumnIndex(c.Attribute("r")?.Value);
            var val = GetCellValue(c, sharedStrings).ToLowerInvariant().Trim();
            headerMap[colIndex] = val;
        }

        int emailCol = -1;
        int nameCol = -1;
        int companyCol = -1;
        int roleCol = -1;

        foreach (var kvp in headerMap)
        {
            if (kvp.Value.Contains("email") || kvp.Value.Contains("mail") || kvp.Value.Contains("to")) emailCol = kvp.Key;
            else if (kvp.Value.Contains("name") || kvp.Value.Contains("candidate") || kvp.Value.Contains("recipient")) nameCol = kvp.Key;
            else if (kvp.Value.Contains("company") || kvp.Value.Contains("organization") || kvp.Value.Contains("org")) companyCol = kvp.Key;
            else if (kvp.Value.Contains("role") || kvp.Value.Contains("designation") || kvp.Value.Contains("title")) roleCol = kvp.Key;
        }

        if (emailCol == -1 && headerMap.Count > 0)
        {
            emailCol = headerMap.Keys.Min();
        }

        // Parse data rows
        for (int r = 1; r < rows.Count; r++)
        {
            var row = rows[r];
            var cells = row.Elements(NsMain + "c");
            var rowValues = new Dictionary<int, string>();

            foreach (var c in cells)
            {
                var colIndex = GetColumnIndex(c.Attribute("r")?.Value);
                rowValues[colIndex] = GetCellValue(c, sharedStrings).Trim();
            }

            var email = emailCol >= 0 && rowValues.TryGetValue(emailCol, out var em) ? em : "";
            if (string.IsNullOrWhiteSpace(email) || !email.Contains('@')) continue;

            recipients.Add(new ExcelRecipient
            {
                Email = email,
                Name = nameCol >= 0 && rowValues.TryGetValue(nameCol, out var nm) ? nm : "",
                Company = companyCol >= 0 && rowValues.TryGetValue(companyCol, out var cmp) ? cmp : "",
                Role = roleCol >= 0 && rowValues.TryGetValue(roleCol, out var rl) ? rl : "Hiring Manager",
                Status = "Ready"
            });
        }

        return recipients;
    }

    private static int GetColumnIndex(string? cellRef)
    {
        if (string.IsNullOrEmpty(cellRef)) return 0;
        var match = Regex.Match(cellRef, "^[A-Z]+");
        if (!match.Success) return 0;

        string colLetters = match.Value;
        int col = 0;
        foreach (char c in colLetters)
        {
            col = col * 26 + (c - 'A' + 1);
        }
        return col - 1; // 0-based
    }

    private static string GetCellValue(XElement c, List<string> sharedStrings)
    {
        var type = c.Attribute("t")?.Value;
        var val = c.Element(NsMain + "v")?.Value;

        if (type == "s" && int.TryParse(val, out int idx) && idx >= 0 && idx < sharedStrings.Count)
        {
            return sharedStrings[idx];
        }

        if (type == "inlineStr")
        {
            return c.Element(NsMain + "is")?.Element(NsMain + "t")?.Value ?? string.Empty;
        }

        return val ?? string.Empty;
    }

    public byte[] GenerateSampleCsv()
    {
        var sb = new StringBuilder();
        sb.AppendLine("Email,Name,Company,Role");
        sb.AppendLine("hr.talent@techcorp.com,Pooja Sharma,TechCorp Global,HR Talent Lead");
        sb.AppendLine("careers@innovateit.com,Rahul Verma,Innovate IT Solutions,Talent Acquisition Partner");
        sb.AppendLine("recruitment@cloudnexus.in,David Miller,CloudNexus,Senior Tech Recruiter");
        sb.AppendLine("contact@nextgensystems.io,Neha Gupta,NextGen Systems,Head of Engineering Hiring");
        return Encoding.UTF8.GetBytes(sb.ToString());
    }
}
