using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace QueueFlow.Middleware;

public class GlobalExceptionMiddleware(
    RequestDelegate next,
    ILogger<GlobalExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            logger.LogError(
                exception,
                "Unhandled exception occurred. TraceId: {TraceId}",
                Activity.Current?.Id ?? context.TraceIdentifier
            );

            if (context.Response.HasStarted)
            {
                throw;
            }

            context.Response.Clear();
            context.Response.StatusCode =
                StatusCodes.Status500InternalServerError;

            context.Response.ContentType = "application/problem+json";

            var problemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "An unexpected error occurred.",
                Detail = "An error occurred while processing your request.",
                Instance = context.Request.Path
            };

            problemDetails.Extensions["traceId"] =
                Activity.Current?.Id ?? context.TraceIdentifier;

            await context.Response.WriteAsJsonAsync(
                problemDetails,
                cancellationToken: context.RequestAborted
            );
        }
    }
}