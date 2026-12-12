using System;
using System.Data.Common;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;

namespace SandevLibrary.MicroORM;

/// <summary>
/// Dependency Injection registration helpers for SandevLibrary MicroORM.
/// </summary>
public static class MicroOrmServiceCollectionExtensions
{
    public static IServiceCollection AddSandevMicroOrm(
        this IServiceCollection services,
        Action<DapperOrmOptions> configure,
        DbProviderFactory providerFactory)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configure);
        ArgumentNullException.ThrowIfNull(providerFactory);

        var options = new DapperOrmOptions();
        configure(options);
        DapperOrmOptionsValidator.Validate(options);

        services.AddSingleton(options);
        services.AddSingleton<IDbConnectionFactory>(_ =>
            new DbProviderConnectionFactory(providerFactory, options.ConnectionString));

        services.AddSingleton<IDapperExecutor, DapperExecutor>();
        services.AddSingleton<IDapperTransactionManager, DapperTransactionManager>();

        services.AddTransient<DapperConfigOrm>(sp =>
            new DapperConfigOrm(sp.GetRequiredService<IDapperExecutor>()));

        services.AddTransient<IDapperTaskAction>(sp =>
            sp.GetRequiredService<DapperConfigOrm>());

        return services;
    }

    public static IServiceCollection AddSandevSqlServerMicroOrm(
        this IServiceCollection services,
        Action<DapperOrmOptions> configure)
        => services.AddSandevMicroOrm(configure, SqlClientFactory.Instance);

    public static IServiceCollection AddSandevPostgreSqlMicroOrm(
        this IServiceCollection services,
        Action<DapperOrmOptions> configure,
        DbProviderFactory npgsqlProviderFactory)
        => services.AddSandevMicroOrm(configure, npgsqlProviderFactory);
}
