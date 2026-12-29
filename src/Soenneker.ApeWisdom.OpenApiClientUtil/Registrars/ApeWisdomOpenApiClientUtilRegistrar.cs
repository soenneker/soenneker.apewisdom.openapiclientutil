using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.ApeWisdom.HttpClients.Registrars;
using Soenneker.ApeWisdom.OpenApiClientUtil.Abstract;

namespace Soenneker.ApeWisdom.OpenApiClientUtil.Registrars;

/// <summary>
/// Registers the OpenAPI client utility for dependency injection.
/// </summary>
public static class ApeWisdomOpenApiClientUtilRegistrar
{
    /// <summary>
    /// Adds <see cref="ApeWisdomOpenApiClientUtil"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddApeWisdomOpenApiClientUtilAsSingleton(this IServiceCollection services)
    {
        services.AddApeWisdomOpenApiHttpClientAsSingleton()
                .TryAddSingleton<IApeWisdomOpenApiClientUtil, ApeWisdomOpenApiClientUtil>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="ApeWisdomOpenApiClientUtil"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddApeWisdomOpenApiClientUtilAsScoped(this IServiceCollection services)
    {
        services.AddApeWisdomOpenApiHttpClientAsSingleton()
                .TryAddScoped<IApeWisdomOpenApiClientUtil, ApeWisdomOpenApiClientUtil>();

        return services;
    }
}
