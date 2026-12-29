using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.Equibles.HttpClients.Abstract;
using Soenneker.Utils.HttpClientCache.Registrar;

namespace Soenneker.Equibles.HttpClients.Registrars;

/// <summary>
/// Registers the OpenAPI HttpClient wrapper for dependency injection.
/// </summary>
public static class EquiblesOpenApiHttpClientRegistrar
{
    /// <summary>
    /// Adds <see cref="EquiblesOpenApiHttpClient"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddEquiblesOpenApiHttpClientAsSingleton(this IServiceCollection services)
    {
        services.AddHttpClientCacheAsSingleton()
                .TryAddSingleton<IEquiblesOpenApiHttpClient, EquiblesOpenApiHttpClient>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="EquiblesOpenApiHttpClient"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddEquiblesOpenApiHttpClientAsScoped(this IServiceCollection services)
    {
        services.AddHttpClientCacheAsSingleton()
                .TryAddScoped<IEquiblesOpenApiHttpClient, EquiblesOpenApiHttpClient>();

        return services;
    }
}
