using System.Text.Json;
using IParbudpora.Api.Contracts.Responses;

namespace IParbudpora.Api.Middleware;

public sealed class GlobalExceptionMiddleware{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            if (context.Response.HasStarted)
            {
                throw;
            }

            _logger.LogError(
                exception,
                "Unhandled exception occurred. TraceId: {TraceId}",
                context.TraceIdentifier);

            context.Response.Clear();
            context.Response.StatusCode =
                StatusCodes.Status500InternalServerError;

            context.Response.ContentType = "application/json";

            var response = ApiErrorResponse.Create(
                statusCode: context.Response.StatusCode,
                message: "Terjadi kesalahan pada server.",
                traceId: context.TraceIdentifier);

            await context.Response.WriteAsJsonAsync(
                response,
                cancellationToken: context.RequestAborted);
        }
    }
}