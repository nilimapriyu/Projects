using FinDavos.Identity.Domain.Models;

namespace FinDavos.Identity.Domain.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<User?> GetByOktaSubjectIdAsync(string oktaSubjectId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(User user, CancellationToken cancellationToken = default);
    Task UpdateAsync(User user, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface IRoleRepository
{
    Task<Role?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Role>> GetAllAsync(CancellationToken cancellationToken = default);
}

public interface IAuditLogRepository
{
    Task AddAsync(AuditLog log, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface IUserAccessGrantRepository
{
    Task<IReadOnlyList<UserAccessGrant>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<UserAccessGrant?> GetByIdAsync(Guid userId, Guid grantId, CancellationToken cancellationToken = default);
    Task<UserAccessGrant?> FindActiveAsync(
        Guid userId,
        Guid roleId,
        Guid hospitalId,
        Guid? branchId,
        Guid? departmentId,
        Guid? patientId,
        CancellationToken cancellationToken = default);
    Task AddAsync(UserAccessGrant grant, CancellationToken cancellationToken = default);
    Task UpdateAsync(UserAccessGrant grant, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
