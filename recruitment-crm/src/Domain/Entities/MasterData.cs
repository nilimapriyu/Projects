using RecruitmentCrm.Domain.Common;

namespace RecruitmentCrm.Domain.Entities;

public class Skill : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = "General"; // Backend, Frontend, Cloud, Database

    public ICollection<SkillAlias> Aliases { get; set; } = new List<SkillAlias>();
}

public class SkillAlias : BaseEntity
{
    public Guid SkillId { get; set; }
    public string Alias { get; set; } = string.Empty; // e.g. "ASP.NET Core", ".NET Core", "dotnet core"

    public Skill? Skill { get; set; }
}

public class Country : BaseEntity
{
    public string Code { get; set; } = string.Empty; // "IN", "US", "GB", "AE"
    public string Name { get; set; } = string.Empty;
    public string DefaultCurrency { get; set; } = "USD";
    public string PhonePrefix { get; set; } = "+1";
}

public class ExchangeRate : BaseEntity
{
    public string FromCurrency { get; set; } = "USD";
    public string ToCurrency { get; set; } = "INR";
    public decimal Rate { get; set; } = 83.50m;
    public DateTime EffectiveDateUtc { get; set; } = DateTime.UtcNow;
}

