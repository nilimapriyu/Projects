using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using EmailAutomation.Api.Models;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace EmailAutomation.Api.Services;

public interface IResumeParserService
{
    Task<CandidateProfile> ParseResumeAsync(Stream fileStream, string fileName);
    Task<(CandidateProfile Profile, string RawText)> ParseResumeWithTextAsync(Stream fileStream, string fileName);
}

public class ResumeParserService : IResumeParserService
{
    private static readonly XNamespace NsWord = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";

    private static readonly string[] KnownSkills = new[]
    {
        "ASP.NET Core", "ASP.NET MVC", ".NET Core", ".NET", "Web API", "C#", "C++", "C",
        "Java", "Python", "JavaScript", "TypeScript", "Angular", "React", "Vue.js",
        "Node.js", "Express.js", "HTML", "CSS", "SQL Server", "MS SQL Server",
        "Microsoft Azure", "Azure", "AWS", "Docker", "Kubernetes", "Entity Framework",
        "LINQ", "Microservices", "REST API", "GraphQL", "MongoDB", "PostgreSQL",
        "MySQL", "Redis", "Kafka", "RabbitMQ", "Git", "CI/CD", "Power BI",
        "Spring Boot", "ASP.NET", "Terraform", "Jenkins", "Linux", "Salesforce"
    };

    public async Task<CandidateProfile> ParseResumeAsync(Stream fileStream, string fileName)
    {
        var (profile, _) = await ParseResumeWithTextAsync(fileStream, fileName);
        return profile;
    }

    public async Task<(CandidateProfile Profile, string RawText)> ParseResumeWithTextAsync(Stream fileStream, string fileName)
    {
        var ext = Path.GetExtension(fileName).ToLowerInvariant();
        string rawText = "";

        if (ext == ".docx")
        {
            rawText = await ExtractTextFromDocxAsync(fileStream);
        }
        else if (ext == ".pdf")
        {
            rawText = await ExtractTextFromPdfAsync(fileStream);
        }
        else if (ext == ".txt")
        {
            using var reader = new StreamReader(fileStream, Encoding.UTF8);
            rawText = await reader.ReadToEndAsync();
        }
        else
        {
            throw new NotSupportedException("Supported resume formats are PDF, DOCX, and TXT.");
        }

        if (string.IsNullOrWhiteSpace(rawText))
        {
            throw new InvalidDataException(
                ext == ".pdf"
                    ? "No selectable text was found in this PDF. Scanned/image-only PDFs need OCR; please upload a searchable PDF, DOCX, or TXT resume."
                    : "No readable text was found in this resume.");
        }

        return (ExtractProfileFromText(rawText), rawText);
    }

    private static async Task<string> ExtractTextFromDocxAsync(Stream stream)
    {
        using var memoryStream = new MemoryStream();
        await stream.CopyToAsync(memoryStream);
        memoryStream.Position = 0;

        using var zip = new ZipArchive(memoryStream, ZipArchiveMode.Read);
        var sb = new StringBuilder();
        var textEntries = zip.Entries.Where(entry =>
            entry.FullName == "word/document.xml" ||
            Regex.IsMatch(entry.FullName, @"^word/(?:header|footer)\d+\.xml$", RegexOptions.IgnoreCase));
        foreach (var entry in textEntries)
        {
            using var entryStream = entry.Open();
            var doc = XDocument.Load(entryStream);
            foreach (var paragraph in doc.Descendants(NsWord + "p"))
            {
                var line = string.Concat(paragraph.Descendants(NsWord + "t").Select(t => t.Value));
                if (!string.IsNullOrWhiteSpace(line))
                {
                    sb.AppendLine(line);
                }
            }
        }
        return sb.ToString();
    }

    private static async Task<string> ExtractTextFromPdfAsync(Stream stream)
    {
        var sb = new StringBuilder();
        using var document = PdfDocument.Open(stream);
        foreach (var page in document.GetPages())
        {
            sb.AppendLine(ContentOrderTextExtractor.GetText(page));
        }
        return sb.ToString();
    }

    private static CandidateProfile ExtractProfileFromText(string text)
    {
        var lines = text.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries)
            .Select(line => Regex.Replace(line, @"\s+", " ").Trim())
            .Where(line => line.Length > 0)
            .ToList();

        var profile = new CandidateProfile
        {
            Name = string.Empty,
            ContactNumber = string.Empty,
            Email = string.Empty,
            TargetRole = string.Empty,
            TotalExperience = string.Empty,
            RelevantExperience = string.Empty,
            TechnicalSkills = new List<TechnicalSkill>(),
            IntroductionText = string.Empty
        };

        profile.Email = Regex.Match(text, @"[A-Z0-9._%+-]+@[A-Z0-9.-]+\.[A-Z]{2,}", RegexOptions.IgnoreCase)
            .Value;
        profile.ContactNumber = ExtractPhoneNumber(lines);
        profile.Name = ExtractName(lines);
        profile.TargetRole = ExtractLabeledValue(lines, @"(?:target\s+)?(?:job\s+)?(?:role|designation|position|title)")
                             ?? ExtractRoleFromHeader(lines);
        profile.TotalExperience = ExtractLabeledValue(lines, @"total\s+(?:professional\s+)?(?:work\s+)?experience|total\s+exp")
                                  ?? ExtractExperienceFromSummary(text);
        profile.RelevantExperience = ExtractLabeledValue(lines, @"relevant\s+(?:work\s+)?experience|relevant\s+exp")
                                     ?? profile.TotalExperience;
        profile.TechnicalSkills = ExtractSkills(lines);
        profile.IntroductionText = ExtractSummary(lines);

        return profile;
    }

    private static string ExtractPhoneNumber(IReadOnlyList<string> lines)
    {
        var phonePattern = @"(?<!\d)(?:\+\s?\d{1,3}[\s().-]?)?(?:\(?\d{2,4}\)?[\s.-]?)?\d{3,4}[\s.-]?\d{4}(?!\d)";
        var contactLine = lines.FirstOrDefault(line =>
            Regex.IsMatch(line, @"\b(phone|mobile|contact|tel|電話)\b", RegexOptions.IgnoreCase));
        var match = contactLine == null
            ? Match.Empty
            : Regex.Match(contactLine, phonePattern);

        if (!match.Success)
        {
            match = Regex.Match(string.Join(Environment.NewLine, lines), phonePattern);
        }

        if (!match.Success) return string.Empty;
        var digits = Regex.Replace(match.Value, @"\D", string.Empty);
        return digits.Length is >= 10 and <= 15 ? match.Value.Trim() : string.Empty;
    }

    private static string ExtractName(IReadOnlyList<string> lines)
    {
        foreach (var line in lines.Take(12))
        {
            var explicitName = Regex.Match(line, @"^(?:full\s+name|name)\s*[:\-]\s*(.+)$", RegexOptions.IgnoreCase);
            if (explicitName.Success && IsLikelyName(explicitName.Groups[1].Value))
                return explicitName.Groups[1].Value.Trim();
        }

        return lines.Take(8).FirstOrDefault(IsLikelyName) ?? string.Empty;
    }

    private static bool IsLikelyName(string line)
    {
        if (line.Contains('@') || Regex.IsMatch(line, @"\d|https?://|www\.", RegexOptions.IgnoreCase))
            return false;

        var words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (words.Length is < 2 or > 4) return false;
        if (!Regex.IsMatch(line, @"^[\p{L}][\p{L}'’.-]*(?:\s+[\p{L}][\p{L}'’.-]*){1,3}$"))
            return false;

        var excluded = @"\b(resume|curriculum|vitae|summary|profile|experience|developer|engineer|architect|consultant|manager|designer|education|skills|objective|professional|contact|technical|software|frontend|backend)\b";
        return !Regex.IsMatch(line, excluded, RegexOptions.IgnoreCase);
    }

    private static string? ExtractLabeledValue(IReadOnlyList<string> lines, string labelPattern)
    {
        var label = new Regex($@"^\s*(?:{labelPattern})\s*[:\-]\s*(.+?)\s*$", RegexOptions.IgnoreCase);
        foreach (var line in lines)
        {
            var match = label.Match(line);
            if (match.Success) return match.Groups[1].Value.Trim();
        }
        return null;
    }

    private static string ExtractRoleFromHeader(IReadOnlyList<string> lines)
    {
        var roleWords = @"(?:developer|engineer|architect|consultant|analyst|administrator|specialist|designer|scientist|manager)";
        var roleLine = lines.Take(12).FirstOrDefault(line =>
            line.Length <= 80 &&
            line.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length <= 8 &&
            !Regex.IsMatch(line, @"[,;]|\b(looking for|seeking|experience|professional)\b", RegexOptions.IgnoreCase) &&
            Regex.IsMatch(line, roleWords, RegexOptions.IgnoreCase) &&
            !Regex.IsMatch(line, @"\d|@", RegexOptions.IgnoreCase));
        return roleLine ?? string.Empty;
    }

    private static string ExtractExperienceFromSummary(string text)
    {
        var summaryExperience = Regex.Match(
            text,
            @"\b(\d+(?:\.\d+)?\+?\s*(?:years?|yrs?)(?:\s+\d+\s*(?:months?|mos?))?)\s+(?:of\s+)?(?:professional\s+)?experience\b",
            RegexOptions.IgnoreCase);
        if (summaryExperience.Success) return summaryExperience.Groups[1].Value.Trim();

        var experienceLine = Regex.Match(
            text,
            @"\b(\d+(?:\.\d+)?\+?\s*(?:years?|yrs?)(?:\s+\d+\s*(?:months?|mos?))?)\b",
            RegexOptions.IgnoreCase);
        return experienceLine.Success ? experienceLine.Groups[1].Value.Trim() : string.Empty;
    }

    private static List<TechnicalSkill> ExtractSkills(IReadOnlyList<string> lines)
    {
        var skills = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var skill in KnownSkills.OrderByDescending(name => name.Length))
        {
            var skillRegex = new Regex($@"(?<![\w+#]){Regex.Escape(skill)}(?![\w+#])", RegexOptions.IgnoreCase);
            var matchingLines = lines.Where(line => skillRegex.IsMatch(line)).ToList();
            if (matchingLines.Count == 0) continue;

            var normalizedName = skill switch
            {
                "MS SQL Server" => "SQL Server",
                "Microsoft Azure" => "Azure",
                _ => skill
            };
            if (skills.ContainsKey(normalizedName)) continue;

            var expPattern = new Regex(
                $@"(?:^|[,;/])\s*{Regex.Escape(skill)}\s*(?::\s*|\(\s*|\s+)(\d+(?:\.\d+)?\+?\s*(?:years?|yrs?)(?:\s+\d+\s*(?:months?|mos?))?)",
                RegexOptions.IgnoreCase);
            var experience = matchingLines
                .Select(line => expPattern.Match(line))
                .FirstOrDefault(match => match.Success)?.Groups[1].Value.Trim();
            skills[normalizedName] = experience ?? string.Empty;
        }

        return skills.Select(skill => new TechnicalSkill
        {
            Name = skill.Key,
            Experience = skill.Value
        }).ToList();
    }

    private static string ExtractSummary(IReadOnlyList<string> lines)
    {
        for (var i = 0; i < lines.Count; i++)
        {
            if (!Regex.IsMatch(lines[i], @"^(?:professional\s+)?(?:summary|profile|objective)\s*:?\s*$", RegexOptions.IgnoreCase))
                continue;

            var content = new List<string>();
            for (var j = i + 1; j < lines.Count && content.Count < 8; j++)
            {
                if (Regex.IsMatch(lines[j], @"^[A-Z][A-Z\s&/]{2,}:?$") ||
                    Regex.IsMatch(lines[j], @"^(experience|technical expertise|technical skills|skills|education|certifications|projects)\s*:?\s*$", RegexOptions.IgnoreCase))
                    break;
                content.Add(lines[j]);
            }

            if (content.Count > 0) return string.Join(" ", content);
        }
        return string.Empty;
    }
}
