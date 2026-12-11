using FinDavos.Identity.Domain.Interfaces;
using FinDavos.Identity.Domain.Models;
using FinDavos.Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FinDavos.Identity.Infrastructure.Repositories;

public sealed class UserRepository(IdentityDbContext db) : IUserRepository
{
    public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.Users.Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    public Task<User?> GetByOktaSubjectIdAsync(string oktaSubjectId, CancellationToken cancellationToken = default) =>
        db.Users.Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.OktaSubjectId == oktaSubjectId, cancellationToken);

    public async Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await db.Users.Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .AsNoTracking()
            .OrderBy(u => u.FullName)
            .ToListAsync(cancellationToken);

    public Task AddAsync(User user, CancellationToken cancellationToken = default) =>
        db.Users.AddAsync(user, cancellationToken).AsTask();

    public Task UpdateAsync(User user, CancellationToken cancellationToken = default)
    {
        db.Users.Update(user);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        db.SaveChangesAsync(cancellationToken);
}

public sealed class RoleRepository(IdentityDbContext db) : IRoleRepository
{
    public Task<Role?> GetByNameAsync(string name, CancellationToken cancellationToken = default) =>
        db.Roles.FirstOrDefaultAsync(r => r.Name == name, cancellationToken);

    public async Task<IReadOnlyList<Role>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await db.Roles.AsNoTracking().OrderBy(r => r.Name).ToListAsync(cancellationToken);
}

public sealed class AuditLogRepository(IdentityDbContext db) : IAuditLogRepository
{
    public Task AddAsync(AuditLog log, CancellationToken cancellationToken = default) =>
        db.AuditLogs.AddAsync(log, cancellationToken).AsTask();

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        db.SaveChangesAsync(cancellationToken);
}

public sealed class UserAccessGrantRepository(IdentityDbContext db) : IUserAccessGrantRepository
{
    public async Task<IReadOnlyList<UserAccessGrant>> GetByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default) =>
        await db.UserAccessGrants
            .Include(grant => grant.Role)
            .AsNoTracking()
            .Where(grant => grant.UserId == userId)
            .OrderByDescending(grant => grant.AssignedAt)
            .ToListAsync(cancellationToken);

    public Task<UserAccessGrant?> GetByIdAsync(
        Guid userId,
        Guid grantId,
        CancellationToken cancellationToken = default) =>
        db.UserAccessGrants
            .Include(grant => grant.Role)
            .FirstOrDefaultAsync(
                grant => grant.UserId == userId && grant.Id == grantId,
                cancellationToken);

    public Task<UserAccessGrant?> FindActiveAsync(
        Guid userId,
        Guid roleId,
        Guid hospitalId,
        Guid? branchId,
        Guid? departmentId,
        Guid? patientId,
        CancellationToken cancellationToken = default) =>
        db.UserAccessGrants
            .Include(grant => grant.Role)
            .FirstOrDefaultAsync(
                grant => grant.UserId == userId
                         && grant.RoleId == roleId
                         && grant.HospitalId == hospitalId
                         && grant.BranchId == branchId
                         && grant.DepartmentId == departmentId
                         && grant.PatientId == patientId
                         && grant.RevokedAt == null,
                cancellationToken);

    public Task AddAsync(UserAccessGrant grant, CancellationToken cancellationToken = default) =>
        db.UserAccessGrants.AddAsync(grant, cancellationToken).AsTask();

    public Task UpdateAsync(UserAccessGrant grant, CancellationToken cancellationToken = default)
    {
        db.UserAccessGrants.Update(grant);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        db.SaveChangesAsync(cancellationToken);
}
