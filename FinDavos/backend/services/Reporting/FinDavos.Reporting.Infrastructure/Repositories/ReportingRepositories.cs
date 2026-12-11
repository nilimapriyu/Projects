using FinDavos.Reporting.Domain.Interfaces;
using FinDavos.Reporting.Domain.Models;
using FinDavos.Reporting.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FinDavos.Reporting.Infrastructure.Repositories;

public sealed class FolderRepository(ReportingDbContext db) : IFolderRepository
{
    public Task<Folder?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.Folders
            .Include(f => f.Permissions)
            .Include(f => f.Reports)
            .FirstOrDefaultAsync(f => f.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Folder>> GetAccessibleAsync(
        string userSubjectId,
        bool isAdmin,
        string? search,
        CancellationToken cancellationToken = default)
    {
        var query = db.Folders
            .Include(f => f.Reports)
            .Include(f => f.Permissions)
            .AsNoTracking()
            .AsQueryable();

        if (!isAdmin)
        {
            query = query.Where(f =>
                f.OwnerSubjectId == userSubjectId ||
                f.Permissions.Any(p => p.UserSubjectId == userSubjectId));
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(f => f.Name.Contains(term));
        }

        return await query.OrderBy(f => f.Name).ToListAsync(cancellationToken);
    }

    public Task AddAsync(Folder folder, CancellationToken cancellationToken = default) =>
        db.Folders.AddAsync(folder, cancellationToken).AsTask();

    public Task AddPermissionAsync(FolderPermission permission, CancellationToken cancellationToken = default) =>
        db.FolderPermissions.AddAsync(permission, cancellationToken).AsTask();

    public Task UpdateAsync(Folder folder, CancellationToken cancellationToken = default)
    {
        db.Folders.Update(folder);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        db.SaveChangesAsync(cancellationToken);
}

public sealed class ReportRepository(ReportingDbContext db) : IReportRepository
{
    public Task<Report?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.Reports
            .Include(r => r.Folder).ThenInclude(f => f.Permissions)
            .Include(r => r.Configurations)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Report>> GetAccessibleAsync(
        string userSubjectId,
        bool isAdmin,
        Guid? folderId,
        string? search,
        CancellationToken cancellationToken = default)
    {
        var query = db.Reports
            .Include(r => r.Folder).ThenInclude(f => f.Permissions)
            .AsNoTracking()
            .AsQueryable();

        if (!isAdmin)
        {
            query = query.Where(r =>
                r.OwnerSubjectId == userSubjectId ||
                r.Folder.OwnerSubjectId == userSubjectId ||
                r.Folder.Permissions.Any(p => p.UserSubjectId == userSubjectId));
        }

        if (folderId.HasValue)
        {
            query = query.Where(r => r.FolderId == folderId.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(r => r.Title.Contains(term) || (r.Description != null && r.Description.Contains(term)));
        }

        return await query.OrderByDescending(r => r.CreatedAt).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ReportExecutionHistory>> GetRecentExecutionsAsync(
        string userSubjectId,
        bool isAdmin,
        int take = 10,
        CancellationToken cancellationToken = default)
    {
        var query = db.ReportExecutionHistory
            .Include(eh => eh.Report).ThenInclude(r => r.Folder).ThenInclude(f => f.Permissions)
            .AsNoTracking()
            .AsQueryable();

        if (!isAdmin)
        {
            query = query.Where(eh =>
                eh.ExecutedBySubjectId == userSubjectId ||
                eh.Report.OwnerSubjectId == userSubjectId ||
                eh.Report.Folder.Permissions.Any(p => p.UserSubjectId == userSubjectId));
        }

        return await query.OrderByDescending(eh => eh.ExecutedAt).Take(take).ToListAsync(cancellationToken);
    }

    public Task<int> CountAccessibleReportsAsync(string userSubjectId, bool isAdmin, CancellationToken cancellationToken = default) =>
        isAdmin
            ? db.Reports.CountAsync(cancellationToken)
            : db.Reports.CountAsync(r =>
                r.OwnerSubjectId == userSubjectId ||
                r.Folder.OwnerSubjectId == userSubjectId ||
                r.Folder.Permissions.Any(p => p.UserSubjectId == userSubjectId), cancellationToken);

    public Task<int> CountAccessibleFoldersAsync(string userSubjectId, bool isAdmin, CancellationToken cancellationToken = default) =>
        isAdmin
            ? db.Folders.CountAsync(cancellationToken)
            : db.Folders.CountAsync(f =>
                f.OwnerSubjectId == userSubjectId ||
                f.Permissions.Any(p => p.UserSubjectId == userSubjectId), cancellationToken);

    public Task AddAsync(Report report, CancellationToken cancellationToken = default) =>
        db.Reports.AddAsync(report, cancellationToken).AsTask();

    public Task AddConfigurationAsync(ReportConfiguration configuration, CancellationToken cancellationToken = default) =>
        db.ReportConfigurations.AddAsync(configuration, cancellationToken).AsTask();

    public Task AddExecutionHistoryAsync(ReportExecutionHistory history, CancellationToken cancellationToken = default) =>
        db.ReportExecutionHistory.AddAsync(history, cancellationToken).AsTask();

    public Task UpdateAsync(Report report, CancellationToken cancellationToken = default)
    {
        db.Reports.Update(report);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        db.SaveChangesAsync(cancellationToken);
}
