using System.Text.Json;
using FinDavos.Data.Application.DTOs;
using FinDavos.Data.Domain.Enums;

namespace FinDavos.Data.Application.Interfaces;

public interface ITransformationOperator
{
    TransformationType Type { get; }

    Task<TransformationResultDto> ApplyAsync(
        TransformationResultDto input,
        JsonElement config,
        Func<Guid, CancellationToken, Task<TransformationResultDto>> datasetLoader,
        CancellationToken cancellationToken = default);
}

public interface ITransformationEngine
{
    Task<TransformationResultDto> ExecutePipelineAsync(
        TransformationResultDto initialData,
        IReadOnlyList<TransformationStepDto> steps,
        Func<Guid, CancellationToken, Task<TransformationResultDto>> datasetLoader,
        CancellationToken cancellationToken = default);
}

public interface ITransformationService
{
    Task<TransformationResultDto> PreviewPipelineAsync(
        TransformationPreviewRequestDto request,
        string userSubjectId,
        bool isAdmin,
        CancellationToken cancellationToken = default);

    Task<TransformationResultDto> ExecuteSingleAsync(
        Guid datasetId,
        TransformationType type,
        JsonElement config,
        string userSubjectId,
        bool isAdmin,
        CancellationToken cancellationToken = default);

    Task<SavedTransformationDto> SavePipelineAsync(
        SaveTransformationRequestDto request,
        string userSubjectId,
        bool isAdmin,
        CancellationToken cancellationToken = default);
}
