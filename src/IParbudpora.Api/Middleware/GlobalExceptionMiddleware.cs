using System.Text.Json;
using IParbudpora.Api.Contracts.Responses;
using IParbudpora.Domain.Common.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace IParbudpora.Api.Middleware;

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context, Exception exception, CancellationToken cancellationToken)
        {
            var (status, message) = exception is DomainException ? (400,exception.Message) : (500,"Terjadi Kesalahaan Pada Server");
            if(statust == 500) logger.LogError(exception,"Undhandled. TraceId: {traceId}",context.TraceIdentifier);

            context.Response.StatusCode = status;
            await context.Response.WriteAsJsonAsync(
                ApiErrorResponse.Create(status,message,context.TraceIdentifier),cacellationToken);
            return true;
        }
}