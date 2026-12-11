using FinDavos.Shared.Contracts.Models;

namespace FinDavos.AI.Domain.Models;

public class AIConversationHistory : BaseEntity
{
    public string UserSubjectId { get; set; } = string.Empty;
    public Guid SessionId { get; set; }
    public string Role { get; set; } = "User"; // User | Assistant
    public string Prompt { get; set; } = string.Empty;
    public string Response { get; set; } = string.Empty;
    public string? GeneratedSql { get; set; }
    public int TokensUsed { get; set; }
}
