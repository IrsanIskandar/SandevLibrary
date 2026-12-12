using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace SandevLibrary.MicroORM;

/// <summary>
/// Provider-independent stored procedure and scalar-function execution over an EF Core DbContext.
/// It reuses the DbContext connection and current EF transaction; it never disposes the DbContext connection.
/// </summary>
public static class StoredProcedureExecutor
{
    public static async Task<int> ExecuteAsync(
        DbContext context,
        string procedureName,
        object? parameters = null,
        int? commandTimeout = null,
        bool useTransaction = false,
        CancellationToken cancellationToken = default)
    {
        Validate(context, procedureName);
        return await ExecuteWithContextAsync(context, useTransaction, cancellationToken,
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    procedureName, parameters, transaction, commandTimeout,
                    CommandType.StoredProcedure, cancellationToken: cancellationToken);
                return await connection.ExecuteAsync(command).ConfigureAwait(false);
            }).ConfigureAwait(false);
    }

    public static int Execute(
        DbContext context,
        string procedureName,
        object? parameters = null,
        int? commandTimeout = null,
        bool useTransaction = false)
    {
        Validate(context, procedureName);
        return ExecuteWithContext(context, useTransaction, (connection, transaction) =>
            connection.Execute(procedureName, parameters, transaction,
                commandTimeout, CommandType.StoredProcedure));
    }

    public static async Task<T?> ExecuteScalarAsync<T>(
        DbContext context,
        string procedureName,
        object? parameters = null,
        int? commandTimeout = null,
        bool useTransaction = false,
        CancellationToken cancellationToken = default)
    {
        Validate(context, procedureName);
        return await ExecuteWithContextAsync(context, useTransaction, cancellationToken,
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    procedureName, parameters, transaction, commandTimeout,
                    CommandType.StoredProcedure, cancellationToken: cancellationToken);
                return await connection.ExecuteScalarAsync<T>(command).ConfigureAwait(false);
            }).ConfigureAwait(false);
    }

    public static T? ExecuteScalar<T>(
        DbContext context,
        string procedureName,
        object? parameters = null,
        int? commandTimeout = null,
        bool useTransaction = false)
    {
        Validate(context, procedureName);
        return ExecuteWithContext(context, useTransaction, (connection, transaction) =>
            connection.ExecuteScalar<T>(procedureName, parameters, transaction,
                commandTimeout, CommandType.StoredProcedure));
    }

    public static async Task<T?> QuerySingleOrDefaultAsync<T>(
        DbContext context,
        string procedureName,
        object? parameters = null,
        int? commandTimeout = null,
        bool useTransaction = false,
        CancellationToken cancellationToken = default)
    {
        Validate(context, procedureName);
        return await ExecuteWithContextAsync(context, useTransaction, cancellationToken,
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    procedureName, parameters, transaction, commandTimeout,
                    CommandType.StoredProcedure, cancellationToken: cancellationToken);
                return await connection.QuerySingleOrDefaultAsync<T>(command).ConfigureAwait(false);
            }).ConfigureAwait(false);
    }

    public static T? QuerySingleOrDefault<T>(
        DbContext context,
        string procedureName,
        object? parameters = null,
        int? commandTimeout = null,
        bool useTransaction = false)
    {
        Validate(context, procedureName);
        return ExecuteWithContext(context, useTransaction, (connection, transaction) =>
            connection.QuerySingleOrDefault<T>(procedureName, parameters, transaction,
                commandTimeout, CommandType.StoredProcedure));
    }

    public static async Task<List<T>> QueryListAsync<T>(
        DbContext context,
        string procedureName,
        object? parameters = null,
        int? commandTimeout = null,
        bool useTransaction = false,
        CancellationToken cancellationToken = default)
    {
        Validate(context, procedureName);
        return await ExecuteWithContextAsync(context, useTransaction, cancellationToken,
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    procedureName, parameters, transaction, commandTimeout,
                    CommandType.StoredProcedure, cancellationToken: cancellationToken);
                var rows = await connection.QueryAsync<T>(command).ConfigureAwait(false);
                return rows.AsList();
            }).ConfigureAwait(false);
    }

    public static List<T> QueryList<T>(DbContext context, string procedureName, object? parameters = null, int? commandTimeout = null, bool useTransaction = false)
    {
        Validate(context, procedureName);

        return ExecuteWithContext(
            context,
            useTransaction,
            (connection, transaction) =>
                connection.Query<T>(
                    procedureName,
                    param: parameters,
                    transaction: transaction,
                    commandTimeout: commandTimeout,
                    commandType: CommandType.StoredProcedure
                ).AsList());
    }

    /// <summary>
    /// Reads two result sets and buffers both before closing the EF Core connection.
    /// </summary>
    public static async Task<(List<TFirst> First, List<TSecond> Second)> QueryMultipleAsync<TFirst, TSecond>(
        DbContext context,
        string procedureName,
        object? parameters = null,
        int? commandTimeout = null,
        bool useTransaction = false,
        CancellationToken cancellationToken = default)
    {
        Validate(context, procedureName);
        return await ExecuteWithContextAsync(context, useTransaction, cancellationToken,
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    procedureName, parameters, transaction, commandTimeout,
                    CommandType.StoredProcedure, cancellationToken: cancellationToken);

                using var grid = await connection.QueryMultipleAsync(command).ConfigureAwait(false);
                var first = (await grid.ReadAsync<TFirst>().ConfigureAwait(false)).AsList();
                var second = (await grid.ReadAsync<TSecond>().ConfigureAwait(false)).AsList();
                return (first, second);
            }).ConfigureAwait(false);
    }

    /// <summary>
    /// Executes a scalar database function using validated identifiers and parameterized arguments.
    /// Function arguments must be supplied as a dictionary; raw SQL argument strings are not accepted.
    /// </summary>
    public static async Task<T?> ExecuteFunctionScalarAsync<T>(
        DbContext context,
        string functionName,
        IReadOnlyDictionary<string, object?>? arguments = null,
        string schema = "dbo",
        int? commandTimeout = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(context);
        string qualifiedName = BuildQualifiedFunctionName(context.Database.GetDbConnection(), schema, functionName);
        var dynamicParameters = new DynamicParameters();
        var placeholders = new List<string>();

        if (arguments is not null)
        {
            foreach (var pair in arguments)
            {
                ValidateIdentifier(pair.Key, nameof(arguments));
                string parameterName = pair.Key.TrimStart('@', ':');
                placeholders.Add("@" + parameterName);
                dynamicParameters.Add(parameterName, pair.Value);
            }
        }

        string sql = $"SELECT {qualifiedName}({string.Join(", ", placeholders)});";

        return await ExecuteWithContextAsync(context, false, cancellationToken,
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    sql, dynamicParameters, transaction, commandTimeout,
                    CommandType.Text, cancellationToken: cancellationToken);
                return await connection.ExecuteScalarAsync<T>(command).ConfigureAwait(false);
            }).ConfigureAwait(false);
    }

    private static async Task<TResult> ExecuteWithContextAsync<TResult>(
        DbContext context,
        bool useTransaction,
        CancellationToken cancellationToken,
        Func<DbConnection, DbTransaction?, Task<TResult>> action)
    {
        DbConnection connection = context.Database.GetDbConnection();
        bool wasOpen = connection.State == ConnectionState.Open;
        IDbContextTransaction? ownedTransaction = null;
        var stopwatch = Stopwatch.StartNew();
        using Activity? activity = DapperDiagnostics.StartActivity("stored-procedure", connection.GetType().Name);
        bool succeeded = false;

        try
        {
            if (!wasOpen)
                await context.Database.OpenConnectionAsync(cancellationToken).ConfigureAwait(false);

            DbTransaction? transaction = context.Database.CurrentTransaction?.GetDbTransaction();

            if (useTransaction && transaction is null)
            {
                ownedTransaction = await context.Database.BeginTransactionAsync(cancellationToken)
                    .ConfigureAwait(false);
                transaction = ownedTransaction.GetDbTransaction();
            }

            TResult result = await action(connection, transaction).ConfigureAwait(false);

            if (ownedTransaction is not null)
                await ownedTransaction.CommitAsync(cancellationToken).ConfigureAwait(false);

            succeeded = true;
            return result;
        }
        catch
        {
            if (ownedTransaction is not null)
            {
                try
                {
                    await ownedTransaction.RollbackAsync(CancellationToken.None).ConfigureAwait(false);
                }
                catch
                {
                    // Preserve the original exception.
                }
            }

            throw;
        }
        finally
        {
            if (ownedTransaction is not null)
                await ownedTransaction.DisposeAsync().ConfigureAwait(false);

            if (!wasOpen)
                await context.Database.CloseConnectionAsync().ConfigureAwait(false);

            stopwatch.Stop();
            activity?.SetStatus(succeeded ? ActivityStatusCode.Ok : ActivityStatusCode.Error);
            DapperDiagnostics.Record(new DapperDiagnosticEvent(
                "stored-procedure", connection.GetType().Name, stopwatch.Elapsed, succeeded));
        }
    }

    private static TResult ExecuteWithContext<TResult>(
        DbContext context,
        bool useTransaction,
        Func<DbConnection, DbTransaction?, TResult> action)
    {
        DbConnection connection = context.Database.GetDbConnection();
        bool wasOpen = connection.State == ConnectionState.Open;
        IDbContextTransaction? ownedTransaction = null;
        var stopwatch = Stopwatch.StartNew();
        using Activity? activity = DapperDiagnostics.StartActivity("stored-procedure-sync", connection.GetType().Name);
        bool succeeded = false;

        try
        {
            if (!wasOpen)
                context.Database.OpenConnection();

            DbTransaction? transaction = context.Database.CurrentTransaction?.GetDbTransaction();

            if (useTransaction && transaction is null)
            {
                ownedTransaction = context.Database.BeginTransaction();
                transaction = ownedTransaction.GetDbTransaction();
            }

            TResult result = action(connection, transaction);
            ownedTransaction?.Commit();
            succeeded = true;
            return result;
        }
        catch
        {
            try { ownedTransaction?.Rollback(); }
            catch { /* Preserve original exception. */ }
            throw;
        }
        finally
        {
            ownedTransaction?.Dispose();
            if (!wasOpen)
                context.Database.CloseConnection();

            stopwatch.Stop();
            activity?.SetStatus(succeeded ? ActivityStatusCode.Ok : ActivityStatusCode.Error);
            DapperDiagnostics.Record(new DapperDiagnosticEvent(
                "stored-procedure-sync", connection.GetType().Name, stopwatch.Elapsed, succeeded));
        }
    }

    private static void Validate(DbContext context, string procedureName)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (string.IsNullOrWhiteSpace(procedureName))
            throw new ArgumentException("Stored procedure name is required.", nameof(procedureName));
    }

    private static string BuildQualifiedFunctionName(DbConnection connection, string schema, string functionName)
    {
        ValidateIdentifier(schema, nameof(schema));
        ValidateIdentifier(functionName, nameof(functionName));

        bool postgres = connection.GetType().Name.Contains("Npgsql", StringComparison.OrdinalIgnoreCase);
        return postgres
            ? $"\"{schema}\".\"{functionName}\""
            : $"[{schema}].[{functionName}]";
    }

    private static void ValidateIdentifier(string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value) ||
            !Regex.IsMatch(value, @"^[A-Za-z_][A-Za-z0-9_]*$", RegexOptions.CultureInvariant))
            throw new ArgumentException("Identifier contains unsupported characters.", parameterName);
    }
}
