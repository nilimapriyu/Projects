using FinDavos.Data.Application.DTOs;
using FinDavos.Data.Domain.Enums;

namespace FinDavos.Data.Application.Interfaces;

public interface IDatasetParser
{
    Task<ParsedDatasetResult> ParseAsync(
        Stream fileStream,
        DatasetSourceType sourceType,
        int maxPreviewRows = 100,
        CancellationToken cancellationToken = default);
}

public interface IFileStorageService
{
    Task<string> SaveAsync(Stream stream, string sanitizedFileName, CancellationToken cancellationToken = default);
    Task<Stream> OpenReadAsync(string storagePath, CancellationToken cancellationToken = default);
}

public interface IDatasetService
{
    Task<DatasetDto> UploadAsync(
        Stream fileStream,
        string originalFileName,
        string? datasetName,
        bool isShared,
        string ownerSubjectId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DatasetDto>> GetDatasetsAsync(
        string userSubjectId,
        bool isAdmin,
        CancellationToken cancellationToken = default);

    Task<DatasetPreviewDto> PreviewAsync(
        Guid datasetId,
        string userSubjectId,
        bool isAdmin,
        int maxRows = 100,
        CancellationToken cancellationToken = default);
}
