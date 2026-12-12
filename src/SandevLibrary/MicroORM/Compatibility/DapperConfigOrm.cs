using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace SandevLibrary.MicroORM;

/// <summary>
/// Backward-compatible facade for the original DapperConfigOrm API.
/// New development should inject/use IDapperExecutor.
/// Each operation now creates and disposes its own connection.
/// </summary>
public class DapperConfigOrm : IDapperTaskAction
{
    private readonly IDapperExecutor? _executor;

    /// <summary>
    /// Retained for source compatibility. This instance is not configured;
    /// use a connection-string constructor or Dependency Injection.
    /// </summary>
    [Obsolete("Use DapperConfigOrm(connectionString) or register MicroORM with Dependency Injection.")]
    public DapperConfigOrm()
    {
    }

    /// <summary>
    /// DI constructor.
    /// </summary>
    public DapperConfigOrm(IDapperExecutor executor)
    {
        _executor = executor ?? throw new ArgumentNullException(nameof(executor));
    }

    public DapperConfigOrm(string connectionStrings)
        : this(CreateLegacyExecutor(connectionStrings, null, null, null, null, true))
    {
    }

    public DapperConfigOrm(string connectionStrings, int connectionTimeout = 60)
        : this(CreateLegacyExecutor(connectionStrings, connectionTimeout, null, null, null, true))
    {
    }

    public DapperConfigOrm(
        string connectionStrings,
        int connectionTimeout = 60,
        int connectionLifetime = 0)
        : this(CreateLegacyExecutor(connectionStrings, connectionTimeout, connectionLifetime, null, null, true))
    {
    }

    public DapperConfigOrm(
        string connectionStrings,
        int connectionTimeout = 60,
        int connectionLifetime = 0,
        int minPool = 1)
        : this(CreateLegacyExecutor(connectionStrings, connectionTimeout, connectionLifetime, minPool, null, true))
    {
    }

    public DapperConfigOrm(
        string connectionStrings,
        int connectionTimeout = 60,
        int connectionLifetime = 0,
        int minPool = 1,
        int maxPool = 100)
        : this(CreateLegacyExecutor(connectionStrings, connectionTimeout, connectionLifetime, minPool, maxPool, true))
    {
    }

    public DapperConfigOrm(
        string connectionStrings,
        int connectionTimeout = 60,
        int connectionLifetime = 0,
        int minPool = 1,
        int maxPool = 100,
        bool pooling = true)
        : this(CreateLegacyExecutor(connectionStrings, connectionTimeout, connectionLifetime, minPool, maxPool, pooling))
    {
    }

    private IDapperExecutor Executor =>
        _executor ?? throw new InvalidOperationException(
            "DapperConfigOrm was created without configuration. " +
            "Use a connection-string constructor or register SandevLibrary MicroORM in Dependency Injection.");

    public async Task<IEnumerable<TEntity>> ExecuteEnumerableAsync<TEntity>(
        string spName, object? param = null,
        CommandType commandType = CommandType.Text,
        bool sqlTransaction = false, int commandTimeout = 60)
    {
        return await Executor.QueryAsync<TEntity>(
            spName, param, commandType, commandTimeout, sqlTransaction)
            .ConfigureAwait(false);
    }

    public IEnumerable<TEntity> ExecuteEnumerable<TEntity>(
        string spName, object? param = null,
        CommandType commandType = CommandType.Text,
        bool sqlTransaction = false, int commandTimeout = 60)
    {
        return Executor.Query<TEntity>(
            spName, param, commandType, commandTimeout, sqlTransaction);
    }

    public Task<List<TEntity>> ExecuteListAsync<TEntity>(
        string spName, object? param = null,
        CommandType commandType = CommandType.Text,
        bool sqlTransaction = false, int commandTimeout = 60)
    {
        return Executor.QueryListAsync<TEntity>(
            spName, param, commandType, commandTimeout, sqlTransaction);
    }

    public List<TEntity> ExecuteList<TEntity>(
        string spName, object? param = null,
        CommandType commandType = CommandType.Text,
        bool sqlTransaction = false, int commandTimeout = 60)
    {
        return Executor.QueryList<TEntity>(
            spName, param, commandType, commandTimeout, sqlTransaction);
    }

    public async Task<TEntity> ExecuteSingleAsync<TEntity>(
        string spName, object? param = null,
        CommandType commandType = CommandType.Text,
        bool sqlTransaction = false, int commandTimeout = 60)
    {
        TEntity? result = await Executor.QueryFirstOrDefaultAsync<TEntity>(
            spName, param, commandType, commandTimeout, sqlTransaction)
            .ConfigureAwait(false);

        return result!;
    }

    public TEntity ExecuteSingle<TEntity>(
        string spName, object? param = null,
        CommandType commandType = CommandType.Text,
        bool sqlTransaction = false, int commandTimeout = 60)
    {
        return Executor.QueryFirstOrDefault<TEntity>(
            spName, param, commandType, commandTimeout, sqlTransaction)!;
    }

    public async Task<bool> ExecuteBooleanReturnAsync(
        string spName, object? param = null,
        CommandType commandType = CommandType.Text,
        bool sqlTransaction = false, int commandTimeout = 60)
    {
        int affectedRows = await Executor.ExecuteAsync(
            spName, param, commandType, commandTimeout, sqlTransaction)
            .ConfigureAwait(false);

        return affectedRows > 0;
    }

    public bool ExecuteBooleanReturn(
        string spName, object? param = null,
        CommandType commandType = CommandType.Text,
        bool sqlTransaction = false, int commandTimeout = 60)
    {
        return Executor.Execute(
            spName, param, commandType, commandTimeout, sqlTransaction) > 0;
    }

    private static IDapperExecutor CreateLegacyExecutor(
        string connectionString,
        int? connectionTimeout,
        int? connectionLifetime,
        int? minPool,
        int? maxPool,
        bool pooling)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new ArgumentException(
                "Connection string cannot be null or empty.",
                nameof(connectionString));

        var builder = new SqlConnectionStringBuilder(connectionString);

        if (connectionTimeout.HasValue)
            builder["Connect Timeout"] = connectionTimeout.Value;

        if (connectionLifetime.HasValue)
            builder["Load Balance Timeout"] = connectionLifetime.Value;

        if (minPool.HasValue)
            builder["Min Pool Size"] = minPool.Value;

        if (maxPool.HasValue)
            builder["Max Pool Size"] = maxPool.Value;

        builder["Pooling"] = pooling;

        var options = new DapperOrmOptions
        {
            ConnectionString = builder.ConnectionString,
            DefaultCommandTimeout = 60
        };

        DapperOrmOptionsValidator.Validate(options);

        return new DapperExecutor(
            new SqlServerConnectionFactory(options.ConnectionString),
            options);
    }
}
