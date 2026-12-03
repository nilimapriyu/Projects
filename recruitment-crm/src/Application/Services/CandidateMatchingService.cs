using RecruitmentCrm.Application.DTOs;
using RecruitmentCrm.Domain.Entities;
using RecruitmentCrm.Domain.Enums;

namespace RecruitmentCrm.Application.Services;

public interface ICandidateMatchingService
{
    CandidateMatchResultDto CalculateMatch(Job job, Candidate candidate, List<Skill> masterSkills, List<SkillAlias> aliases);
    List<CandidateMatchResultDto> RankCandidatesForJob(Job job, List<Candidate> candidates, List<Skill> masterSkills, List<SkillAlias> aliases);
}

public class CandidateMatchingService : ICandidateMatchingService
{
    public CandidateMatchResultDto CalculateMatch(Job job, Candidate candidate, List<Skill> masterSkills, List<SkillAlias> aliases)
    {
        // 1. Normalize Candidate Skills through Aliases & Master Skills
        var candidateSkillIds = NormalizeCandidateSkills(candidate, masterSkills, aliases);

        // 2. Must-Have Skills Matching (50%)
        var jobMustHaveSkills = job.Skills.Where(s => s.IsMustHave).ToList();
        var totalMustHave = jobMustHaveSkills.Count;
        var matchedMustHave = 0;
        var matchedSkillNames = new List<string>();
        var missingMustHaveNames = new List<string>();

        foreach (var jobSkill in jobMustHaveSkills)
        {
            var skillName = jobSkill.Skill?.Name ?? "Skill";
            if (candidateSkillIds.Contains(jobSkill.SkillId))
            {
                matchedMustHave++;
                matchedSkillNames.Add(skillName);
            }
            else
            {
                missingMustHaveNames.Add(skillName);
            }
        }

        // Also check nice-to-have skills for tracking
        var niceToHaveSkills = job.Skills.Where(s => !s.IsMustHave).ToList();
        foreach (var jobSkill in niceToHaveSkills)
        {
            var skillName = jobSkill.Skill?.Name ?? "Skill";
            if (candidateSkillIds.Contains(jobSkill.SkillId))
            {
                matchedSkillNames.Add(skillName + " (Bonus)");
            }
        }

        decimal mustHaveScore = 0;
        if (totalMustHave > 0)
        {
            mustHaveScore = Math.Round(50.0m * ((decimal)matchedMustHave / totalMustHave), 1);
        }
        else
        {
            mustHaveScore = 50.0m;
        }

        // 3. Experience Matching (20%)
        decimal experienceScore = 0;
        bool belowMinExp = false;
        if (candidate.TotalExperienceYears < job.MinExperienceYears)
        {
            belowMinExp = true;
            // Proportional penalty if below min
            if (job.MinExperienceYears > 0)
            {
                experienceScore = Math.Max(0, Math.Round(20.0m * (candidate.TotalExperienceYears / job.MinExperienceYears), 1));
            }
        }
        else if (candidate.TotalExperienceYears <= job.MaxExperienceYears || job.MaxExperienceYears <= 0)
        {
            experienceScore = 20.0m; // within Min-Max range = full 20
        }
        else
        {
            // Slightly above max
            var diff = candidate.TotalExperienceYears - job.MaxExperienceYears;
            experienceScore = Math.Max(15.0m, Math.Round(20.0m - (diff * 0.5m), 1));
        }

        // 4. Location / Relocation (10%)
        decimal locationScore = 0;
        if (job.IsRemote)
        {
            locationScore = 10.0m;
        }
        else if (string.Equals(candidate.CurrentLocationCity, job.LocationCity, StringComparison.OrdinalIgnoreCase))
        {
            locationScore = 10.0m;
        }
        else if (candidate.WillingToRelocate)
        {
            locationScore = 7.0m;
        }
        else
        {
            locationScore = 2.0m;
        }

        // 5. Notice Period / Availability (10%)
        decimal noticeScore = 0;
        if (candidate.NoticePeriodDays <= 15)
        {
            noticeScore = 10.0m;
        }
        else if (candidate.NoticePeriodDays <= 30)
        {
            noticeScore = 7.5m;
        }
        else if (candidate.NoticePeriodDays <= 45)
        {
            noticeScore = 5.0m;
        }
        else if (candidate.NoticePeriodDays <= 60)
        {
            noticeScore = 5.0m;
        }
        else
        {
            noticeScore = 2.0m;
        }

        // 6. Salary Fit (10%) - Normalized to client currency
        decimal salaryScore = 0;
        var maxBudget = job.MaxBudgetNormalized > 0 ? job.MaxBudgetNormalized : job.MaxBudget;
        var expectedSalary = candidate.ExpectedSalaryNormalized > 0 ? candidate.ExpectedSalaryNormalized : candidate.ExpectedSalary;

        if (maxBudget > 0)
        {
            if (expectedSalary <= maxBudget)
            {
                salaryScore = 10.0m;
            }
            else
            {
                var overRatio = (expectedSalary - maxBudget) / maxBudget;
                if (overRatio <= 0.15m)
                {
                    salaryScore = 5.0m;
                }
                else if (overRatio <= 0.30m)
                {
                    salaryScore = 2.5m;
                }
                else
                {
                    salaryScore = 0.0m; // above budget
                }
            }
        }
        else
        {
            salaryScore = 10.0m;
        }

        // 7. Knockout Rules Verification (before final score)
        bool isKnockedOut = false;
        string? knockoutReason = null;

        if (missingMustHaveNames.Count > 0 && totalMustHave > 0 && matchedMustHave < (totalMustHave / 2))
        {
            isKnockedOut = true;
            knockoutReason = $"Missing critical must-have skills: {string.Join(", ", missingMustHaveNames)}";
        }
        else if (candidate.RequiresVisaSponsorship && candidate.VisaStatus == VisaStatus.RequiresSponsorship)
        {
            isKnockedOut = true;
            knockoutReason = "Candidate requires visa sponsorship which is not supported for this role.";
        }
        else if (belowMinExp && candidate.TotalExperienceYears < (job.MinExperienceYears - 1.5m))
        {
            isKnockedOut = true;
            knockoutReason = $"Experience ({candidate.TotalExperienceYears} yrs) is significantly below role minimum ({job.MinExperienceYears} yrs).";
        }

        var totalScore = mustHaveScore + experienceScore + locationScore + noticeScore + salaryScore;
        totalScore = Math.Min(100.0m, Math.Max(0.0m, totalScore));

        // 8. Explainability Statement (Why Matched)
        var explanation = $"Matched {matchedMustHave}/{totalMustHave} must-have skills ({mustHaveScore} pts), " +
                          $"{candidate.TotalExperienceYears} yrs experience ({experienceScore} pts, range {job.MinExperienceYears}-{job.MaxExperienceYears} yrs), " +
                          $"Location: {candidate.CurrentLocationCity} vs {job.LocationCity} ({locationScore} pts), " +
                          $"Notice: {candidate.NoticePeriodDays} days ({noticeScore} pts), " +
                          $"Salary fit ({salaryScore} pts).";

        return new CandidateMatchResultDto(
            candidate.Id,
            candidate.FullName,
            candidate.Email,
            candidate.PhoneE164,
            candidate.TotalExperienceYears,
            candidate.CurrentLocationCity,
            candidate.NoticePeriodDays,
            candidate.ExpectedSalary,
            candidate.ExpectedCurrencyCode,
            totalScore,
            mustHaveScore,
            experienceScore,
            locationScore,
            noticeScore,
            salaryScore,
            isKnockedOut,
            knockoutReason,
            explanation,
            matchedSkillNames,
            missingMustHaveNames
        );
    }

    public List<CandidateMatchResultDto> RankCandidatesForJob(Job job, List<Candidate> candidates, List<Skill> masterSkills, List<SkillAlias> aliases)
    {
        return candidates
            .Select(c => CalculateMatch(job, c, masterSkills, aliases))
            .OrderByDescending(r => !r.IsKnockedOut)
            .ThenByDescending(r => r.TotalScore)
            .ToList();
    }

    private HashSet<Guid> NormalizeCandidateSkills(Candidate candidate, List<Skill> masterSkills, List<SkillAlias> aliases)
    {
        var skillIds = new HashSet<Guid>();

        // Directly assigned skills
        foreach (var cs in candidate.Skills)
        {
            skillIds.Add(cs.SkillId);
        }

        // Also check raw resume text against normalized aliases
        if (!string.IsNullOrWhiteSpace(candidate.RawResumeText))
        {
            var text = candidate.RawResumeText.ToLowerInvariant();
            foreach (var alias in aliases)
            {
                if (text.Contains(alias.Alias.ToLowerInvariant()))
                {
                    skillIds.Add(alias.SkillId);
                }
            }

            foreach (var skill in masterSkills)
            {
                if (text.Contains(skill.Name.ToLowerInvariant()))
                {
                    skillIds.Add(skill.Id);
                }
            }
        }

        return skillIds;
    }
}

