using Serilog.Context;

namespace QueueFlow.Middleware;

public class CorrelationIdMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        // ASP.NET Core already provides a unique ID for this request.
        var correlationId = context.TraceIdentifier;

        // Return the ID to the client.
        context.Response.Headers["X-Correlation-ID"] = correlationId;

        // Make the ID available to all logs during this request.
        using (LogContext.PushProperty("CorrelationId", correlationId))
        {
            await next(context);
        }
    }
}
