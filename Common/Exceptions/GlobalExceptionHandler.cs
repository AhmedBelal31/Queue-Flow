
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace QueueFlow.Common.Exceptions;



public sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger,
    IProblemDetailsService problemDetailsService)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (httpContext.Response.HasStarted)
        {
            logger.LogError(
                exception,
                "The response has already started. Cannot handle the exception. TraceId: {TraceId}",
                httpContext.TraceIdentifier);

            return false;
        }

        var appException = exception as AppException;

        var statusCode = appException?.StatusCode
            ?? StatusCodes.Status500InternalServerError;

        var errorCode = appException?.ErrorCode
            ?? "INTERNAL_SERVER_ERROR";

        var title = statusCode switch
        {
            StatusCodes.Status400BadRequest => "Bad Request",
            StatusCodes.Status404NotFound => "Resource Not Found",
            StatusCodes.Status409Conflict => "Conflict",
            _ => "Internal Server Error"
        };

        if (statusCode >= 500)
        {
            logger.LogError(
                exception,
                "Unhandled exception. ErrorCode: {ErrorCode}, TraceId: {TraceId}",
                errorCode,
                httpContext.TraceIdentifier);
        }
        else
        {
            logger.LogWarning(
                "Request failed. ErrorCode: {ErrorCode}, StatusCode: {StatusCode}, TraceId: {TraceId}",
                errorCode,
                statusCode,
                httpContext.TraceIdentifier);
        }

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = statusCode >= 500
                ? "An unexpected error occurred while processing your request."
                : exception.Message,
            Instance = httpContext.Request.Path
        };

        problemDetails.Extensions["errorCode"] = errorCode;
        problemDetails.Extensions["traceId"] =
            httpContext.TraceIdentifier;

        if (exception is ValidationException validationException)
        {
            problemDetails.Extensions["errors"] =
                validationException.Errors;
        }

        httpContext.Response.StatusCode = statusCode;

        var problemDetailsContext = new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problemDetails
        };

        var written = await problemDetailsService.TryWriteAsync(
            problemDetailsContext);

        if (!written)
        {
            httpContext.Response.ContentType = "application/problem+json";

            await httpContext.Response.WriteAsJsonAsync(
                problemDetails,
                cancellationToken);
        }

        return true;
    }
}
