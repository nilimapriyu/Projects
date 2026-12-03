using EmailAutomation.Api.Models;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace EmailAutomation.Api.Services;

public interface ITemplateService
{
    List<EmailTemplate> GetTemplates();
    EmailTemplate? GetTemplateById(string id);
    EmailTemplate AddTemplate(EmailTemplate template);
    EmailTemplate? UpdateTemplate(string id, EmailTemplate template);
    bool DeleteTemplate(string id);
    string RenderTemplate(string templateId, CandidateProfile profile, string? recipientName = null, string? recipientCompany = null);
    string RenderSubject(string templateSubject, CandidateProfile profile, string? recipientName = null, string? recipientCompany = null);
}

public class TemplateService : ITemplateService
{
    private readonly List<EmailTemplate> _templates = new();
    private readonly string _customTemplatesPath =
        Path.Combine(AppContext.BaseDirectory, "data", "custom-templates.json");

    public TemplateService()
    {
        InitializeTemplates();
        LoadCustomTemplates();
    }

    public List<EmailTemplate> GetTemplates() => _templates;

    public EmailTemplate? GetTemplateById(string id) =>
        _templates.FirstOrDefault(t => t.Id.Equals(id, StringComparison.OrdinalIgnoreCase)) ?? _templates.FirstOrDefault();

    public EmailTemplate AddTemplate(EmailTemplate template)
    {
        template.Id = $"custom-{Guid.NewGuid():N}";
        template.Style = "custom";
        template.HtmlBody = ConvertPlainTextToHtml(template.HtmlBody);
        _templates.Add(template);
        SaveCustomTemplates();
        return template;
    }

    public EmailTemplate? UpdateTemplate(string id, EmailTemplate template)
    {
        if (!id.StartsWith("custom-", StringComparison.OrdinalIgnoreCase)) return null;

        var existing = _templates.FirstOrDefault(t =>
            t.Id.Equals(id, StringComparison.OrdinalIgnoreCase) &&
            t.Id.StartsWith("custom-", StringComparison.OrdinalIgnoreCase));
        if (existing == null) return null;

        existing.Name = template.Name;
        existing.Description = template.Description;
        existing.DefaultSubject = template.DefaultSubject;
        existing.HtmlBody = ConvertPlainTextToHtml(template.HtmlBody);
        existing.Style = "custom";
        SaveCustomTemplates();
        return existing;
    }

    public bool DeleteTemplate(string id)
    {
        if (!id.StartsWith("custom-", StringComparison.OrdinalIgnoreCase)) return false;
        var removed = _templates.RemoveAll(t =>
            t.Id.Equals(id, StringComparison.OrdinalIgnoreCase) &&
            t.Id.StartsWith("custom-", StringComparison.OrdinalIgnoreCase));
        if (removed > 0) SaveCustomTemplates();
        return removed > 0;
    }

    public string RenderSubject(string templateSubject, CandidateProfile profile, string? recipientName = null, string? recipientCompany = null)
    {
        var subject = templateSubject;
        subject = subject.Replace("{{Name}}", profile.Name)
                         .Replace("{{TargetRole}}", profile.TargetRole)
                         .Replace("{{TotalExperience}}", profile.TotalExperience)
        .Replace("{{RecipientName}}", recipientName?.Trim() ?? string.Empty)
                         .Replace("{{RecipientCompany}}", string.IsNullOrWhiteSpace(recipientCompany) ? "Your Organization" : recipientCompany);
        return Regex.Replace(subject, @"\s+([,;:!?])", "$1").Trim();
    }

    public string RenderTemplate(string templateId, CandidateProfile profile, string? recipientName = null, string? recipientCompany = null)
    {
        var template = GetTemplateById(templateId);
        if (template == null) return string.Empty;

        var html = template.HtmlBody;
        var salutationName = recipientName?.Trim() ?? string.Empty;
        var companyName = string.IsNullOrWhiteSpace(recipientCompany) ? "your organization" : recipientCompany;
        var salutation = string.IsNullOrWhiteSpace(salutationName)
            ? "Hello,"
            : $"Hello {Escape(salutationName)},";

        var skillsHtml = BuildSkillsHtml(profile.TechnicalSkills, template.Style);

        html = Regex.Replace(html, @"\bHello\s+\{\{RecipientName\}\}\s*,", "Hello,", RegexOptions.IgnoreCase)
                   .Replace("{{Salutation}}", salutation)
                   .Replace("{{RecipientName}}", Escape(salutationName))
                   .Replace("{{RecipientCompany}}", companyName)
                   .Replace("{{Name}}", Escape(profile.Name))
                   .Replace("{{ContactNumber}}", Escape(profile.ContactNumber))
                   .Replace("{{Email}}", Escape(profile.Email))
                   .Replace("{{TargetRole}}", Escape(profile.TargetRole))
                   .Replace("{{TotalExperience}}", Escape(profile.TotalExperience))
                   .Replace("{{RelevantExperience}}", Escape(profile.RelevantExperience))
                   .Replace("{{TechnicalSkillsList}}", skillsHtml)
                   .Replace("{{IntroductionText}}", Escape(profile.IntroductionText))
                   .Replace("{{ClosingText}}", Escape(profile.ClosingText));

        return html;
    }

    private static string ConvertPlainTextToHtml(string content)
    {
        if (string.IsNullOrWhiteSpace(content)) return string.Empty;
        var value = content.Trim();
        var looksLikeHtml = System.Text.RegularExpressions.Regex.IsMatch(
            value,
            @"<(?:p|br|div|h[1-6]|table|ul|ol|li|strong|b|em|i|span)\b[^>]*>",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        if (looksLikeHtml) return value;

        var paragraphs = value
            .Split(new[] { "\r\n\r\n", "\n\n", "\r\r" }, StringSplitOptions.RemoveEmptyEntries);
        return string.Join("\n", paragraphs.Select(paragraph =>
            $"<p>{Escape(paragraph).Replace("\r\n", "<br>").Replace("\n", "<br>").Replace("\r", "<br>")}</p>"));
    }

    private static string Escape(string text) => System.Net.WebUtility.HtmlEncode(text ?? string.Empty);

    private void LoadCustomTemplates()
    {
        try
        {
            if (!File.Exists(_customTemplatesPath)) return;
            var json = File.ReadAllText(_customTemplatesPath);
            var customTemplates = JsonSerializer.Deserialize<List<EmailTemplate>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (customTemplates == null) return;
            foreach (var template in customTemplates.Where(t =>
                         t.Id.StartsWith("custom-", StringComparison.OrdinalIgnoreCase)))
            {
                template.Style = "custom";
                template.HtmlBody = ConvertPlainTextToHtml(template.HtmlBody);
                _templates.Add(template);
            }
        }
        catch
        {
            // A malformed custom-template file should not prevent built-in templates from loading.
        }
    }

    private void SaveCustomTemplates()
    {
        var directory = Path.GetDirectoryName(_customTemplatesPath);
        if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
        var customTemplates = _templates
            .Where(t => t.Id.StartsWith("custom-", StringComparison.OrdinalIgnoreCase))
            .ToList();
        File.WriteAllText(_customTemplatesPath, JsonSerializer.Serialize(customTemplates,
            new JsonSerializerOptions { WriteIndented = true }));
    }

    private static string BuildSkillsHtml(List<TechnicalSkill> skills, string style)
    {
        if (skills == null || skills.Count == 0) return string.Empty;

        if (style == "tech-dark")
        {
            var sb = new System.Text.StringBuilder();
            sb.Append("<div style=\"display:flex; flex-wrap:wrap; gap:8px; margin-top:8px;\">");
            foreach (var s in skills)
            {
                sb.Append($"<span style=\"background:#1e293b; color:#38bdf8; border:1px solid #334155; padding:5px 12px; border-radius:14px; font-size:12.5px; font-family:monospace; display:inline-block; margin:3px 4px 3px 0;\">");
                sb.Append($"{Escape(s.Name)}: <strong style=\"color:#4ade80;\">{Escape(s.Experience)}</strong>");
                sb.Append("</span>");
            }
            sb.Append("</div>");
            return sb.ToString();
        }
        else if (style == "blackwhite")
        {
            var sb = new System.Text.StringBuilder();
            sb.Append("<table style=\"width:100%; border-collapse:collapse; margin-top:8px;\">");
            sb.Append("<thead><tr style=\"background:#f3f4f6;\"><th style=\"border:1px solid #111; padding:6px 10px; text-align:left; font-size:13px;\">Skill / Technology</th><th style=\"border:1px solid #111; padding:6px 10px; text-align:left; font-size:13px;\">Experience</th></tr></thead><tbody>");
            foreach (var s in skills)
            {
                sb.Append($"<tr><td style=\"border:1px solid #333; padding:6px 10px; font-size:13px;\">{Escape(s.Name)}</td><td style=\"border:1px solid #333; padding:6px 10px; font-size:13px; font-weight:bold;\">{Escape(s.Experience)}</td></tr>");
            }
            sb.Append("</tbody></table>");
            return sb.ToString();
        }
        else if (style == "emerald")
        {
            var sb = new System.Text.StringBuilder();
            sb.Append("<div style=\"display:flex; flex-wrap:wrap; gap:8px; margin-top:8px;\">");
            foreach (var s in skills)
            {
                sb.Append($"<span style=\"background:#ecfdf5; color:#065f46; border:1px solid #a7f3d0; padding:5px 12px; border-radius:16px; font-size:13px; font-weight:600; display:inline-block; margin:3px 4px 3px 0;\">");
                sb.Append($"{Escape(s.Name)}: <strong style=\"color:#047857;\">{Escape(s.Experience)}</strong>");
                sb.Append("</span>");
            }
            sb.Append("</div>");
            return sb.ToString();
        }
        else if (style == "crimson")
        {
            var sb = new System.Text.StringBuilder();
            sb.Append("<div style=\"display:flex; flex-wrap:wrap; gap:8px; margin-top:8px;\">");
            foreach (var s in skills)
            {
                sb.Append($"<span style=\"background:#fff1f2; color:#9f1239; border:1px solid #fecdd3; padding:5px 12px; border-radius:6px; font-size:13px; font-weight:600; display:inline-block; margin:3px 4px 3px 0;\">");
                sb.Append($"{Escape(s.Name)}: <strong style=\"color:#be123c;\">{Escape(s.Experience)}</strong>");
                sb.Append("</span>");
            }
            sb.Append("</div>");
            return sb.ToString();
        }
        else if (style == "simple" || style == "formal")
        {
            var sb = new System.Text.StringBuilder();
            sb.Append("<ul style=\"margin:6px 0; padding-left:22px; line-height:1.6;\">");
            foreach (var s in skills)
            {
                sb.Append($"<li style=\"font-size:14px; color:#222;\"><strong>{Escape(s.Name)}:</strong> {Escape(s.Experience)}</li>");
            }
            sb.Append("</ul>");
            return sb.ToString();
        }
        else // modern, corporate, creative, compact, two-column default
        {
            var sb = new System.Text.StringBuilder();
            sb.Append("<div style=\"display:flex; flex-wrap:wrap; gap:8px; margin-top:8px;\">");
            foreach (var s in skills)
            {
                sb.Append($"<span style=\"background:#EEF2FF; color:#4338CA; border:1px solid #C7D2FE; padding:5px 12px; border-radius:16px; font-size:13px; font-weight:600; display:inline-block; margin:3px 4px 3px 0;\">");
                sb.Append($"{Escape(s.Name)}: <strong style=\"color:#312E81;\">{Escape(s.Experience)}</strong>");
                sb.Append("</span>");
            }
            sb.Append("</div>");
            return sb.ToString();
        }
    }

    private void InitializeTemplates()
    {
        // 1. SIMPLE
        _templates.Add(new EmailTemplate
        {
            Id = "simple",
            Name = "1. Clean & Simple",
            Description = "Standard text format with clean bullet points. Ideal for direct HR reach-out.",
            Style = "simple",
            DefaultSubject = "Application for...",
            HtmlBody = @"<!DOCTYPE html>
<html>
<head><meta charset=""utf-8"">
<style>
body { font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Helvetica, Arial, sans-serif; font-size: 14.5px; line-height: 1.6; color: #222222; margin: 0; padding: 20px; background-color: #ffffff; }
.container { max-width: 650px; margin: 0 auto; }
h2 { font-size: 16px; margin: 18px 0 8px 0; color: #111827; border-bottom: 1px solid #e5e7eb; padding-bottom: 4px; text-transform: uppercase; letter-spacing: 0.5px; }
.field-row { margin-bottom: 6px; }
.field-label { font-weight: 600; color: #374151; min-width: 170px; display: inline-block; }
.field-val { color: #111827; }
.footer { margin-top: 25px; border-top: 1px solid #e5e7eb; padding-top: 15px; }
</style>
</head>
<body>
<div class=""container"">
  <p>{{Salutation}}</p>
  <p>I hope you are doing well.</p>
  <p>{{IntroductionText}}</p>
  <p>Please find my profile details below for your consideration:</p>

  <h2>Profile Details</h2>
  <div class=""field-row""><span class=""field-label"">Name:</span> <span class=""field-val""><strong>{{Name}}</strong></span></div>
  <div class=""field-row""><span class=""field-label"">Contact Number:</span> <span class=""field-val""><a href=""tel:{{ContactNumber}}"" style=""color:#2563eb; text-decoration:none;"">{{ContactNumber}}</a></span></div>
  <div class=""field-row""><span class=""field-label"">Email ID:</span> <span class=""field-val""><a href=""mailto:{{Email}}"" style=""color:#2563eb; text-decoration:none;"">{{Email}}</a></span></div>

  <h2>Professional Experience</h2>
  <div class=""field-row""><span class=""field-label"">Total Experience:</span> <span class=""field-val"">{{TotalExperience}}</span></div>
  <div class=""field-row""><span class=""field-label"">Relevant Experience:</span> <span class=""field-val"">{{RelevantExperience}}</span></div>

  <h2>Technical Expertise</h2>
  {{TechnicalSkillsList}}

  <div class=""footer"">
    <p>{{ClosingText}}</p>
    <p style=""margin-top: 15px; margin-bottom: 2px;"">Regards,</p>
    <p style=""font-weight: 700; color: #111827; margin-top: 0;"">{{Name}}</p>
    <p style=""color: #4b5563; font-size: 13px; margin: 0;"">{{ContactNumber}} | {{Email}}</p>
  </div>
</div>
</body>
</html>"
        });

        // 2. MODERN / LOOKS GOOD
        _templates.Add(new EmailTemplate
        {
            Id = "modern",
            Name = "2. Modern & Styled (Looks Good)",
            Description = "Premium responsive layout with gradient header, badge pills for tech stack, and stat cards.",
            Style = "modern",
            DefaultSubject = "Application: {{TargetRole}} | {{Name}} ({{TotalExperience}} Exp)",
            HtmlBody = @"<!DOCTYPE html>
<html>
<head><meta charset=""utf-8""><meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
<style>
body { margin: 0; padding: 20px 10px; background-color: #f8fafc; font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Helvetica, Arial, sans-serif; color: #1e293b; }
.card { max-width: 650px; margin: 0 auto; background: #ffffff; border-radius: 12px; overflow: hidden; box-shadow: 0 4px 15px rgba(0, 0, 0, 0.05); border: 1px solid #e2e8f0; }
.header { background: linear-gradient(135deg, #3b82f6 0%, #1d4ed8 100%); color: #ffffff; padding: 28px 24px; }
.header h1 { margin: 0; font-size: 22px; font-weight: 700; }
.header p { margin: 6px 0 0 0; font-size: 14px; opacity: 0.9; }
.content { padding: 24px; }
.section-title { font-size: 14px; font-weight: 700; text-transform: uppercase; letter-spacing: 0.8px; color: #2563eb; margin: 22px 0 10px 0; border-bottom: 2px solid #eff6ff; padding-bottom: 6px; }
.grid-2 { display: table; width: 100%; border-collapse: separate; border-spacing: 10px; margin: 0 -10px; }
.grid-col { display: table-cell; width: 50%; vertical-align: top; background: #f8fafc; padding: 12px 14px; border-radius: 8px; border: 1px solid #e2e8f0; }
.stat-label { font-size: 11px; text-transform: uppercase; color: #64748b; font-weight: 600; }
.stat-val { font-size: 14.5px; font-weight: 700; color: #0f172a; margin-top: 2px; }
.attachment-alert { background: #f8fafc; border: 1px dashed #cbd5e1; border-radius: 8px; padding: 14px 16px; margin: 20px 0; text-align: center; }
.attachment-badge { display: inline-block; background: #2563eb; color: #ffffff; font-size: 12px; font-weight: 600; padding: 4px 10px; border-radius: 6px; }
.footer { background: #f1f5f9; padding: 18px 24px; border-top: 1px solid #e2e8f0; }
</style>
</head>
<body>
<div class=""card"">
  <div class=""header"">
    <h1>{{Name}}</h1>
    <p>{{TargetRole}} &bull; {{TotalExperience}} Experience</p>
  </div>
  <div class=""content"">
    <p style=""font-size:15px; margin-top:0;"">{{Salutation}}</p>
    <p style=""font-size:14px; line-height:1.6; color:#334155;"">{{IntroductionText}}</p>
    <div class=""section-title"">Quick Profile Overview</div>
    <div class=""grid-2"">
      <div class=""grid-col""><div class=""stat-label"">Candidate Name</div><div class=""stat-val"">{{Name}}</div><div class=""stat-label"" style=""margin-top:8px;"">Contact Number</div><div class=""stat-val""><a href=""tel:{{ContactNumber}}"" style=""color:#2563eb; text-decoration:none;"">{{ContactNumber}}</a></div></div>
      <div class=""grid-col""><div class=""stat-label"">Email Address</div><div class=""stat-val""><a href=""mailto:{{Email}}"" style=""color:#2563eb; text-decoration:none;"">{{Email}}</a></div><div class=""stat-label"" style=""margin-top:8px;"">Target Designation</div><div class=""stat-val"">{{TargetRole}}</div></div>
    </div>
    <div class=""grid-2"">
      <div class=""grid-col""><div class=""stat-label"">Total Experience</div><div class=""stat-val"">{{TotalExperience}} (Relevant: {{RelevantExperience}})</div></div>
    </div>
    <div class=""section-title"">Technical Expertise</div>
    {{TechnicalSkillsList}}
    <div class=""attachment-alert"">
      <span class=""attachment-badge"">&#128206; Documents Attached</span>
      <div style=""font-size:13px; color:#475569; margin-top:4px;"">My updated resume is attached with this email for your review.</div>
    </div>
  </div>
  <div class=""footer"">
    <p style=""margin:0 0 4px 0; font-size:13px; color:#475569;"">{{ClosingText}}</p>
    <p style=""margin:12px 0 2px 0; font-weight:700; color:#0f172a;"">Regards,</p>
    <p style=""margin:0; font-weight:600; color:#2563eb;"">{{Name}}</p>
    <p style=""margin:2px 0 0 0; font-size:12px; color:#64748b;"">{{Email}} | {{ContactNumber}}</p>
  </div>
</div>
</body>
</html>"
        });

        // 3. BLACK & WHITE
        _templates.Add(new EmailTemplate
        {
            Id = "blackwhite",
            Name = "3. Executive Monochrome (Black & White)",
            Description = "High-contrast minimalist layout with bold borders, uppercase titles, and structured tables.",
            Style = "blackwhite",
            DefaultSubject = "Job Application: {{TargetRole}} - {{Name}}",
            HtmlBody = @"<!DOCTYPE html>
<html>
<head><meta charset=""utf-8"">
<style>
body { margin: 0; padding: 25px 15px; background: #ffffff; font-family: 'Helvetica Neue', Helvetica, Arial, sans-serif; color: #111111; line-height: 1.5; }
.wrapper { max-width: 660px; margin: 0 auto; border: 2px solid #000000; padding: 28px; background: #ffffff; }
.header { border-bottom: 2px solid #000000; padding-bottom: 14px; margin-bottom: 20px; }
.header h1 { margin: 0; font-size: 26px; text-transform: uppercase; letter-spacing: 1.5px; font-weight: 900; }
.header-meta { font-size: 13px; font-weight: 600; text-transform: uppercase; letter-spacing: 0.5px; margin-top: 5px; color: #333333; }
.box-title { font-size: 13px; font-weight: 900; text-transform: uppercase; letter-spacing: 1px; background: #000000; color: #ffffff; padding: 4px 8px; margin: 20px 0 10px 0; display: inline-block; }
table.meta-table { width: 100%; border-collapse: collapse; margin-bottom: 12px; }
table.meta-table td { border: 1px solid #000000; padding: 7px 10px; font-size: 13px; vertical-align: middle; }
table.meta-table td.label { font-weight: 700; width: 35%; background: #f5f5f5; text-transform: uppercase; font-size: 11px; letter-spacing: 0.5px; }
.footer { border-top: 2px solid #000000; margin-top: 25px; padding-top: 15px; font-size: 13px; }
</style>
</head>
<body>
<div class=""wrapper"">
  <div class=""header"">
    <h1>{{Name}}</h1>
    <div class=""header-meta"">{{TargetRole}} &bull; {{TotalExperience}} TOTAL EXP</div>
  </div>
  <p>{{Salutation}}</p>
  <p>{{IntroductionText}}</p>
  <div class=""box-title"">01. Profile Summary</div>
  <table class=""meta-table"">
    <tr><td class=""label"">Candidate Name</td><td><strong>{{Name}}</strong></td></tr>
    <tr><td class=""label"">Contact Phone</td><td>{{ContactNumber}}</td></tr>
    <tr><td class=""label"">Email Address</td><td>{{Email}}</td></tr>
  </table>
  <div class=""box-title"">02. Experience & Employment</div>
  <table class=""meta-table"">
    <tr><td class=""label"">Total Experience</td><td>{{TotalExperience}}</td></tr>
    <tr><td class=""label"">Relevant Experience</td><td>{{RelevantExperience}}</td></tr>
  </table>
  <div class=""box-title"">03. Technical Competencies</div>
  {{TechnicalSkillsList}}
  <div class=""footer"">
    <p>{{ClosingText}}</p>
    <p style=""margin-top: 15px; margin-bottom: 2px;"">Respectfully,</p>
    <p style=""font-weight: 800; font-size: 15px; text-transform: uppercase; margin: 0;"">{{Name}}</p>
    <p style=""font-size: 12px; color: #444444; margin: 2px 0 0 0;"">{{Email}} | {{ContactNumber}}</p>
  </div>
</div>
</body>
</html>"
        });

        // 4. TECH DARK MODE
        _templates.Add(new EmailTemplate
        {
            Id = "tech-dark",
            Name = "4. Dark Mode Developer (High-Tech)",
            Description = "Futuristic dark mode theme tailored for software developers with terminal badges and cyan accents.",
            Style = "tech-dark",
            DefaultSubject = "{{TargetRole}} Application // {{Name}} ({{TotalExperience}})",
            HtmlBody = @"<!DOCTYPE html>
<html>
<head><meta charset=""utf-8"">
<style>
body { margin: 0; padding: 25px 10px; background: #090d16; font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Helvetica, Arial, sans-serif; color: #e2e8f0; }
.card { max-width: 650px; margin: 0 auto; background: #0f172a; border-radius: 12px; border: 1px solid #1e293b; overflow: hidden; }
.header { background: #020617; padding: 26px 24px; border-bottom: 1px solid #1e293b; }
.header h1 { margin: 0; font-size: 24px; color: #38bdf8; font-family: monospace; }
.header p { margin: 6px 0 0 0; color: #94a3b8; font-size: 13px; }
.content { padding: 24px; }
.code-box { background: #020617; border: 1px solid #1e293b; border-radius: 8px; padding: 14px 18px; margin-bottom: 20px; font-family: monospace; font-size: 13px; color: #cbd5e1; }
.code-row { margin-bottom: 4px; }
.code-key { color: #f472b6; }
.code-val { color: #4ade80; }
.section-tag { font-family: monospace; font-size: 13px; color: #38bdf8; text-transform: uppercase; margin: 20px 0 10px 0; font-weight: bold; }
.footer { background: #020617; padding: 20px 24px; border-top: 1px solid #1e293b; color: #64748b; font-size: 12.5px; }
</style>
</head>
<body>
<div class=""card"">
  <div class=""header"">
    <h1>&lt;{{Name}} /&gt;</h1>
    <p>// {{TargetRole}} &bull; {{TotalExperience}} EXP</p>
  </div>
  <div class=""content"">
    <p style=""color:#94a3b8;"">{{Salutation}}</p>
    <p style=""line-height:1.6;"">{{IntroductionText}}</p>
    <div class=""section-tag"">// Candidate Snapshot</div>
    <div class=""code-box"">
      <div class=""code-row""><span class=""code-key"">name:</span> <span class=""code-val"">""{{Name}}""</span>,</div>
      <div class=""code-row""><span class=""code-key"">phone:</span> <span class=""code-val"">""{{ContactNumber}}""</span>,</div>
      <div class=""code-row""><span class=""code-key"">email:</span> <span class=""code-val"">""{{Email}}""</span>,</div>
    </div>
    <div class=""section-tag"">// Tech Stack & Proficiencies</div>
    {{TechnicalSkillsList}}
  </div>
  <div class=""footer"">
    <p style=""color:#cbd5e1; margin-top:0;"">{{ClosingText}}</p>
    <p style=""color:#38bdf8; font-weight:bold; margin-bottom:0;"">&rarr; {{Name}} | {{Email}}</p>
  </div>
</div>
</body>
</html>"
        });

        // 5. CORPORATE BLUE
        _templates.Add(new EmailTemplate
        {
            Id = "corporate-blue",
            Name = "5. Corporate Navy (Enterprise)",
            Description = "Trustworthy deep navy styling suited for multinational enterprises, banks, and IT consultancies.",
            Style = "corporate",
            DefaultSubject = "Candidate Profile: {{TargetRole}} - {{Name}}",
            HtmlBody = @"<!DOCTYPE html>
<html>
<head><meta charset=""utf-8"">
<style>
body { margin: 0; padding: 20px 10px; background: #f1f5f9; font-family: 'Segoe UI', Arial, sans-serif; color: #1e293b; }
.card { max-width: 650px; margin: 0 auto; background: #ffffff; border-top: 5px solid #0f172a; box-shadow: 0 4px 12px rgba(0,0,0,0.06); }
.header { padding: 24px 28px 14px 28px; }
.header h1 { margin: 0; font-size: 22px; color: #0f172a; }
.header-sub { color: #64748b; font-size: 13.5px; margin-top: 4px; }
.content { padding: 0 28px 24px 28px; }
.banner-line { height: 1px; background: #e2e8f0; margin: 15px 0; }
.corp-table { width: 100%; border-collapse: collapse; margin-top: 10px; }
.corp-table td { padding: 8px 12px; font-size: 13.5px; border-bottom: 1px solid #f1f5f9; }
.corp-table td.title { width: 35%; color: #475569; font-weight: 600; background: #f8fafc; }
.footer { background: #f8fafc; padding: 18px 28px; border-top: 1px solid #e2e8f0; font-size: 13px; color: #475569; }
</style>
</head>
<body>
<div class=""card"">
  <div class=""header"">
    <h1>{{Name}}</h1>
    <div class=""header-sub"">{{TargetRole}} &bull; {{TotalExperience}} Experience</div>
  </div>
  <div class=""content"">
    <div class=""banner-line""></div>
    <p>{{Salutation}}</p>
    <p>{{IntroductionText}}</p>
    <table class=""corp-table"">
      <tr><td class=""title"">Full Name</td><td><strong>{{Name}}</strong></td></tr>
      <tr><td class=""title"">Contact</td><td>{{ContactNumber}} &bull; {{Email}}</td></tr>
      <tr><td class=""title"">Total / Relevant Exp</td><td>{{TotalExperience}} (Relevant: {{RelevantExperience}})</td></tr>
    </table>
    <h3 style=""font-size:14px; margin-top:20px; color:#0f172a;"">Key Technical Proficiencies</h3>
    {{TechnicalSkillsList}}
  </div>
  <div class=""footer"">
    <p style=""margin:0 0 6px 0;"">{{ClosingText}}</p>
    <strong>{{Name}}</strong> &bull; <a href=""mailto:{{Email}}"" style=""color:#0f172a;"">{{Email}}</a>
  </div>
</div>
</body>
</html>"
        });

        // 6. CREATIVE GRADIENT
        _templates.Add(new EmailTemplate
        {
            Id = "creative-gradient",
            Name = "6. Creative Violet & Coral (Startup)",
            Description = "Dynamic purple & violet gradient theme, ideal for modern tech startups and innovation labs.",
            Style = "creative",
            DefaultSubject = "Hello {{RecipientName}}! Profile: {{Name}} ({{TargetRole}})",
            HtmlBody = @"<!DOCTYPE html>
<html>
<head><meta charset=""utf-8"">
<style>
body { margin: 0; padding: 20px 10px; background: #faf5ff; font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif; color: #2e1065; }
.card { max-width: 650px; margin: 0 auto; background: #ffffff; border-radius: 16px; overflow: hidden; box-shadow: 0 10px 25px rgba(147, 51, 234, 0.08); }
.header { background: linear-gradient(135deg, #7c3aed 0%, #db2777 100%); color: #ffffff; padding: 30px 24px; text-align: center; }
.header h1 { margin: 0; font-size: 25px; }
.header p { margin: 6px 0 0 0; opacity: 0.95; font-size: 14px; }
.content { padding: 26px; }
.pill-row { text-align: center; margin: 15px 0 20px 0; }
.pill { display: inline-block; background: #f3e8ff; color: #7e22ce; padding: 5px 14px; border-radius: 20px; font-size: 13px; font-weight: 600; margin: 3px; }
.footer { background: #faf5ff; padding: 20px 26px; text-align: center; font-size: 13px; color: #6b21a8; }
</style>
</head>
<body>
<div class=""card"">
  <div class=""header"">
    <h1>{{Name}}</h1>
    <p>{{TargetRole}} &bull; {{TotalExperience}} Experience</p>
  </div>
  <div class=""content"">
    <p>{{Salutation}}</p>
    <p>{{IntroductionText}}</p>
    <div class=""pill-row"">
    </div>
    <h3 style=""font-size:15px; color:#7c3aed;"">Technical Competencies</h3>
    {{TechnicalSkillsList}}
  </div>
  <div class=""footer"">
    <p>{{ClosingText}}</p>
    <p style=""font-weight:700; font-size:14px; margin:6px 0 0 0;"">{{Name}} &bull; {{ContactNumber}} &bull; {{Email}}</p>
  </div>
</div>
</body>
</html>"
        });

        // 7. COMPACT SUMMARY (TL;DR)
        _templates.Add(new EmailTemplate
        {
            Id = "compact-summary",
            Name = "7. Compact Recruiter Grid (10-Second TL;DR)",
            Description = "High information density grid designed for fast-paced recruiters to grasp all metrics in 10 seconds.",
            Style = "compact",
            DefaultSubject = "[Summary] {{Name}} - {{TargetRole}} ({{TotalExperience}})",
            HtmlBody = @"<!DOCTYPE html>
<html>
<head><meta charset=""utf-8"">
<style>
body { margin: 0; padding: 15px 10px; background: #ffffff; font-family: Arial, sans-serif; font-size: 13px; color: #1e293b; }
.card { max-width: 640px; margin: 0 auto; border: 1px solid #cbd5e1; border-radius: 6px; padding: 18px; }
.top-bar { display: flex; justify-content: space-between; align-items: center; border-bottom: 2px solid #0284c7; padding-bottom: 8px; margin-bottom: 12px; }
.top-name { font-size: 18px; font-weight: bold; color: #0369a1; }
.table-grid { width: 100%; border-collapse: collapse; margin-bottom: 14px; font-size: 12.5px; }
.table-grid td { border: 1px solid #e2e8f0; padding: 6px 10px; }
.table-grid td.k { background: #f8fafc; font-weight: bold; width: 25%; color: #475569; }
</style>
</head>
<body>
<div class=""card"">
  <div class=""top-bar"">
    <span class=""top-name"">{{Name}}</span>
    <span style=""font-weight:bold; color:#0284c7;"">{{TargetRole}} ({{TotalExperience}})</span>
  </div>
  <p style=""margin:0 0 10px 0;"">{{Salutation}} {{IntroductionText}}</p>
  <table class=""table-grid"">
    <tr><td class=""k"">Email / Phone</td><td>{{Email}} / {{ContactNumber}}</td></tr>
    <tr><td class=""k"">Total / Relevant</td><td>{{TotalExperience}} / {{RelevantExperience}}</td></tr>
  </table>
  <div style=""font-weight:bold; color:#0369a1; margin-bottom:4px;"">Primary Skills:</div>
  {{TechnicalSkillsList}}
  <p style=""margin:12px 0 0 0; color:#475569;"">{{ClosingText}} - <strong>{{Name}}</strong></p>
</div>
</body>
</html>"
        });

        // 8. TWO-COLUMN SPLIT
        _templates.Add(new EmailTemplate
        {
            Id = "two-column",
            Name = "8. Two-Column Split (Sidebar Layout)",
            Description = "Clean two-column split: contact info and tech stats on the left, experience & message on the right.",
            Style = "two-column",
            DefaultSubject = "{{TargetRole}} Application - {{Name}}",
            HtmlBody = @"<!DOCTYPE html>
<html>
<head><meta charset=""utf-8"">
<style>
body { margin: 0; padding: 20px 10px; background: #f8fafc; font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif; color: #1e293b; }
.wrapper { max-width: 660px; margin: 0 auto; background: #ffffff; border-radius: 8px; border: 1px solid #e2e8f0; overflow: hidden; display: table; width: 100%; }
.col-left { width: 35%; display: table-cell; vertical-align: top; background: #f1f5f9; padding: 24px 18px; border-right: 1px solid #e2e8f0; }
.col-right { width: 65%; display: table-cell; vertical-align: top; padding: 24px; }
.side-title { font-size: 11px; text-transform: uppercase; font-weight: bold; color: #64748b; margin-top: 14px; margin-bottom: 2px; }
.side-val { font-size: 13px; font-weight: 600; color: #0f172a; word-break: break-word; }
</style>
</head>
<body>
<div class=""wrapper"">
  <div class=""col-left"">
    <h2 style=""font-size:18px; margin:0 0 4px 0; color:#0f172a;"">{{Name}}</h2>
    <div style=""font-size:12px; color:#2563eb; font-weight:bold;"">{{TargetRole}}</div>
    <div class=""side-title"">Contact</div>
    <div class=""side-val"">{{ContactNumber}}</div>
    <div class=""side-val""><a href=""mailto:{{Email}}"" style=""color:#2563eb;"">{{Email}}</a></div>
  </div>
  <div class=""col-right"">
    <p style=""margin-top:0;"">{{Salutation}}</p>
    <p>{{IntroductionText}}</p>
    <div style=""background:#f8fafc; border-left:3px solid #2563eb; padding:8px 12px; margin:12px 0; font-size:13px;"">
      <strong>Total Experience:</strong> {{TotalExperience}} (Relevant: {{RelevantExperience}})
    </div>
    <h4 style=""margin:16px 0 6px 0; color:#2563eb;"">Technical Skills</h4>
    {{TechnicalSkillsList}}
    <p style=""margin-top:18px; font-size:13px; color:#64748b;"">{{ClosingText}}</p>
    <p style=""font-weight:bold; margin-bottom:0;"">Regards, {{Name}}</p>
  </div>
</div>
</body>
</html>"
        });

        // 9. FORMAL BUSINESS LETTER
        _templates.Add(new EmailTemplate
        {
            Id = "formal-letter",
            Name = "9. Formal Executive Letter (Classic)",
            Description = "Traditional business cover letter format using elegant serif typography and formal layout.",
            Style = "formal",
            DefaultSubject = "Application for the Position of {{TargetRole}} - {{Name}}",
            HtmlBody = @"<!DOCTYPE html>
<html>
<head><meta charset=""utf-8"">
<style>
body { margin: 0; padding: 25px 15px; background: #ffffff; font-family: Georgia, 'Times New Roman', serif; font-size: 15px; line-height: 1.7; color: #1f2937; }
.letter { max-width: 650px; margin: 0 auto; }
.header-meta { border-bottom: 2px solid #111827; padding-bottom: 12px; margin-bottom: 20px; font-family: Arial, sans-serif; }
.header-name { font-size: 22px; font-weight: bold; color: #111827; }
.header-contact { font-size: 13px; color: #4b5563; margin-top: 3px; }
.summary-block { background: #f9fafb; border: 1px solid #e5e7eb; padding: 14px 18px; margin: 18px 0; font-family: Arial, sans-serif; font-size: 13.5px; }
</style>
</head>
<body>
<div class=""letter"">
  <div class=""header-meta"">
    <div class=""header-name"">{{Name}}</div>
    <div class=""header-contact"">{{TargetRole}} | {{Email}} | {{ContactNumber}}</div>
  </div>
  <p>{{Salutation}}</p>
  <p>{{IntroductionText}}</p>
  <div class=""summary-block"">
    <strong>Key Profile Highlights:</strong>
    <ul style=""margin:8px 0 4px 0; padding-left:20px;"">
      <li><strong>Total Experience:</strong> {{TotalExperience}} (Relevant: {{RelevantExperience}})</li>
    </ul>
  </div>
  <p style=""font-family:Arial, sans-serif; font-weight:bold; margin-bottom:4px; font-size:14px;"">Technical Skills & Proficiencies:</p>
  {{TechnicalSkillsList}}
  <p style=""margin-top:20px;"">{{ClosingText}}</p>
  <p style=""margin-top:20px; margin-bottom:0;"">Sincerely,</p>
  <p style=""font-weight:bold; margin-top:2px;"">{{Name}}</p>
</div>
</body>
</html>"
        });

        // 10. EMERALD FRESH
        _templates.Add(new EmailTemplate
        {
            Id = "emerald-fresh",
            Name = "10. Emerald & Mint (Growth Theme)",
            Description = "Fresh forest green & mint accent layout symbolizing growth, balance, and engineering excellence.",
            Style = "emerald",
            DefaultSubject = "{{TargetRole}} - {{Name}} ({{TotalExperience}} Experience)",
            HtmlBody = @"<!DOCTYPE html>
<html>
<head><meta charset=""utf-8"">
<style>
body { margin: 0; padding: 20px 10px; background: #f0fdf4; font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif; color: #064e3b; }
.card { max-width: 650px; margin: 0 auto; background: #ffffff; border-radius: 12px; overflow: hidden; box-shadow: 0 4px 15px rgba(5, 150, 105, 0.08); border: 1px solid #bbf7d0; }
.header { background: linear-gradient(135deg, #059669 0%, #047857 100%); color: #ffffff; padding: 26px 24px; }
.header h1 { margin: 0; font-size: 24px; }
.header p { margin: 4px 0 0 0; opacity: 0.9; font-size: 13.5px; }
.content { padding: 24px; }
.stat-box { display: flex; flex-wrap: wrap; gap: 10px; margin: 15px 0; }
.stat-item { background: #f0fdf4; border: 1px solid #86efac; border-radius: 8px; padding: 10px 14px; flex: 1; min-width: 130px; }
.stat-title { font-size: 11px; text-transform: uppercase; color: #059669; font-weight: bold; }
.stat-data { font-size: 14px; font-weight: bold; color: #064e3b; margin-top: 2px; }
.footer { background: #f0fdf4; padding: 18px 24px; border-top: 1px solid #bbf7d0; text-align: left; }
</style>
</head>
<body>
<div class=""card"">
  <div class=""header"">
    <h1>{{Name}}</h1>
    <p>{{TargetRole}} &bull; {{TotalExperience}} Exp</p>
  </div>
  <div class=""content"">
    <p style=""margin-top:0;"">{{Salutation}}</p>
    <p style=""color:#1f2937; line-height:1.6;"">{{IntroductionText}}</p>
    <div class=""stat-box"">
      <div class=""stat-item""><div class=""stat-title"">Experience</div><div class=""stat-data"">{{TotalExperience}}</div></div>
    </div>
    <h3 style=""color:#059669; font-size:14.5px; margin-top:20px;"">Technical Skills Matrix</h3>
    {{TechnicalSkillsList}}
  </div>
  <div class=""footer"">
    <p style=""margin:0 0 4px 0; font-size:13px; color:#064e3b;"">{{ClosingText}}</p>
    <strong>{{Name}}</strong> &bull; {{Email}} &bull; {{ContactNumber}}
  </div>
</div>
</body>
</html>"
        });

        // 11. BOLD CRIMSON
        _templates.Add(new EmailTemplate
        {
            Id = "bold-crimson",
            Name = "11. High-Impact Crimson & Charcoal",
            Description = "Striking crimson red and slate accent layout designed to command attention and highlight key metrics.",
            Style = "crimson",
            DefaultSubject = "[Profile Application] {{TargetRole}} - {{Name}}",
            HtmlBody = @"<!DOCTYPE html>
<html>
<head><meta charset=""utf-8"">
<style>
body { margin: 0; padding: 20px 10px; background: #fff1f2; font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif; color: #1e293b; }
.card { max-width: 650px; margin: 0 auto; background: #ffffff; border-radius: 8px; overflow: hidden; border-top: 6px solid #e11d48; box-shadow: 0 4px 15px rgba(225, 29, 72, 0.08); }
.header { padding: 24px; border-bottom: 1px solid #fecdd3; }
.header h1 { margin: 0; font-size: 24px; color: #9f1239; }
.header p { margin: 4px 0 0 0; color: #64748b; font-size: 13.5px; }
.content { padding: 24px; }
.footer { background: #fff1f2; padding: 18px 24px; border-top: 1px solid #fecdd3; font-size: 13px; color: #881337; }
</style>
</head>
<body>
<div class=""card"">
  <div class=""header"">
    <h1>{{Name}}</h1>
    <p>{{TargetRole}} &bull; {{TotalExperience}} Exp</p>
  </div>
  <div class=""content"">
    <p style=""margin-top:0;"">{{Salutation}}</p>
    <p style=""line-height:1.6;"">{{IntroductionText}}</p>
    <div style=""background:#f8fafc; border:1px solid #e2e8f0; border-radius:6px; padding:12px 16px; margin:16px 0;"">
      <strong>Contact:</strong> {{ContactNumber}} | {{Email}}<br>
    </div>
    <h3 style=""color:#e11d48; font-size:14.5px;"">Core Technologies</h3>
    {{TechnicalSkillsList}}
  </div>
  <div class=""footer"">
    <p style=""margin:0 0 4px 0;"">{{ClosingText}}</p>
    <strong>{{Name}}</strong> &bull; {{Email}} &bull; {{ContactNumber}}
  </div>
</div>
</body>
</html>"
        });
    }
}
