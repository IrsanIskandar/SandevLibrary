using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;

namespace SandevLibrary.MicroORM;

/// <summary>
/// Canonical provider-neutral DbContext stored procedure extensions.
/// </summary>
public static class StoredProcedureExtensions
{
    public static async Task<T?> ExecuteScalarSPAsync<T>(
        this DbContext context, string storedProcedureName, DbParameter[]? parameters,
        int? commandTimeout = null, CancellationToken cancellationToken = default)
    {
        var set = new StoredProcedureParameterSet(parameters);
        T? result = await StoredProcedureExecutor.ExecuteScalarAsync<T>(
            context, storedProcedureName, set.DynamicParameters, commandTimeout,
            cancellationToken: cancellationToken).ConfigureAwait(false);
        set.CopyOutputValues();
        return result;
    }

    public static T? ExecuteScalarSP<T>(
        this DbContext context, string storedProcedureName, DbParameter[]? parameters,
        int? commandTimeout = null)
    {
        var set = new StoredProcedureParameterSet(parameters);
        T? result = StoredProcedureExecutor.ExecuteScalar<T>(
            context, storedProcedureName, set.DynamicParameters, commandTimeout);
        set.CopyOutputValues();
        return result;
    }

    public static async Task ExecuteSPVoidAsync(
        this DbContext context, string storedProcedureName, DbParameter[]? parameters,
        int? commandTimeout = null, CancellationToken cancellationToken = default)
    {
        var set = new StoredProcedureParameterSet(parameters);
        await StoredProcedureExecutor.ExecuteAsync(
            context, storedProcedureName, set.DynamicParameters, commandTimeout,
            cancellationToken: cancellationToken).ConfigureAwait(false);
        set.CopyOutputValues();
    }

    public static void ExecuteSPVoid(
        this DbContext context, string storedProcedureName, DbParameter[]? parameters,
        int? commandTimeout = null)
    {
        var set = new StoredProcedureParameterSet(parameters);
        StoredProcedureExecutor.Execute(context, storedProcedureName, set.DynamicParameters, commandTimeout);
        set.CopyOutputValues();
    }

    public static async Task<T?> ExecuteSPSingleAsync<T>(
        this DbContext context, string storedProcedureName, DbParameter[]? parameters,
        int? commandTimeout = null, CancellationToken cancellationToken = default)
    {
        var set = new StoredProcedureParameterSet(parameters);
        T? result = await StoredProcedureExecutor.QuerySingleOrDefaultAsync<T>(
            context, storedProcedureName, set.DynamicParameters, commandTimeout,
            cancellationToken: cancellationToken).ConfigureAwait(false);
        set.CopyOutputValues();
        return result;
    }

    public static T? ExecuteSPSingle<T>(
        this DbContext context, string storedProcedureName, DbParameter[]? parameters,
        int? commandTimeout = null)
    {
        var set = new StoredProcedureParameterSet(parameters);
        T? result = StoredProcedureExecutor.QuerySingleOrDefault<T>(
            context, storedProcedureName, set.DynamicParameters, commandTimeout);
        set.CopyOutputValues();
        return result;
    }

    public static async Task<List<T>> ExecuteSPListAsync<T>(
        this DbContext context, string storedProcedureName, DbParameter[]? parameters,
        int? commandTimeout = null, CancellationToken cancellationToken = default)
    {
        var set = new StoredProcedureParameterSet(parameters);
        List<T> result = await StoredProcedureExecutor.QueryListAsync<T>(
            context, storedProcedureName, set.DynamicParameters, commandTimeout,
            cancellationToken: cancellationToken).ConfigureAwait(false);
        set.CopyOutputValues();
        return result;
    }

    public static List<T> ExecuteSPList<T>(
        this DbContext context, string storedProcedureName, DbParameter[]? parameters,
        int? commandTimeout = null)
    {
        var set = new StoredProcedureParameterSet(parameters);
        List<T> result = StoredProcedureExecutor.QueryList<T>(
            context, storedProcedureName, set.DynamicParameters, commandTimeout);
        set.CopyOutputValues();
        return result;
    }

    public static Task<List<T>> ExecuteSPListNoParamAsync<T>(
        this DbContext context, string storedProcedureName,
        int? commandTimeout = null, CancellationToken cancellationToken = default)
        => StoredProcedureExecutor.QueryListAsync<T>(
            context, storedProcedureName, null, commandTimeout, cancellationToken: cancellationToken);

    public static List<T> ExecuteSPListNoParam<T>(
        this DbContext context, string storedProcedureName, int? commandTimeout = null)
        => StoredProcedureExecutor.QueryList<T>(context, storedProcedureName, null, commandTimeout);

    public static int ExecuteScalarInt(
        this DbContext context, string storedProcedureName, DbParameter[]? parameters)
    {
        object? value = context.ExecuteScalarSP<object>(storedProcedureName, parameters);
        return value is null or DBNull ? 0 : Convert.ToInt32(value);
    }

    public static bool ExecuteScalarBool(
        this DbContext context, string storedProcedureName, DbParameter[]? parameters)
    {
        object? value = context.ExecuteScalarSP<object>(storedProcedureName, parameters);
        return value is not null and not DBNull && Convert.ToBoolean(value);
    }

    public static string? ExecuteScalarString(
        this DbContext context, string storedProcedureName, DbParameter[]? parameters)
    {
        object? value = context.ExecuteScalarSP<object>(storedProcedureName, parameters);
        return value is null or DBNull ? null : Convert.ToString(value);
    }

    [Obsolete("Use ExecuteFunctionScalarAsync with a parameter dictionary. Raw SQL parameter text is unsafe.")]
    public static Task<T?> ExecuteScalarSFAsync<T>(
        this DbContext context, string storedFunctionName, string parameters = "", string schema = "dbo")
    {
        if (!string.IsNullOrWhiteSpace(parameters))
            throw new NotSupportedException(
                "Raw SQL function arguments are no longer supported. Use ExecuteFunctionScalarAsync with a parameter dictionary.");

        return StoredProcedureExecutor.ExecuteFunctionScalarAsync<T>(
            context, storedFunctionName, null, schema);
    }

    [Obsolete("Use ExecuteFunctionScalarAsync with a parameter dictionary. Raw SQL parameter text is unsafe.")]
    public static T? ExecuteScalarSF<T>(
        this DbContext context, string storedFunctionName, string parameters = "", string schema = "dbo")
    {
        if (!string.IsNullOrWhiteSpace(parameters))
            throw new NotSupportedException(
                "Raw SQL function arguments are no longer supported. Use ExecuteFunctionScalarAsync with a parameter dictionary.");

        return StoredProcedureExecutor.ExecuteFunctionScalarAsync<T>(
            context, storedFunctionName, null, schema).GetAwaiter().GetResult();
    }
}
