using AutoMapper;
using FinDavos.Identity.Contracts;
using FinDavos.Identity.Application.Interfaces;
using FinDavos.Identity.Domain.Interfaces;
using FinDavos.Identity.Domain.Models;
using FinDavos.Shared.Contracts.Security;
using System.Text.Json;

namespace FinDavos.Identity.Application.Services;

public sealed class IdentityService(
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    IAuditLogRepository auditLogRepository,
    IUserAccessGrantRepository accessGrantRepository,
    IMapper mapper) : IIdentityService
{
    public async Task<UserProfileDto> GetOrProvisionCurrentUserAsync(
        string oktaSubjectId,
        string email,
        string fullName,
        IReadOnlyList<string> tokenRoles,
        CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByOktaSubjectIdAsync(oktaSubjectId, cancellationToken);
        if (user is null)
        {
            user = new User
            {
                OktaSubjectId = oktaSubjectId,
                Email = email,
                FullName = string.IsNullOrWhiteSpace(fullName) ? email : fullName,
                LastLoginAt = DateTime.UtcNow
            };

            foreach (var roleName in tokenRoles
                         .Where(role => HealthcareRoles.GlobalIdentityRoles.Contains(role, StringComparer.OrdinalIgnoreCase))
                         .Distinct(StringComparer.OrdinalIgnoreCase))
            {
                var role = await roleRepository.GetByNameAsync(roleName, cancellationToken);
                if (role is not null)
                {
                    user.UserRoles.Add(new UserRole { User = user, Role = role });
                }
            }

            await userRepository.AddAsync(user, cancellationToken);
            await auditLogRepository.AddAsync(new AuditLog
            {
                UserId = user.Id,
                Action = "UserProvisioned",
                EntityType = nameof(User),
                EntityId = user.Id.ToString()
            }, cancellationToken);
        }
        else
        {
            if (!user.IsActive)
            {
                throw new UnauthorizedAccessException("The identity account is inactive.");
            }

            user.LastLoginAt = DateTime.UtcNow;
            user.UpdatedAt = DateTime.UtcNow;
            await userRepository.UpdateAsync(user, cancellationToken);
        }

        await userRepository.SaveChangesAsync(cancellationToken);
        return mapper.Map<UserProfileDto>(user);
    }

    public async Task<IReadOnlyList<UserProfileDto>> GetAllUsersAsync(CancellationToken cancellationToken = default)
    {
        var users = await userRepository.GetAllAsync(cancellationToken);
        return mapper.Map<IReadOnlyList<UserProfileDto>>(users);
    }

    public async Task<UserProfileDto?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByIdAsync(userId, cancellationToken);
        return user is null ? null : mapper.Map<UserProfileDto>(user);
    }

    public async Task<UserProfileDto> UpdateProfileAsync(
        Guid userId,
        UpdateProfileDto dto,
        CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByIdAsync(userId, cancellationToken)
                   ?? throw new KeyNotFoundException($"User {userId} not found.");

        user.FullName = dto.FullName.Trim();
        user.UpdatedAt = DateTime.UtcNow;

        await userRepository.UpdateAsync(user, cancellationToken);
        await userRepository.SaveChangesAsync(cancellationToken);

        return mapper.Map<UserProfileDto>(user);
    }

    public async Task<UserProfileDto> AssignRoleAsync(
        Guid userId,
        AssignRoleDto dto,
        Guid actorUserId,
        CancellationToken cancellationToken = default)
    {
        var roleName = HealthcareRoles.GlobalIdentityRoles.FirstOrDefault(
            name => name.Equals(dto.RoleName, StringComparison.OrdinalIgnoreCase))
            ?? throw new ArgumentException("Only global identity roles can be assigned with this operation.");

        var user = await userRepository.GetByIdAsync(userId, cancellationToken)
                   ?? throw new KeyNotFoundException($"User {userId} not found.");

        var role = await roleRepository.GetByNameAsync(roleName, cancellationToken)
                   ?? throw new KeyNotFoundException($"Role '{roleName}' not found.");

        if (user.UserRoles.All(ur => ur.RoleId != role.Id))
        {
            user.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = role.Id, Role = role });
            await auditLogRepository.AddAsync(new AuditLog
            {
                UserId = actorUserId,
                Action = "RoleAssigned",
                EntityType = nameof(User),
                EntityId = user.Id.ToString(),
                DetailsJson = $"{{\"role\":\"{role.Name}\"}}"
            }, cancellationToken);
            await userRepository.SaveChangesAsync(cancellationToken);
        }

        return mapper.Map<UserProfileDto>(user);
    }

    public async Task<IReadOnlyList<HealthcareAccessGrantDto>> GetAccessGrantsAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        _ = await userRepository.GetByIdAsync(userId, cancellationToken)
            ?? throw new KeyNotFoundException($"User {userId} not found.");
        var grants = await accessGrantRepository.GetByUserIdAsync(userId, cancellationToken);
        return grants.Select(MapAccessGrant).ToArray();
    }

    public async Task<HealthcareAccessGrantDto> AssignAccessGrantAsync(
        Guid userId,
        AssignHealthcareAccessGrantRequest request,
        Guid actorUserId,
        CancellationToken cancellationToken = default)
    {
        if (request.HospitalId == Guid.Empty
            || request.BranchId == Guid.Empty
            || request.DepartmentId == Guid.Empty
            || request.PatientId == Guid.Empty)
        {
            throw new ArgumentException("Healthcare scope identifiers must not be empty.", nameof(request));
        }

        var roleName = HealthcareRoles.Scoped.FirstOrDefault(
            name => name.Equals(request.RoleName, StringComparison.OrdinalIgnoreCase))
            ?? throw new ArgumentException("The selected role must be a hospital-scoped healthcare role.", nameof(request));

        if (roleName == HealthcareRoles.Patient &&
            (!request.PatientId.HasValue || request.PatientId == Guid.Empty))
        {
            throw new ArgumentException("A Patient role grant must be restricted to a patient.", nameof(request));
        }

        var user = await userRepository.GetByIdAsync(userId, cancellationToken)
                   ?? throw new KeyNotFoundException($"User {userId} not found.");
        if (!user.IsActive)
        {
            throw new UnauthorizedAccessException("Cannot grant access to an inactive user.");
        }

        var actor = await userRepository.GetByIdAsync(actorUserId, cancellationToken)
                    ?? throw new KeyNotFoundException($"Granting user {actorUserId} not found.");
        if (!actor.IsActive)
        {
            throw new UnauthorizedAccessException("Inactive users cannot grant healthcare access.");
        }

        var role = await roleRepository.GetByNameAsync(roleName, cancellationToken)
                   ?? throw new KeyNotFoundException($"Role '{roleName}' is not configured.");

        var existing = await accessGrantRepository.FindActiveAsync(
            userId,
            role.Id,
            request.HospitalId,
            request.BranchId,
            request.DepartmentId,
            request.PatientId,
            cancellationToken);
        if (existing is not null)
        {
            return MapAccessGrant(existing);
        }

        var grant = new UserAccessGrant
        {
            UserId = userId,
            RoleId = role.Id,
            Role = role,
            HospitalId = request.HospitalId,
            BranchId = request.BranchId,
            DepartmentId = request.DepartmentId,
            PatientId = request.PatientId,
            AssignedByUserId = actorUserId
        };

        await accessGrantRepository.AddAsync(grant, cancellationToken);
        await auditLogRepository.AddAsync(new AuditLog
        {
            UserId = actorUserId,
            Action = "HealthcareAccessGranted",
            EntityType = nameof(UserAccessGrant),
            EntityId = grant.Id.ToString(),
            DetailsJson = JsonSerializer.Serialize(new
            {
                UserId = userId,
                Role = roleName,
                request.HospitalId,
                request.BranchId,
                request.DepartmentId,
                request.PatientId
            })
        }, cancellationToken);
        await accessGrantRepository.SaveChangesAsync(cancellationToken);

        return MapAccessGrant(grant);
    }

    public async Task<HealthcareAccessGrantDto> RevokeAccessGrantAsync(
        Guid userId,
        Guid grantId,
        Guid actorUserId,
        CancellationToken cancellationToken = default)
    {
        var grant = await accessGrantRepository.GetByIdAsync(userId, grantId, cancellationToken)
                    ?? throw new KeyNotFoundException($"Access grant {grantId} not found for user {userId}.");
        var actor = await userRepository.GetByIdAsync(actorUserId, cancellationToken)
                    ?? throw new KeyNotFoundException($"Revoking user {actorUserId} not found.");
        if (!actor.IsActive)
        {
            throw new UnauthorizedAccessException("Inactive users cannot revoke healthcare access.");
        }

        if (grant.RevokedAt is null)
        {
            grant.RevokedAt = DateTime.UtcNow;
            grant.RevokedByUserId = actorUserId;
            await accessGrantRepository.UpdateAsync(grant, cancellationToken);
            await auditLogRepository.AddAsync(new AuditLog
            {
                UserId = actorUserId,
                Action = "HealthcareAccessRevoked",
                EntityType = nameof(UserAccessGrant),
                EntityId = grant.Id.ToString(),
                DetailsJson = JsonSerializer.Serialize(new { UserId = userId, grant.HospitalId, Role = grant.Role.Name })
            }, cancellationToken);
            await accessGrantRepository.SaveChangesAsync(cancellationToken);
        }

        return MapAccessGrant(grant);
    }

    private static HealthcareAccessGrantDto MapAccessGrant(UserAccessGrant grant) =>
        new(
            grant.Id,
            grant.UserId,
            grant.Role.Name,
            grant.HospitalId,
            grant.BranchId,
            grant.DepartmentId,
            grant.PatientId,
            grant.AssignedAt,
            grant.AssignedByUserId,
            grant.RevokedAt,
            grant.RevokedByUserId);
}
