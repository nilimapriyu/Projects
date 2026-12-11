using FinDavos.Data.Domain.Models;

namespace FinDavos.Data.Domain.Interfaces;

public interface IDatasetRepository
{
    Task<Dataset?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Dataset>> GetAccessibleAsync(string userSubjectId, bool isAdmin, CancellationToken cancellationToken = default);
    Task AddAsync(Dataset dataset, CancellationToken cancellationToken = default);
    Task UpdateAsync(Dataset dataset, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface ITransformationRepository
{
    Task<IReadOnlyList<DataTransformation>> GetByDatasetIdAsync(Guid datasetId, CancellationToken cancellationToken = default);
    Task AddAsync(DataTransformation transformation, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
