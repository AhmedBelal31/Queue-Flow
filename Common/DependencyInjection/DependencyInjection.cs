using QueueFlow.Common.Exceptions;
using QueueFlow.Common.Filters;
using QueueFlow.Features.Providers.Data.Validators;
using QueueFlow.Features.Providers.Services;

namespace QueueFlow.Common.DependencyInjection;

using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {

        services.AddValidatorsFromAssemblyContaining<CreateProviderRequestValidator>();

        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, _, _) =>
            {
                document.Info.Title = "QueueFlow API";
                document.Info.Version = "v1";
                document.Info.Description =
                    "REST API for QueueFlow — managing service providers, services, employees, customers, and appointments.";
                return Task.CompletedTask;
            });
        });

        services.AddProblemDetails();

        services.AddExceptionHandler<GlobalExceptionHandler>();

        services.AddScoped<IProviderService, ProviderService>();

        services.AddScoped<ValidationFilter>();

        services.AddControllers(options =>
        {
            options.Filters.AddService<ValidationFilter>();
            options.Filters.Add<ApiResponseFilter>();
        });

        
        
        return services;
    }
}