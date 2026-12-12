using Microsoft.Extensions.DependencyInjection;
using System;

namespace SandevLibrary.MicroORM;

/// <summary>
/// Optional DI helpers for registering Dapper type maps during application startup.
/// </summary>
public static class DapperMappingServiceCollectionExtensions
{
    public static IServiceCollection AddSandevDapperMapping<T>(
        this IServiceCollection services,
        DapperMappingOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(services);
        DapperTypeMapRegistry.Register<T>(options);
        return services;
    }

    public static IServiceCollection AddSandevDapperMapping(
        this IServiceCollection services,
        Type modelType,
        DapperMappingOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(services);
        DapperTypeMapRegistry.Register(modelType, options);
        return services;
    }
}
