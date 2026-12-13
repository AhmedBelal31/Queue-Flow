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


        services.AddOpenApi();
        

        services.AddProblemDetails();

        services.AddExceptionHandler<GlobalExceptionHandler>();

        services.AddScoped<IProviderService, ProviderService>();

        
        services.AddValidatorsFromAssemblyContaining<CreateProviderRequestValidator>();

        services.AddScoped<ValidationFilter>();

        services.AddControllers(options =>
        {
            options.Filters.AddService<ValidationFilter>();
            options.Filters.Add<ApiResponseFilter>();
        });

        
        
        return services;
    }
}