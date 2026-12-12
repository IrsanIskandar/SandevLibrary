using Microsoft.Extensions.DependencyInjection;
using System;

namespace SandevLibrary.MicroORM;

public static class MicroOrmEnterpriseServiceCollectionExtensions
{
    /// <summary>
    /// Registers Phase 6 diagnostics, retry policy, and SQL Server bulk executor.
    /// This method does not replace the core MicroORM provider registration.
    /// </summary>
    public static IServiceCollection AddSandevMicroOrmEnterpriseFeatures(
        this IServiceCollection services,
        Action<DapperRetryOptions>? configureRetry = null)
    {
        ArgumentNullException.ThrowIfNull(services);

        var retryOptions = new DapperRetryOptions();
        configureRetry?.Invoke(retryOptions);
        retryOptions.Validate();

        services.AddSingleton(retryOptions);
        services.AddSingleton<IDapperRetryPolicy, DapperRetryPolicy>();
        services.AddSingleton<SqlServerBulkExecutor>();
        services.AddSingleton<SqlServerTvpExecutor>();

        return services;
    }
}
