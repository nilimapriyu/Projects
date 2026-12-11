using AutoMapper;
using FinDavos.Data.Application.DTOs;
using FinDavos.Data.Application.Interfaces;
using FinDavos.Data.Domain.Enums;
using FinDavos.Data.Domain.Interfaces;
using FinDavos.Data.Domain.Models;

namespace FinDavos.Data.Application.Services;

public sealed class DatasetService(
    IDatasetRepository datasetRepository,
    IDatasetParser datasetParser,
    IFileStorageService fileStorageService,
    IMapper mapper) : IDatasetService
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".csv", ".xlsx"
    };

    public async Task<DatasetDto> UploadAsync(
        Stream fileStream,
        string originalFileName,
        string? datasetName,
        bool isShared,
        string ownerSubjectId,
        CancellationToken cancellationToken = default)
    {
        var ext = Path.GetExtension(originalFileName);
        if (string.IsNullOrWhiteSpace(ext) || !AllowedExtensions.Contains(ext))
        {
            throw new ArgumentException("Only .csv and .xlsx files are supported.");
        }

        var sourceType = ext.Equals(".csv", StringComparison.OrdinalIgnoreCase)
            ? DatasetSourceType.Csv
            : DatasetSourceType.Excel;

        using var buffer = new MemoryStream();
        await fileStream.CopyToAsync(buffer, cancellationToken);
        if (buffer.Length == 0)
        {
            throw new ArgumentException("Uploaded file is empty.");
        }

        buffer.Position = 0;
        var parsed = await datasetParser.ParseAsync(buffer, sourceType, 100, cancellationToken);
        if (parsed.Columns.Count == 0)
        {
            throw new ArgumentException("Dataset must contain at least one column.");
        }

        buffer.Position = 0;
        var safeFileName = $"{Guid.NewGuid()}{ext.ToLowerInvariant()}";
        var storagePath = await fileStorageService.SaveAsync(buffer, safeFileName, cancellationToken);

        var dataset = new Dataset
        {
            Name = string.IsNullOrWhiteSpace(datasetName)
                ? Path.GetFileNameWithoutExtension(originalFileName)
                : datasetName.Trim(),
            SourceType = sourceType,
            StoragePath = storagePath,
            RowCount = parsed.TotalRows,
            OwnerSubjectId = ownerSubjectId,
            IsShared = isShared,
            Columns = parsed.Columns.Select(c => new DatasetColumn
            {
                ColumnName = c.ColumnName,
                DataType = c.DataType,
                OrdinalPosition = c.OrdinalPosition,
                IsNullable = c.IsNullable
            }).ToList()
        };

        await datasetRepository.AddAsync(dataset, cancellationToken);
        await datasetRepository.SaveChangesAsync(cancellationToken);

        return mapper.Map<DatasetDto>(dataset);
    }

    public async Task<IReadOnlyList<DatasetDto>> GetDatasetsAsync(
        string userSubjectId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var datasets = await datasetRepository.GetAccessibleAsync(userSubjectId, isAdmin, cancellationToken);
        return mapper.Map<IReadOnlyList<DatasetDto>>(datasets);
    }

    public async Task<DatasetPreviewDto> PreviewAsync(
        Guid datasetId,
        string userSubjectId,
        bool isAdmin,
        int maxRows = 100,
        CancellationToken cancellationToken = default)
    {
        var dataset = await datasetRepository.GetByIdAsync(datasetId, cancellationToken)
                      ?? throw new KeyNotFoundException($"Dataset {datasetId} not found.");

        if (!isAdmin && !dataset.IsShared && !string.Equals(dataset.OwnerSubjectId, userSubjectId, StringComparison.Ordinal))
        {
            throw new UnauthorizedAccessException("You do not have access to this dataset.");
        }

        await using var stream = await fileStorageService.OpenReadAsync(dataset.StoragePath, cancellationToken);
        var parsed = await datasetParser.ParseAsync(stream, dataset.SourceType, maxRows, cancellationToken);

        var columns = mapper.Map<IReadOnlyList<DatasetColumnDto>>(dataset.Columns.OrderBy(c => c.OrdinalPosition));
        return new DatasetPreviewDto(dataset.Id, dataset.Name, columns, parsed.Rows, parsed.TotalRows);
    }
}
