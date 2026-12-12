using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace SandevLibrary.MicroORM;

/// <summary>
/// Provider-independent Dapper execution engine.
/// Stateless and safe for singleton registration. Never stores a connection or transaction.
/// </summary>
internal sealed class DapperExecutor : IDapperExecutor
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly int _defaultCommandTimeout;

    public DapperExecutor(IDbConnectionFactory connectionFactory, DapperOrmOptions options)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        DapperOrmOptionsValidator.Validate(options);
        _defaultCommandTimeout = options.DefaultCommandTimeout;
    }

    public Task<IEnumerable<T>> QueryAsync<T>(
        string commandText, object? parameters = null,
        CommandType commandType = CommandType.Text, int? commandTimeout = null,
        bool useTransaction = false, CancellationToken cancellationToken = default,
        IDapperTransaction? transaction = null)
        => ExecuteAsyncCore(commandText, parameters, commandType, commandTimeout,
            useTransaction, cancellationToken, transaction,
            (c, t, cmd) => c.QueryAsync<T>(cmd));

    public IEnumerable<T> Query<T>(
        string commandText, object? parameters = null,
        CommandType commandType = CommandType.Text, int? commandTimeout = null,
        bool useTransaction = false, IDapperTransaction? transaction = null)
        => ExecuteSyncCore(commandText, parameters, commandType, commandTimeout,
            useTransaction, transaction,
            (c, t, cmd) => c.Query<T>(cmd).ToList());

    public async Task<List<T>> QueryListAsync<T>(
        string commandText, object? parameters = null,
        CommandType commandType = CommandType.Text, int? commandTimeout = null,
        bool useTransaction = false, CancellationToken cancellationToken = default,
        IDapperTransaction? transaction = null)
        => (await QueryAsync<T>(commandText, parameters, commandType, commandTimeout,
            useTransaction, cancellationToken, transaction).ConfigureAwait(false)).ToList();

    public List<T> QueryList<T>(
        string commandText, object? parameters = null,
        CommandType commandType = CommandType.Text, int? commandTimeout = null,
        bool useTransaction = false, IDapperTransaction? transaction = null)
        => Query<T>(commandText, parameters, commandType, commandTimeout, useTransaction, transaction).ToList();

    public Task<T?> QueryFirstAsync<T>(
        string commandText, object? parameters = null,
        CommandType commandType = CommandType.Text, int? commandTimeout = null,
        bool useTransaction = false, CancellationToken cancellationToken = default,
        IDapperTransaction? transaction = null)
        => ExecuteAsyncCore<T>(commandText, parameters, commandType, commandTimeout,
            useTransaction, cancellationToken, transaction,
            (c, t, cmd) => c.QueryFirstAsync<T>(cmd));

    public T? QueryFirst<T>(
        string commandText, object? parameters = null,
        CommandType commandType = CommandType.Text, int? commandTimeout = null,
        bool useTransaction = false, IDapperTransaction? transaction = null)
        => ExecuteSyncCore<T?>(commandText, parameters, commandType, commandTimeout,
            useTransaction, transaction, (c, t, cmd) => c.QueryFirst<T>(cmd));

    public Task<T?> QueryFirstOrDefaultAsync<T>(
        string commandText, object? parameters = null,
        CommandType commandType = CommandType.Text, int? commandTimeout = null,
        bool useTransaction = false, CancellationToken cancellationToken = default,
        IDapperTransaction? transaction = null)
        => ExecuteAsyncCore<T?>(commandText, parameters, commandType, commandTimeout,
            useTransaction, cancellationToken, transaction,
            (c, t, cmd) => c.QueryFirstOrDefaultAsync<T>(cmd));

    public T? QueryFirstOrDefault<T>(
        string commandText, object? parameters = null,
        CommandType commandType = CommandType.Text, int? commandTimeout = null,
        bool useTransaction = false, IDapperTransaction? transaction = null)
        => ExecuteSyncCore<T?>(commandText, parameters, commandType, commandTimeout,
            useTransaction, transaction, (c, t, cmd) => c.QueryFirstOrDefault<T>(cmd));

    public Task<T> QuerySingleAsync<T>(
        string commandText, object? parameters = null,
        CommandType commandType = CommandType.Text, int? commandTimeout = null,
        bool useTransaction = false, CancellationToken cancellationToken = default,
        IDapperTransaction? transaction = null)
        => ExecuteAsyncCore<T>(commandText, parameters, commandType, commandTimeout,
            useTransaction, cancellationToken, transaction,
            (c, t, cmd) => c.QuerySingleAsync<T>(cmd));

    public T QuerySingle<T>(
        string commandText, object? parameters = null,
        CommandType commandType = CommandType.Text, int? commandTimeout = null,
        bool useTransaction = false, IDapperTransaction? transaction = null)
        => ExecuteSyncCore<T>(commandText, parameters, commandType, commandTimeout,
            useTransaction, transaction, (c, t, cmd) => c.QuerySingle<T>(cmd));

    public Task<T?> QuerySingleOrDefaultAsync<T>(
        string commandText, object? parameters = null,
        CommandType commandType = CommandType.Text, int? commandTimeout = null,
        bool useTransaction = false, CancellationToken cancellationToken = default,
        IDapperTransaction? transaction = null)
        => ExecuteAsyncCore<T?>(commandText, parameters, commandType, commandTimeout,
            useTransaction, cancellationToken, transaction,
            (c, t, cmd) => c.QuerySingleOrDefaultAsync<T>(cmd));

    public T? QuerySingleOrDefault<T>(
        string commandText, object? parameters = null,
        CommandType commandType = CommandType.Text, int? commandTimeout = null,
        bool useTransaction = false, IDapperTransaction? transaction = null)
        => ExecuteSyncCore<T?>(commandText, parameters, commandType, commandTimeout,
            useTransaction, transaction, (c, t, cmd) => c.QuerySingleOrDefault<T>(cmd));

    public Task<int> ExecuteAsync(
        string commandText, object? parameters = null,
        CommandType commandType = CommandType.Text, int? commandTimeout = null,
        bool useTransaction = false, CancellationToken cancellationToken = default,
        IDapperTransaction? transaction = null)
        => ExecuteAsyncCore(commandText, parameters, commandType, commandTimeout,
            useTransaction, cancellationToken, transaction,
            (c, t, cmd) => c.ExecuteAsync(cmd));

    public int Execute(
        string commandText, object? parameters = null,
        CommandType commandType = CommandType.Text, int? commandTimeout = null,
        bool useTransaction = false, IDapperTransaction? transaction = null)
        => ExecuteSyncCore(commandText, parameters, commandType, commandTimeout,
            useTransaction, transaction, (c, t, cmd) => c.Execute(cmd));

    public Task<T?> ExecuteScalarAsync<T>(
        string commandText, object? parameters = null,
        CommandType commandType = CommandType.Text, int? commandTimeout = null,
        bool useTransaction = false, CancellationToken cancellationToken = default,
        IDapperTransaction? transaction = null)
        => ExecuteAsyncCore<T?>(commandText, parameters, commandType, commandTimeout,
            useTransaction, cancellationToken, transaction,
            (c, t, cmd) => c.ExecuteScalarAsync<T>(cmd));

    public T? ExecuteScalar<T>(
        string commandText, object? parameters = null,
        CommandType commandType = CommandType.Text, int? commandTimeout = null,
        bool useTransaction = false, IDapperTransaction? transaction = null)
        => ExecuteSyncCore<T?>(commandText, parameters, commandType, commandTimeout,
            useTransaction, transaction, (c, t, cmd) => c.ExecuteScalar<T>(cmd));

    public async Task<DapperGridReader> QueryMultipleAsync(
        string commandText, object? parameters = null,
        CommandType commandType = CommandType.Text, int? commandTimeout = null,
        CancellationToken cancellationToken = default, IDapperTransaction? transaction = null)
    {
        ValidateCommand(commandText);
        int timeout = ResolveTimeout(commandTimeout);
        ValidateExternalTransaction(transaction, true);

        if (transaction is not null)
        {
            var command = CreateCommand(commandText, parameters, transaction.DbTransaction,
                commandType, timeout, cancellationToken);
            var grid = await transaction.Connection.QueryMultipleAsync(command).ConfigureAwait(false);
            return new DapperGridReader(grid, null);
        }

        DbConnection connection = await _connectionFactory
            .CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var command = CreateCommand(commandText, parameters, null,
                commandType, timeout, cancellationToken);
            var grid = await connection.QueryMultipleAsync(command).ConfigureAwait(false);
            return new DapperGridReader(grid, connection);
        }
        catch
        {
            await connection.DisposeAsync().ConfigureAwait(false);
            throw;
        }
    }

    public DapperGridReader QueryMultiple(
        string commandText, object? parameters = null,
        CommandType commandType = CommandType.Text, int? commandTimeout = null,
        IDapperTransaction? transaction = null)
    {
        ValidateCommand(commandText);
        int timeout = ResolveTimeout(commandTimeout);
        ValidateExternalTransaction(transaction, true);

        if (transaction is not null)
        {
            var command = CreateCommand(commandText, parameters, transaction.DbTransaction,
                commandType, timeout);
            return new DapperGridReader(transaction.Connection.QueryMultiple(command), null);
        }

        DbConnection connection = _connectionFactory.CreateConnection();
        try
        {
            connection.Open();
            var command = CreateCommand(commandText, parameters, null, commandType, timeout);
            var grid = connection.QueryMultiple(command);
            return new DapperGridReader(grid, connection);
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }

    public async IAsyncEnumerable<T> StreamAsync<T>(
        string commandText, object? parameters = null,
        CommandType commandType = CommandType.Text, int? commandTimeout = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default,
        IDapperTransaction? transaction = null)
    {
        ValidateCommand(commandText);
        int timeout = ResolveTimeout(commandTimeout);
        ValidateExternalTransaction(transaction, true);

        if (transaction is not null)
        {
            var command = CreateCommand(commandText, parameters, transaction.DbTransaction,
                commandType, timeout, cancellationToken);

            // Dapper 2.x QueryUnbufferedAsync accepts SQL + parameter arguments,
            // not CommandDefinition. Cancellation is supplied through WithCancellation.
            await foreach (T item in transaction.Connection
                .QueryUnbufferedAsync<T>(
                    commandText,
                    parameters,
                    transaction.DbTransaction,
                    timeout,
                    commandType)
                .WithCancellation(cancellationToken)
                .ConfigureAwait(false))
            {
                yield return item;
            }

            yield break;
        }

        await using DbConnection connection = await _connectionFactory
            .CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);

        // Dapper 2.x QueryUnbufferedAsync accepts SQL + parameter arguments,
        // not CommandDefinition. Cancellation is supplied through WithCancellation.
        await foreach (T item in connection
            .QueryUnbufferedAsync<T>(
                commandText,
                parameters,
                transaction: null,
                commandTimeout: timeout,
                commandType: commandType)
            .WithCancellation(cancellationToken)
            .ConfigureAwait(false))
        {
            yield return item;
        }
    }

    private async Task<TResult> ExecuteAsyncCore<TResult>(
        string commandText, object? parameters, CommandType commandType,
        int? commandTimeout, bool useTransaction, CancellationToken cancellationToken,
        IDapperTransaction? externalTransaction,
        Func<DbConnection, DbTransaction?, CommandDefinition, Task<TResult>> operation)
    {
        ValidateCommand(commandText);
        ValidateTransactionSelection(useTransaction, externalTransaction);
        int timeout = ResolveTimeout(commandTimeout);

        if (externalTransaction is not null)
        {
            ValidateExternalTransaction(externalTransaction, true);
            var command = CreateCommand(commandText, parameters, externalTransaction.DbTransaction,
                commandType, timeout, cancellationToken);
            return await operation(externalTransaction.Connection, externalTransaction.DbTransaction, command)
                .ConfigureAwait(false);
        }

        await using DbConnection connection = await _connectionFactory
            .CreateOpenConnectionAsync(cancellationToken).ConfigureAwait(false);

        if (!useTransaction)
        {
            var command = CreateCommand(commandText, parameters, null, commandType, timeout, cancellationToken);
            return await operation(connection, null, command).ConfigureAwait(false);
        }

        await using DbTransaction localTransaction = await connection
            .BeginTransactionAsync(cancellationToken).ConfigureAwait(false);

        try
        {
            var command = CreateCommand(commandText, parameters, localTransaction,
                commandType, timeout, cancellationToken);
            TResult result = await operation(connection, localTransaction, command).ConfigureAwait(false);
            await localTransaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            return result;
        }
        catch
        {
            try { await localTransaction.RollbackAsync(CancellationToken.None).ConfigureAwait(false); }
            catch { /* Preserve the original exception. */ }
            throw;
        }
    }

    private TResult ExecuteSyncCore<TResult>(
        string commandText, object? parameters, CommandType commandType,
        int? commandTimeout, bool useTransaction, IDapperTransaction? externalTransaction,
        Func<DbConnection, DbTransaction?, CommandDefinition, TResult> operation)
    {
        ValidateCommand(commandText);
        ValidateTransactionSelection(useTransaction, externalTransaction);
        int timeout = ResolveTimeout(commandTimeout);

        if (externalTransaction is not null)
        {
            ValidateExternalTransaction(externalTransaction, true);
            var command = CreateCommand(commandText, parameters, externalTransaction.DbTransaction,
                commandType, timeout);
            return operation(externalTransaction.Connection, externalTransaction.DbTransaction, command);
        }

        using DbConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        if (!useTransaction)
        {
            var command = CreateCommand(commandText, parameters, null, commandType, timeout);
            return operation(connection, null, command);
        }

        using DbTransaction localTransaction = connection.BeginTransaction();
        try
        {
            var command = CreateCommand(commandText, parameters, localTransaction, commandType, timeout);
            TResult result = operation(connection, localTransaction, command);
            localTransaction.Commit();
            return result;
        }
        catch
        {
            try { localTransaction.Rollback(); }
            catch { /* Preserve the original exception. */ }
            throw;
        }
    }

    private static CommandDefinition CreateCommand(
        string commandText, object? parameters, IDbTransaction? transaction,
        CommandType commandType, int commandTimeout, CancellationToken cancellationToken = default)
        => new(commandText, parameters, transaction, commandTimeout, commandType,
            cancellationToken: cancellationToken);

    private int ResolveTimeout(int? commandTimeout)
    {
        int timeout = commandTimeout ?? _defaultCommandTimeout;
        if (timeout < 0)
            throw new ArgumentOutOfRangeException(nameof(commandTimeout), "Command timeout cannot be negative.");
        return timeout;
    }

    private static void ValidateCommand(string commandText)
    {
        if (string.IsNullOrWhiteSpace(commandText))
            throw new ArgumentException("SQL command text or stored procedure name is required.", nameof(commandText));
    }

    private static void ValidateTransactionSelection(bool useTransaction, IDapperTransaction? transaction)
    {
        if (useTransaction && transaction is not null)
            throw new ArgumentException("Do not combine useTransaction=true with an explicit IDapperTransaction.");
    }

    private static void ValidateExternalTransaction(IDapperTransaction? transaction, bool requireOpen)
    {
        if (transaction is null) return;
        if (transaction.IsCompleted)
            throw new InvalidOperationException("The supplied transaction has already completed.");
        if (requireOpen && transaction.Connection.State != ConnectionState.Open)
            throw new InvalidOperationException("The supplied transaction connection is not open.");
        if (!ReferenceEquals(transaction.DbTransaction.Connection, transaction.Connection))
            throw new InvalidOperationException("The supplied transaction does not belong to its exposed connection.");
    }
}
