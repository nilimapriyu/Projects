using System.Text.RegularExpressions;

namespace FinDavos.AI.Application.Services;

public static partial class SqlSafetyValidator
{
    private static readonly string[] ForbiddenKeywords =
    [
        "INSERT", "UPDATE", "DELETE", "DROP", "ALTER", "TRUNCATE",
        "EXEC", "EXECUTE", "MERGE", "GRANT", "REVOKE", "CREATE",
        "XP_", "SP_", "OPENROWSET", "OPENDATASOURCE", "BULK", "SHUTDOWN"
    ];

    [GeneratedRegex(@"^\s*(SELECT|WITH)\b", RegexOptions.IgnoreCase | RegexOptions.Compiled)]
    private static partial Regex StartsWithSelectOrWith();

    [GeneratedRegex(@"(--|/\*|\*/|;)", RegexOptions.Compiled)]
    private static partial Regex DangerousTokens();

    public static (bool IsValid, string? Error) ValidateReadOnlySql(string? sql)
    {
        if (string.IsNullOrWhiteSpace(sql))
        {
            return (false, "SQL query is empty.");
        }

        var trimmed = sql.Trim().TrimEnd(';');

        if (DangerousTokens().IsMatch(trimmed))
        {
            return (false, "SQL comments and stacked statements are not permitted.");
        }

        if (!StartsWithSelectOrWith().IsMatch(trimmed))
        {
            return (false, "Only read-only SELECT queries are permitted.");
        }

        foreach (var keyword in ForbiddenKeywords)
        {
            var pattern = keyword.EndsWith('_')
                ? $@"\b{Regex.Escape(keyword)}"
                : $@"\b{Regex.Escape(keyword)}\b";

            if (Regex.IsMatch(trimmed, pattern, RegexOptions.IgnoreCase))
            {
                return (false, $"Forbidden SQL keyword '{keyword}' detected.");
            }
        }

        return (true, null);
    }
}
