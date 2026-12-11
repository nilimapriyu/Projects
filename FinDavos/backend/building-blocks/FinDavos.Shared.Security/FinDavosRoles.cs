namespace FinDavos.Shared.Security;

/// <summary>
/// Standard FinDavos RBAC role names and authorization policy constants.
/// </summary>
public static class FinDavosRoles
{
    public const string Admin = "Admin";
    public const string Analyst = "Analyst";
    public const string Viewer = "Viewer";

    public static readonly IReadOnlyList<string> All = [Admin, Analyst, Viewer];
}

public static class FinDavosPolicies
{
    public const string RequireAdmin = "RequireAdmin";
    public const string RequireAnalystOrAdmin = "RequireAnalystOrAdmin";
    public const string RequireAuthenticated = "RequireAuthenticated";
}
