namespace IParbudpora.Api.Contracts.Responses;

public sealed class ApiResponse<T>
{
    public int StatusCode { get; init; }

    public bool Success { get; init; }

    public string Message { get; init; } = string.Empty;

    public T? Data { get; init; }

    public string? TraceId { get; init; }

    public static ApiResponse<T> Ok(
        T? data,
        string message = "Request berhasil diproses.",
        string? traceId = null)
    {
        return new ApiResponse<T>
        {
            StatusCode = 200,
            Success = true,
            Message = message,
            Data = data,
            TraceId = traceId
        };
    }

    public static ApiResponse<T> Created(
        T? data,
        string message = "Data berhasil dibuat.",
        string? traceId = null)
    {
        return new ApiResponse<T>
        {
            StatusCode = 201,
            Success = true,
            Message = message,
            Data = data,
            TraceId = traceId
        };
    }
}
