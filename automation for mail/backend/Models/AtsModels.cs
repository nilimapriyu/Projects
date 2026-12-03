namespace EmailAutomation.Api.Models;

public class AtsCategoryScore
{
    public string Name { get; set; } = string.Empty;
    public int Score { get; set; }
    public int MaxScore { get; set; } = 20;
    public string Status { get; set; } = "Pass"; // Pass, Warning, Fail
    public string Summary { get; set; } = string.Empty;
}

public class AtsSuggestion
{
    public string Id { get; set; } = string.Empty;
    public string Severity { get; set; } = "Recommended"; // Critical, Recommended, Tip
    public string Category { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool AutoFixAvailable { get; set; } = true;
    public bool SelectedForFix { get; set; } = true;
}

public class AtsCheckResult
{
    public string FileName { get; set; } = string.Empty;
    public int OverallScore { get; set; }
    public string Verdict { get; set; } = string.Empty;
    public bool IsAtsFriendly { get; set; }
    public int WordCount { get; set; }
    public string RawTextSnippet { get; set; } = string.Empty;
    public CandidateProfile ParsedProfile { get; set; } = new();
    public List<AtsCategoryScore> Categories { get; set; } = new();
    public List<AtsSuggestion> Suggestions { get; set; } = new();
    public List<string> MatchedKeywords { get; set; } = new();
    public List<string> MissingKeywords { get; set; } = new();
}

public class AtsImproveRequest
{
    public CandidateProfile Profile { get; set; } = new();
    public string TargetRole { get; set; } = "Full Stack .NET Developer";
    public string? JobDescription { get; set; }
    public List<string> KeywordsToAdd { get; set; } = new();
    public List<string> AppliedSuggestionIds { get; set; } = new();
    public string? LinkedInUrl { get; set; }
    public string? Location { get; set; }
    public string? Education { get; set; }
}

public class AtsImproveResponse
{
    public int ImprovedScore { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string PreviewHtml { get; set; } = string.Empty;
    public string PlainText { get; set; } = string.Empty;
    public List<string> AppliedImprovements { get; set; } = new();
}
