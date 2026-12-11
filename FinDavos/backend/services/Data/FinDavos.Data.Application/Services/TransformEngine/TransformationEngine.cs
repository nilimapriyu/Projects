using FinDavos.Data.Application.DTOs;
using FinDavos.Data.Application.Interfaces;
using FinDavos.Data.Domain.Enums;

namespace FinDavos.Data.Application.Services.TransformEngine;

public sealed class TransformationEngine(IEnumerable<ITransformationOperator> operators) : ITransformationEngine
{
    private readonly Dictionary<TransformationType, ITransformationOperator> _operators =
        operators.ToDictionary(op => op.Type);

    public async Task<TransformationResultDto> ExecutePipelineAsync(
        TransformationResultDto initialData,
        IReadOnlyList<TransformationStepDto> steps,
        Func<Guid, CancellationToken, Task<TransformationResultDto>> datasetLoader,
        CancellationToken cancellationToken = default)
    {
        var current = initialData;
        foreach (var step in steps)
        {
            if (!_operators.TryGetValue(step.Type, out var op))
            {
                throw new NotSupportedException($"Transformation operator '{step.Type}' is not registered.");
            }

            current = await op.ApplyAsync(current, step.Config, datasetLoader, cancellationToken);
        }

        return current;
    }
}
