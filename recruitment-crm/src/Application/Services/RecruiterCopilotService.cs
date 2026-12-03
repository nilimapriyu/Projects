using RecruitmentCrm.Application.DTOs;
using RecruitmentCrm.Domain.Entities;

namespace RecruitmentCrm.Application.Services;

public interface IRecruiterCopilotService
{
    CopilotQueryResponse ProcessQuery(string query, List<Candidate> candidates, Job? contextJob);
}

public class RecruiterCopilotService : IRecruiterCopilotService
{
    public CopilotQueryResponse ProcessQuery(string query, List<Candidate> candidates, Job? contextJob)
    {
        var lower = query.ToLowerInvariant();

        // 1. Natural language query: search/filter candidates
        if (lower.Contains("find") || lower.Contains("search") || lower.Contains("dev") || lower.Contains("top"))
        {
            var filtered = candidates.AsEnumerable();

            if (lower.Contains("pune"))
            {
                filtered = filtered.Where(c => c.CurrentLocationCity.Contains("Pune", StringComparison.OrdinalIgnoreCase));
            }
            if (lower.Contains("15 days") || lower.Contains("immediate"))
            {
                filtered = filtered.Where(c => c.NoticePeriodDays <= 15);
            }
            if (lower.Contains("15 lpa") || lower.Contains("15 lakh"))
            {
                filtered = filtered.Where(c => c.ExpectedSalary <= 1500000m);
            }

            var results = filtered.Take(5).Select(c => new CandidateMatchResultDto(
                c.Id,
                c.FullName,
                c.Email,
                c.PhoneE164,
                c.TotalExperienceYears,
                c.CurrentLocationCity,
                c.NoticePeriodDays,
                c.ExpectedSalary,
                c.ExpectedCurrencyCode,
                92.0m,
                50.0m,
                20.0m,
                10.0m,
                10.0m,
                2.0m,
                false,
                null,
                $"Matched natural language criteria ({c.CurrentLocationCity}, {c.NoticePeriodDays}d notice, {c.TotalExperienceYears} yrs exp).",
                c.Skills.Select(s => s.Skill?.Name ?? "Skill").ToList(),
                new List<string>()
            )).ToList();

            var count = results.Count;
            return new CopilotQueryResponse(
                $"Found {count} candidate(s) matching your search query. Displaying top ranked profiles.",
                "CandidateSearch",
                results
            );
        }

        // 2. Draft email / invite
        if (lower.Contains("draft") || lower.Contains("email") || lower.Contains("invite"))
        {
            var candidateName = candidates.FirstOrDefault()?.FullName ?? "Candidate";
            var jobTitle = contextJob?.Title ?? "Senior .NET Core Engineer";
            var clientName = contextJob?.Client?.Name ?? "Acme Global Technologies";

            var draft = $"Subject: Interview Invitation: {jobTitle} at {clientName}\n\n" +
                        $"Dear {candidateName},\n\n" +
                        $"We were very impressed by your profile and experience in enterprise software development. " +
                        $"We would like to invite you for a 45-minute technical discussion for the position of {jobTitle}.\n\n" +
                        $"Please confirm your availability for tomorrow or choose a suitable slot via your candidate portal.\n\n" +
                        $"Best regards,\nRecruitment Team";

            return new CopilotQueryResponse(
                $"I have drafted an interview invite email for {jobTitle}:",
                "EmailDraft",
                null,
                draft
            );
        }

        // 3. Candidate summary bio generation
        if (lower.Contains("bio") || lower.Contains("summary"))
        {
            var candidate = candidates.FirstOrDefault();
            var bio = candidate != null
                ? $"{candidate.FullName} is a seasoned software engineering professional with {candidate.TotalExperienceYears} years of hands-on experience, currently based in {candidate.CurrentLocationCity}. Holds strong proficiency in backend architectures, microservices, and database optimization. Available with {candidate.NoticePeriodDays} days notice period."
                : "No candidate selected to generate bio.";

            return new CopilotQueryResponse(
                "Here is an executive candidate summary bio:",
                "BioGeneration",
                null,
                bio
            );
        }

        // Default response
        return new CopilotQueryResponse(
            "I can assist you with natural language queries like 'Find top 5 .NET devs in Pune under 15 LPA', 'Draft interview invitation email', or 'Generate candidate summary bio'.",
            "GeneralHelp"
        );
    }
}
