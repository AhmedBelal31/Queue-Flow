using System.Threading.RateLimiting;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using QueueFlow.Common.Exceptions;
using QueueFlow.Common.Filters;
using QueueFlow.Features.Providers.Validators;

namespace QueueFlow.Common.DependencyInjection;

internal static class WebApiExtensions
{
    public static IServiceCollection AddWebApiConfiguration(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSignalR();
        services.AddHealthChecks();

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 100,
                        Window = TimeSpan.FromMinutes(1),
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = 5
                    }));
        });

        var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();

        services.AddCors(options =>
        {
            options.AddPolicy("AllowFrontend", policy =>
            {
                if (allowedOrigins is { Length: > 0 })
                {
                    policy.WithOrigins(allowedOrigins)
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                }
                else
                {
                    policy.SetIsOriginAllowed(_ => true)
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                }
            });
        });

        services.AddValidatorsFromAssemblyContaining<CreateProviderRequestValidator>();

        services.AddProblemDetails();
        services.AddExceptionHandler<GlobalExceptionHandler>();

        services.AddScoped<ValidationFilter>();

        services.AddControllers(options =>
        {
            options.Filters.AddService<ValidationFilter>();
            options.Filters.Add<ApiResponseFilter>();
        });

        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.InvalidModelStateResponseFactory = BuildValidationErrorResponse;
        });

        return services;
    }

    private static IActionResult BuildValidationErrorResponse(ActionContext context)
    {
        var errors = context.ModelState
            .Where(x => x.Value?.Errors.Count > 0)
            .ToDictionary(
                kvp => kvp.Key.TrimStart('$', '.'),
                kvp => kvp.Value!.Errors
                    .Select(e => FormatValidationError(e.ErrorMessage))
                    .ToArray());

        var problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Bad Request",
            Detail = "One or more validation errors occurred.",
            Instance = context.HttpContext.Request.Path
        };

        problemDetails.Extensions["errorCode"] = "VALIDATION_ERROR";
        problemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier;
        problemDetails.Extensions["errors"] = errors;

        return new BadRequestObjectResult(problemDetails)
        {
            ContentTypes = { "application/problem+json" }
        };
    }

    private static string FormatValidationError(string errorMessage)
    {
        if (errorMessage.Contains("System.TimeOnly", StringComparison.OrdinalIgnoreCase))
            return "Invalid time format. Use HH:mm or HH:mm:ss (e.g. 09:00:00).";

        if (errorMessage.Contains("System.DateOnly", StringComparison.OrdinalIgnoreCase))
            return "Invalid date format. Use yyyy-MM-dd (e.g. 2026-05-01).";

        if (errorMessage.Contains("could not be converted", StringComparison.OrdinalIgnoreCase))
            return "Invalid value format.";

        return errorMessage;
    }
}
