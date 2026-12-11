namespace FinDavos.Shared.Contracts.Models;

/// <summary>
/// Standardized API response envelope across all FinDavos microservices.
/// </summary>
public class ApiResponse<T>
{
    public bool Success { get; init; }
    public T? Data { get; init; }
    public string? Message { get; init; }
    public IReadOnlyList<string> Errors { get; init; } = [];
    public string? CorrelationId { get; init; }

    public static ApiResponse<T> Ok(T data, string? message = null, string? correlationId = null) =>
        new() { Success = true, Data = data, Message = message, CorrelationId = correlationId };

    public static ApiResponse<T> Fail(string message, IReadOnlyList<string>? errors = null, string? correlationId = null) =>
        new() { Success = false, Message = message, Errors = errors ?? [], CorrelationId = correlationId };
}
