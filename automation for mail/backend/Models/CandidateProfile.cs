namespace EmailAutomation.Api.Models;

public class TechnicalSkill
{
    public string Name { get; set; } = string.Empty;
    public string Experience { get; set; } = string.Empty;
}

public class CandidateProfile
{
    public string Name { get; set; } = "Nilima Patil";
    public string ContactNumber { get; set; } = "+91 7020532909";
    public string Email { get; set; } = "pnilima2909@gmail.com";
    public string TargetRole { get; set; } = "Full Stack .NET Developer";
    public string TotalExperience { get; set; } = "4+ Years";
    public string RelevantExperience { get; set; } = "4 Years 5 Months";
    
    public List<TechnicalSkill> TechnicalSkills { get; set; } = new()
    {
        new TechnicalSkill { Name = ".NET Core", Experience = "4.5 Years" },
        new TechnicalSkill { Name = "ASP.NET MVC / Web API", Experience = "4 Years" },
        new TechnicalSkill { Name = "C#", Experience = "4 Years" },
        new TechnicalSkill { Name = "Angular", Experience = "4 Years" },
        new TechnicalSkill { Name = "React", Experience = "3 Years" },
        new TechnicalSkill { Name = "MS SQL Server", Experience = "4 Years" },
        new TechnicalSkill { Name = "Microsoft Azure", Experience = "3+ Years" }
    };

    public string IntroductionText { get; set; } = 
        "I am writing to express my interest in the Full Stack .NET Developer position. I have over 4+ years of professional experience in ASP.NET Core, C#, Angular, SQL Server, and Microsoft Azure. I believe my technical expertise and hands-on experience make me a strong fit for this role.";

    public string ClosingText { get; set; } = 
        "I have attached my updated resume for your review. I look forward to hearing from you. Thank you for your time and consideration.";
}
