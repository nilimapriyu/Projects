using System.Text.Json;
using FinDavos.Data.Application.DTOs;
using FinDavos.Data.Application.Interfaces;
using FinDavos.Data.Domain.Enums;
using FinDavos.Data.Domain.Interfaces;
using FinDavos.Data.Domain.Models;

namespace FinDavos.Data.Application.Services;

public sealed class TransformationService(
    IDatasetService datasetService,
    ITransformationEngine engine,
    ITransformationRepository transformationRepository) : ITransformationService
{
    public async Task<TransformationResultDto> PreviewPipelineAsync(
        TransformationPreviewRequestDto request,
        string userSubjectId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var initial = await LoadDatasetAsResultAsync(request.DatasetId, userSubjectId, isAdmin, cancellationToken);

        var result = await engine.ExecutePipelineAsync(
            initial,
            request.Steps,
            (dsId, ct) => LoadDatasetAsResultAsync(dsId, userSubjectId, isAdmin, ct),
            cancellationToken);

        var bounded = result.Rows.Take(Math.Clamp(request.MaxRows, 1, 500)).ToList();
        return new TransformationResultDto(result.Columns, bounded, result.TotalRows);
    }

    public Task<TransformationResultDto> ExecuteSingleAsync(
        Guid datasetId,
        TransformationType type,
        JsonElement config,
        string userSubjectId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        return PreviewPipelineAsync(
            new TransformationPreviewRequestDto(datasetId, [new TransformationStepDto(type, config)]),
            userSubjectId,
            isAdmin,
            cancellationToken);
    }

    public async Task<SavedTransformationDto> SavePipelineAsync(
        SaveTransformationRequestDto request,
        string userSubjectId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        // Verify user has access to source dataset
        await datasetService.PreviewAsync(request.DatasetId, userSubjectId, isAdmin, 1, cancellationToken);

        var entity = new DataTransformation
        {
            DatasetId = request.DatasetId,
            Name = request.Name.Trim(),
            PipelineJson = JsonSerializer.Serialize(request.Steps),
            CreatedBySubjectId = userSubjectId
        };

        await transformationRepository.AddAsync(entity, cancellationToken);
        await transformationRepository.SaveChangesAsync(cancellationToken);

        return new SavedTransformationDto(entity.Id, entity.DatasetId, entity.Name, entity.PipelineJson, entity.CreatedAt);
    }

    private async Task<TransformationResultDto> LoadDatasetAsResultAsync(
        Guid datasetId,
        string userSubjectId,
        bool isAdmin,
        CancellationToken cancellationToken)
    {
        var preview = await datasetService.PreviewAsync(datasetId, userSubjectId, isAdmin, 500, cancellationToken);
        return new TransformationResultDto(
            preview.Columns.Select(c => c.ColumnName).ToList(),
            preview.Rows,
            preview.Rows.Count);
    }
}
