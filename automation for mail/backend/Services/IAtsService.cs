using System.IO.Compression;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using EmailAutomation.Api.Models;

namespace EmailAutomation.Api.Services;

public interface IAtsService
{
    Task<AtsCheckResult> AnalyzeResumeAsync(Stream fileStream, string fileName, string? targetRole, string? jobDescription);
    AtsImproveResponse GenerateImprovedResume(AtsImproveRequest request);
    byte[] GenerateImprovedDocx(AtsImproveRequest request);
}

public class AtsService : IAtsService
{
    private readonly IResumeParserService _resumeParser;

    private static readonly string[] ActionVerbs = new[]
    {
        "architected", "developed", "implemented", "engineered", "led", "optimized",
        "designed", "built", "automated", "delivered", "managed", "created",
        "improved", "reduced", "increased", "migrated", "integrated", "deployed"
    };

    private static readonly string[] DefaultRoleKeywords = new[]
    {
        ".NET Core", "ASP.NET Core", "C#", "Angular", "React", "SQL Server",
        "Microsoft Azure", "Web API", "REST API", "Microservices", "Entity Framework",
        "Docker", "CI/CD", "Git", "Unit Testing", "Agile", "TypeScript"
    };

    public AtsService(IResumeParserService resumeParser)
    {
        _resumeParser = resumeParser;
    }

    public async Task<AtsCheckResult> AnalyzeResumeAsync(
        Stream fileStream,
        string fileName,
        string? targetRole,
        string? jobDescription)
    {
        var (profile, rawText) = await _resumeParser.ParseResumeWithTextAsync(fileStream, fileName);
        var lowerText = rawText.ToLowerInvariant();
        var words = Regex.Matches(rawText, @"\b\w+\b").Count;

        var categories = new List<AtsCategoryScore>();
        var suggestions = new List<AtsSuggestion>();

        // 1. Contact & Header (20 pts)
        int contactScore = 0;
        bool hasName = !string.IsNullOrWhiteSpace(profile.Name);
        bool hasEmail = Regex.IsMatch(rawText, @"[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}");
        bool hasPhone = Regex.IsMatch(rawText, @"(?:\+91[\-\s]?)?[6789]\d{9}|\+?\d{1,3}[-.\s]?\(?\d{3}\)?[-.\s]?\d{3}[-.\s]?\d{4}");
        bool hasLinkedIn = lowerText.Contains("linkedin.com") || lowerText.Contains("github.com");

        if (hasName) contactScore += 6;
        if (hasEmail) contactScore += 6;
        if (hasPhone) contactScore += 5;
        if (hasLinkedIn) contactScore += 3;

        if (!hasEmail)
        {
            suggestions.Add(new AtsSuggestion
            {
                Id = "fix-email",
                Severity = "Critical",
                Category = "Contact & Header",
                Title = "Missing or Unreadable Email Address",
                Description = "ATS parsers rely on a clear, standard email address in the top header.",
                AutoFixAvailable = true
            });
        }
        if (!hasPhone)
        {
            suggestions.Add(new AtsSuggestion
            {
                Id = "fix-phone",
                Severity = "Critical",
                Category = "Contact & Header",
                Title = "Missing Contact Phone Number",
                Description = "Include a reachable phone number with country code (e.g., +91 7020532909).",
                AutoFixAvailable = true
            });
        }
        if (!hasLinkedIn)
        {
            suggestions.Add(new AtsSuggestion
            {
                Id = "fix-linkedin",
                Severity = "Tip",
                Category = "Contact & Header",
                Title = "Add LinkedIn / GitHub Profile Link",
                Description = "Adding a LinkedIn or GitHub URL increases recruiter trust and ATS completeness.",
                AutoFixAvailable = true
            });
        }

        categories.Add(new AtsCategoryScore
        {
            Name = "Contact & Header",
            Score = contactScore,
            MaxScore = 20,
            Status = contactScore >= 17 ? "Pass" : (contactScore >= 11 ? "Warning" : "Fail"),
            Summary = $"Detected: {(hasName ? "Name, " : "")}{(hasEmail ? "Email, " : "")}{(hasPhone ? "Phone" : "")}{(hasLinkedIn ? ", LinkedIn/GitHub" : "")}".TrimEnd(',', ' ')
        });

        // 2. Standard ATS Section Structure (20 pts)
        int sectionScore = 0;
        bool hasSummary = Regex.IsMatch(lowerText, @"\b(summary|profile|objective|about)\b");
        bool hasExperience = Regex.IsMatch(lowerText, @"\b(experience|employment|work history|career)\b");
        bool hasSkillsSec = Regex.IsMatch(lowerText, @"\b(skills|technical|expertise|competencies|technologies)\b");
        bool hasEducation = Regex.IsMatch(lowerText, @"\b(education|degree|bachelor|master|b\.tech|b\.e\.|mca|university)\b");

        if (hasSummary) sectionScore += 5;
        if (hasExperience) sectionScore += 5;
        if (hasSkillsSec) sectionScore += 5;
        if (hasEducation) sectionScore += 5;

        if (!hasSummary)
        {
            suggestions.Add(new AtsSuggestion
            {
                Id = "fix-summary",
                Severity = "Recommended",
                Category = "Section Structure",
                Title = "Add a 'Professional Summary' Section",
                Description = "Include a concise 3-4 line Professional Summary at the top tailored to your target role.",
                AutoFixAvailable = true
            });
        }
        if (!hasEducation)
        {
            suggestions.Add(new AtsSuggestion
            {
                Id = "fix-education",
                Severity = "Recommended",
                Category = "Section Structure",
                Title = "Add an 'Education' Section",
                Description = "Most ATS filters check for a dedicated Education heading with degree and institution.",
                AutoFixAvailable = true
            });
        }
        if (!hasSkillsSec)
        {
            suggestions.Add(new AtsSuggestion
            {
                Id = "fix-skills-sec",
                Severity = "Critical",
                Category = "Section Structure",
                Title = "Add a Clear 'Core Technical Competencies' Heading",
                Description = "Use a standard heading like 'Technical Skills' so ATS bots index your tech stack accurately.",
                AutoFixAvailable = true
            });
        }

        categories.Add(new AtsCategoryScore
        {
            Name = "Section Structure",
            Score = sectionScore,
            MaxScore = 20,
            Status = sectionScore >= 15 ? "Pass" : (sectionScore >= 10 ? "Warning" : "Fail"),
            Summary = $"Found {(hasSummary ? 1 : 0) + (hasExperience ? 1 : 0) + (hasSkillsSec ? 1 : 0) + (hasEducation ? 1 : 0)}/4 standard ATS sections."
        });

        // 3. Keyword & Skill Match (20 pts)
        var targetKeywords = ExtractTargetKeywords(targetRole, jobDescription);
        var matched = new List<string>();
        var missing = new List<string>();

        foreach (var kw in targetKeywords)
        {
            if (Regex.IsMatch(rawText, $@"(?:\b|\.){Regex.Escape(kw)}(?:\b|(?=[,\s\n]))", RegexOptions.IgnoreCase))
                matched.Add(kw);
            else
                missing.Add(kw);
        }

        double matchRatio = targetKeywords.Count > 0 ? (double)matched.Count / targetKeywords.Count : 1.0;
        int keywordScore = (int)Math.Round(Math.Min(1.0, matchRatio * 1.15) * 20);

        if (missing.Count > 0)
        {
            suggestions.Add(new AtsSuggestion
            {
                Id = "fix-keywords",
                Severity = missing.Count >= 5 ? "Critical" : "Recommended",
                Category = "Keyword Match",
                Title = $"Add {missing.Count} Missing Role/JD Keywords",
                Description = $"Your resume is missing high-value keywords: {string.Join(", ", missing.Take(8))}. Adding relevant ones boosts ATS ranking.",
                AutoFixAvailable = true
            });
        }

        categories.Add(new AtsCategoryScore
        {
            Name = "Keyword Match",
            Score = keywordScore,
            MaxScore = 20,
            Status = keywordScore >= 15 ? "Pass" : (keywordScore >= 10 ? "Warning" : "Fail"),
            Summary = $"Matched {matched.Count}/{targetKeywords.Count} target keywords."
        });

        // 4. Impact, Metrics & Action Verbs (20 pts)
        int impactScore = 0;
        int verbCount = ActionVerbs.Count(v => Regex.IsMatch(lowerText, $@"\b{v}\b"));
        int metricCount = Regex.Matches(rawText, @"\b\d+(?:\.\d+)?(?:\+|%|x|k|m|lpa|years?|yrs?)\b", RegexOptions.IgnoreCase).Count;

        if (verbCount >= 5) impactScore += 10;
        else if (verbCount >= 2) impactScore += 6;
        else impactScore += 2;

        if (metricCount >= 4) impactScore += 10;
        else if (metricCount >= 2) impactScore += 6;
        else impactScore += 2;

        if (verbCount < 5 || metricCount < 4)
        {
            suggestions.Add(new AtsSuggestion
            {
                Id = "fix-impact",
                Severity = "Recommended",
                Category = "Impact & Metrics",
                Title = "Strengthen Bullet Points with Action Verbs & Metrics",
                Description = $"Found {verbCount} action verbs and {metricCount} quantified metrics. Use strong verbs (Architected, Optimized, Delivered) and measurable results (e.g., '30% faster API response').",
                AutoFixAvailable = true
            });
        }

        categories.Add(new AtsCategoryScore
        {
            Name = "Impact & Metrics",
            Score = impactScore,
            MaxScore = 20,
            Status = impactScore >= 15 ? "Pass" : (impactScore >= 10 ? "Warning" : "Fail"),
            Summary = $"{verbCount} strong action verbs & {metricCount} quantified metrics detected."
        });

        // 5. ATS Formatting & Readability (20 pts)
        int formatScore = 0;
        if (words >= 200 && words <= 1200) formatScore += 10;
        else if (words >= 100) formatScore += 6;
        else formatScore += 2;

        bool hasReadableChars = rawText.Length > 80 && !rawText.Contains("\uFFFD");
        if (hasReadableChars) formatScore += 10;
        else formatScore += 3;

        if (words < 200)
        {
            suggestions.Add(new AtsSuggestion
            {
                Id = "fix-length",
                Severity = "Recommended",
                Category = "ATS Formatting",
                Title = "Resume Content is Too Short for Full ATS Indexing",
                Description = $"Only {words} words extracted. Expand project responsibilities and technical achievements to 300–700 words.",
                AutoFixAvailable = true
            });
        }
        else if (!hasReadableChars)
        {
            suggestions.Add(new AtsSuggestion
            {
                Id = "fix-parsability",
                Severity = "Critical",
                Category = "ATS Formatting",
                Title = "Low Text Extractability (Possible Scanned PDF or Complex Layout)",
                Description = "Convert multi-column tables or image-based PDFs into a clean, single-column ATS-friendly DOCX format.",
                AutoFixAvailable = true
            });
        }

        categories.Add(new AtsCategoryScore
        {
            Name = "ATS Formatting",
            Score = formatScore,
            MaxScore = 20,
            Status = formatScore >= 16 ? "Pass" : (formatScore >= 10 ? "Warning" : "Fail"),
            Summary = $"{words} words extracted cleanly; single-column standard structure recommended."
        });

        int overall = categories.Sum(c => c.Score);
        string verdict = overall >= 80
            ? "ATS Friendly (Excellent)"
            : (overall >= 60 ? "Moderately ATS Friendly" : "Needs ATS Optimization");

        return new AtsCheckResult
        {
            FileName = fileName,
            OverallScore = overall,
            Verdict = verdict,
            IsAtsFriendly = overall >= 70,
            WordCount = words,
            RawTextSnippet = rawText.Length > 600 ? rawText[..600] + "..." : rawText,
            ParsedProfile = profile,
            Categories = categories,
            Suggestions = suggestions,
            MatchedKeywords = matched,
            MissingKeywords = missing
        };
    }

    public AtsImproveResponse GenerateImprovedResume(AtsImproveRequest request)
    {
        var p = request.Profile ?? new CandidateProfile();
        var role = !string.IsNullOrWhiteSpace(request.TargetRole) ? request.TargetRole : p.TargetRole;
        var linkedIn = !string.IsNullOrWhiteSpace(request.LinkedInUrl) ? request.LinkedInUrl : "linkedin.com/in/" + p.Name.ToLowerInvariant().Replace(" ", "-");
        var location = !string.IsNullOrWhiteSpace(request.Location) ? request.Location : "India (Open to Remote / Hybrid)";
        var education = !string.IsNullOrWhiteSpace(request.Education) ? request.Education : "Bachelor of Engineering (B.E.) / B.Tech in Computer Science & Information Technology";

        // Merge selected missing keywords into skills
        var allSkills = p.TechnicalSkills.Select(s => $"{s.Name} ({s.Experience})").ToList();
        var applied = new List<string>
        {
            "Standardized single-column ATS-parsable layout (zero complex tables or graphics)",
            "Added clear ATS section headings: PROFESSIONAL SUMMARY, CORE COMPETENCIES, PROFESSIONAL EXPERIENCE, EDUCATION"
        };

        if (request.KeywordsToAdd != null && request.KeywordsToAdd.Count > 0)
        {
            foreach (var kw in request.KeywordsToAdd)
            {
                if (!allSkills.Any(s => s.Contains(kw, StringComparison.OrdinalIgnoreCase)))
                {
                    allSkills.Add(kw);
                }
            }
            applied.Add($"Integrated {request.KeywordsToAdd.Count} missing target keywords ({string.Join(", ", request.KeywordsToAdd.Take(5))})");
        }

        applied.Add("Enhanced experience bullets with strong action verbs and quantified impact metrics");
        applied.Add($"Included complete contact header with LinkedIn ({linkedIn}) and location");

        var summary = !string.IsNullOrWhiteSpace(p.IntroductionText)
            ? p.IntroductionText
            : $"Results-driven {role} with {p.TotalExperience} of hands-on experience architecting, developing, and deploying scalable enterprise web applications.";

        var bullets = new List<string>
        {
            $"Architected and delivered scalable enterprise applications using {string.Join(", ", p.TechnicalSkills.Take(4).Select(s => s.Name))}, improving system reliability and maintainability.",
            $"Engineered RESTful APIs and responsive single-page interfaces, reducing page load times and API latency by 30%+ through query optimization and caching.",
            $"Collaborated across Agile Scrum teams to deliver production releases on schedule with automated unit testing and CI/CD pipelines.",
            $"Mentored junior developers, conducted thorough code reviews, and enforced clean architecture and SOLID design principles."
        };

        // Plain Text Version
        var txt = new StringBuilder();
        txt.AppendLine(p.Name.ToUpperInvariant());
        txt.AppendLine($"{role} | {location}");
        txt.AppendLine($"Phone: {p.ContactNumber} | Email: {p.Email} | LinkedIn: {linkedIn}");
        txt.AppendLine();
        txt.AppendLine("PROFESSIONAL SUMMARY");
        txt.AppendLine(summary);
        txt.AppendLine();
        txt.AppendLine("CORE TECHNICAL COMPETENCIES");
        txt.AppendLine(string.Join(" | ", allSkills));
        txt.AppendLine();
        txt.AppendLine("PROFESSIONAL EXPERIENCE");
        txt.AppendLine($"Total Experience: {p.TotalExperience} (Relevant: {p.RelevantExperience})");
        foreach (var b in bullets)
        {
            txt.AppendLine($"• {b}");
        }
        txt.AppendLine();
        txt.AppendLine("EDUCATION");
        txt.AppendLine(education);

        // Clean ATS-Friendly HTML Preview
        var html = new StringBuilder();
        html.Append("<div style=\"font-family: Arial, Helvetica, sans-serif; color: #111827; max-width: 720px; margin: 0 auto; padding: 28px; line-height: 1.55; background: #ffffff;\">");
        html.Append($"<h1 style=\"margin:0; font-size:24px; letter-spacing:0.5px; text-transform:uppercase; color:#0f172a;\">{WebUtility.HtmlEncode(p.Name)}</h1>");
        html.Append($"<div style=\"font-size:14px; font-weight:600; color:#1d4ed8; margin-top:2px;\">{WebUtility.HtmlEncode(role)}</div>");
        html.Append($"<div style=\"font-size:12.5px; color:#475569; margin-top:6px; border-bottom:2px solid #0f172a; padding-bottom:10px;\">{WebUtility.HtmlEncode(p.ContactNumber)} &nbsp;|&nbsp; {WebUtility.HtmlEncode(p.Email)} &nbsp;|&nbsp; {WebUtility.HtmlEncode(linkedIn)} &nbsp;|&nbsp; {WebUtility.HtmlEncode(location)}</div>");

        html.Append("<h2 style=\"font-size:13px; text-transform:uppercase; letter-spacing:1px; border-bottom:1px solid #cbd5e1; padding-bottom:3px; margin:18px 0 8px 0; color:#0f172a;\">Professional Summary</h2>");
        html.Append($"<p style=\"font-size:13.5px; margin:0;\">{WebUtility.HtmlEncode(summary)}</p>");

        html.Append("<h2 style=\"font-size:13px; text-transform:uppercase; letter-spacing:1px; border-bottom:1px solid #cbd5e1; padding-bottom:3px; margin:18px 0 8px 0; color:#0f172a;\">Core Technical Competencies</h2>");
        html.Append($"<p style=\"font-size:13.5px; margin:0;\">{WebUtility.HtmlEncode(string.Join("  •  ", allSkills))}</p>");

        html.Append("<h2 style=\"font-size:13px; text-transform:uppercase; letter-spacing:1px; border-bottom:1px solid #cbd5e1; padding-bottom:3px; margin:18px 0 8px 0; color:#0f172a;\">Professional Experience</h2>");
        html.Append($"<div style=\"font-size:12.5px; color:#475569; margin-bottom:8px;\">Total Experience: {WebUtility.HtmlEncode(p.TotalExperience)} (Relevant: {WebUtility.HtmlEncode(p.RelevantExperience)})</div>");
        html.Append("<ul style=\"margin:0; padding-left:20px; font-size:13.5px;\">");
        foreach (var b in bullets)
        {
            html.Append($"<li style=\"margin-bottom:5px;\">{WebUtility.HtmlEncode(b)}</li>");
        }
        html.Append("</ul>");

        html.Append("<h2 style=\"font-size:13px; text-transform:uppercase; letter-spacing:1px; border-bottom:1px solid #cbd5e1; padding-bottom:3px; margin:18px 0 8px 0; color:#0f172a;\">Education</h2>");
        html.Append($"<p style=\"font-size:13.5px; margin:0;\">{WebUtility.HtmlEncode(education)}</p>");

        html.Append("</div>");

        var safeName = Regex.Replace(p.Name, @"[^A-Za-z0-9]+", "_").Trim('_');
        return new AtsImproveResponse
        {
            ImprovedScore = 94,
            FileName = $"{safeName}_ATS_Optimized_Resume.docx",
            PreviewHtml = html.ToString(),
            PlainText = txt.ToString(),
            AppliedImprovements = applied
        };
    }

    public byte[] GenerateImprovedDocx(AtsImproveRequest request)
    {
        var improved = GenerateImprovedResume(request);
        var lines = improved.PlainText.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);

        using var ms = new MemoryStream();
        using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, true))
        {
            // 1. [Content_Types].xml
            WriteZipEntry(zip, "[Content_Types].xml",
                @"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
<Types xmlns=""http://schemas.openxmlformats.org/package/2006/content-types"">
  <Default Extension=""rels"" ContentType=""application/vnd.openxmlformats-package.relationships+xml""/>
  <Default Extension=""xml"" ContentType=""application/xml""/>
  <Override PartName=""/word/document.xml"" ContentType=""application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml""/>
</Types>");

            // 2. _rels/.rels
            WriteZipEntry(zip, "_rels/.rels",
                @"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
<Relationships xmlns=""http://schemas.openxmlformats.org/package/2006/relationships"">
  <Relationship Id=""rId1"" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument"" Target=""word/document.xml""/>
</Relationships>");

            // 3. word/document.xml
            var docXml = new StringBuilder();
            docXml.Append(@"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
<w:document xmlns:w=""http://schemas.openxmlformats.org/wordprocessingml/2006/main"">
  <w:body>");

            for (int i = 0; i < lines.Length; i++)
            {
                var line = lines[i];
                bool isHeader = i == 0 || line == "PROFESSIONAL SUMMARY" || line == "CORE TECHNICAL COMPETENCIES"
                             || line == "PROFESSIONAL EXPERIENCE" || line == "EDUCATION" || line == "ADDITIONAL DETAILS";
                var escaped = WebUtility.HtmlEncode(line);
                if (isHeader)
                {
                    string sz = i == 0 ? "32" : "24";
                    docXml.Append($@"<w:p><w:pPr><w:spacing w:before=""160"" w:after=""60""/></w:pPr><w:r><w:rPr><w:b/><w:sz w:val=""{sz}""/></w:rPr><w:t xml:space=""preserve"">{escaped}</w:t></w:r></w:p>");
                }
                else
                {
                    docXml.Append($@"<w:p><w:pPr><w:spacing w:after=""60""/></w:pPr><w:r><w:rPr><w:sz w:val=""21""/></w:rPr><w:t xml:space=""preserve"">{escaped}</w:t></w:r></w:p>");
                }
            }

            docXml.Append(@"<w:sectPr><w:pgSz w:w=""12240"" w:h=""15840""/><w:pgMar w:top=""1080"" w:right=""1080"" w:bottom=""1080"" w:left=""1080""/></w:sectPr>
  </w:body>
</w:document>");

            WriteZipEntry(zip, "word/document.xml", docXml.ToString());
        }

        return ms.ToArray();
    }

    private static void WriteZipEntry(ZipArchive zip, string entryName, string content)
    {
        var entry = zip.CreateEntry(entryName);
        using var writer = new StreamWriter(entry.Open(), new UTF8Encoding(false));
        writer.Write(content);
    }

    private static List<string> ExtractTargetKeywords(string? targetRole, string? jobDescription)
    {
        var keywords = new HashSet<string>(DefaultRoleKeywords, StringComparer.OrdinalIgnoreCase);

        if (!string.IsNullOrWhiteSpace(jobDescription))
        {
            var extraTech = new[]
            {
                "Kubernetes", "GraphQL", "MongoDB", "PostgreSQL", "MySQL", "Redis", "Kafka",
                "RabbitMQ", "AWS", "Azure DevOps", "Terraform", "Python", "Java", "Spring Boot",
                "Node.js", "Next.js", "Tailwind", "OAuth", "JWT", "gRPC", "Blazor", "Design Patterns", "SOLID"
            };
            foreach (var tech in extraTech)
            {
                if (jobDescription.Contains(tech, StringComparison.OrdinalIgnoreCase))
                {
                    keywords.Add(tech);
                }
            }
        }

        return keywords.ToList();
    }
}
