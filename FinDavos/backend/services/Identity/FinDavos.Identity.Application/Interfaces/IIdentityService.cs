using FinDavos.Identity.Contracts;

namespace FinDavos.Identity.Application.Interfaces;

public interface IIdentityService
{
    Task<UserProfileDto> GetOrProvisionCurrentUserAsync(
        string oktaSubjectId,
        string email,
        string fullName,
        IReadOnlyList<string> tokenRoles,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UserProfileDto>> GetAllUsersAsync(CancellationToken cancellationToken = default);
    Task<UserProfileDto?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<UserProfileDto> UpdateProfileAsync(Guid userId, UpdateProfileDto dto, CancellationToken cancellationToken = default);
    Task<UserProfileDto> AssignRoleAsync(Guid userId, AssignRoleDto dto, Guid actorUserId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<HealthcareAccessGrantDto>> GetAccessGrantsAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
    Task<HealthcareAccessGrantDto> AssignAccessGrantAsync(
        Guid userId,
        AssignHealthcareAccessGrantRequest request,
        Guid actorUserId,
        CancellationToken cancellationToken = default);
    Task<HealthcareAccessGrantDto> RevokeAccessGrantAsync(
        Guid userId,
        Guid grantId,
        Guid actorUserId,
        CancellationToken cancellationToken = default);
}
