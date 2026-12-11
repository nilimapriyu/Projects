using FinDavos.Data.Domain.Interfaces;
using FinDavos.Data.Domain.Models;
using FinDavos.Data.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FinDavos.Data.Infrastructure.Repositories;

public sealed class DatasetRepository(DataDbContext db) : IDatasetRepository
{
    public Task<Dataset?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.Datasets
            .Include(d => d.Columns.OrderBy(c => c.OrdinalPosition))
            .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Dataset>> GetAccessibleAsync(
        string userSubjectId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var query = db.Datasets
            .Include(d => d.Columns.OrderBy(c => c.OrdinalPosition))
            .AsNoTracking()
            .AsQueryable();

        if (!isAdmin)
        {
            query = query.Where(d => d.IsShared || d.OwnerSubjectId == userSubjectId);
        }

        return await query.OrderByDescending(d => d.CreatedAt).ToListAsync(cancellationToken);
    }

    public Task AddAsync(Dataset dataset, CancellationToken cancellationToken = default) =>
        db.Datasets.AddAsync(dataset, cancellationToken).AsTask();

    public Task UpdateAsync(Dataset dataset, CancellationToken cancellationToken = default)
    {
        db.Datasets.Update(dataset);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        db.SaveChangesAsync(cancellationToken);
}

public sealed class TransformationRepository(DataDbContext db) : ITransformationRepository
{
    public async Task<IReadOnlyList<DataTransformation>> GetByDatasetIdAsync(Guid datasetId, CancellationToken cancellationToken = default) =>
        await db.DataTransformations
            .AsNoTracking()
            .Where(t => t.DatasetId == datasetId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);

    public Task AddAsync(DataTransformation transformation, CancellationToken cancellationToken = default) =>
        db.DataTransformations.AddAsync(transformation, cancellationToken).AsTask();

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        db.SaveChangesAsync(cancellationToken);
}
