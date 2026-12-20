namespace IParbudpora.Api.Contracts.Responses;

public sealed class ApiErrorResponse
{
    public int StatusCode { get; init; }

    public bool Success => false;

    public string Message { get; init; } = string.Empty;

    public Dictionary<string, string[]>? Errors { get; init; }

    public string? TraceId { get; init; }

    public static ApiErrorResponse Create(
        int statusCode,
        string message,
        string? traceId = null,
        Dictionary<string, string[]>? errors = null)
    {
        return new ApiErrorResponse
        {
            StatusCode = statusCode,
            Message = message,
            TraceId = traceId,
            Errors = errors
        };
    }
}
