using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace QueueFlow.Common.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddAuthConfiguration(configuration)
            .AddApiDocumentation()
            .AddWebApiConfiguration(configuration)
            .AddFeatureServices(configuration);

        return services;
    }
}
