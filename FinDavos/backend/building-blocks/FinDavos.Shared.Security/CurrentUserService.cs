using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace FinDavos.Shared.Security;

public interface ICurrentUserService
{
    string? OktaSubjectId { get; }
    string? Email { get; }
    string? FullName { get; }
    IReadOnlyList<string> Roles { get; }
    bool IsAuthenticated { get; }
    bool IsInRole(string role);
}

public sealed class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    private ClaimsPrincipal? User => httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;

    public string? OktaSubjectId =>
        User?.FindFirstValue(ClaimTypes.NameIdentifier) ?? User?.FindFirstValue("sub");

    public string? Email =>
        User?.FindFirstValue(ClaimTypes.Email) ?? User?.FindFirstValue("email");

    public string? FullName =>
        User?.FindFirstValue(ClaimTypes.Name) ?? User?.FindFirstValue("name") ?? Email;

    public IReadOnlyList<string> Roles =>
        User?.FindAll(ClaimTypes.Role)
            .Concat(User.FindAll("groups"))
            .Select(c => c.Value)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList() ?? [];

    public bool IsInRole(string role) =>
        Roles.Contains(role, StringComparer.OrdinalIgnoreCase);
}
