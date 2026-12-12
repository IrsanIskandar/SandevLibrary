using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Threading.Tasks;

namespace SandevLibrary.MicroORM;

/// <summary>
/// Obsolete static-call compatibility wrapper. The canonical extension methods are in StoredProcedureExtensions.
/// This class intentionally has no extension methods to avoid ambiguous extension resolution.
/// </summary>
[Obsolete("Use StoredProcedureExtensions or StoredProcedureExecutor. This compatibility wrapper will be removed in a future major version.")]
public static class StoredProcedureExecutorMicrosoftDataSqlClient
{
    [Obsolete("Use StoredProcedureExecutor.ExecuteFunctionScalarAsync with a parameter dictionary.")]
    public static Task<T?> ExecuteScalarSFAsync<T>(DbContext context, string functionName, string parameters = "", string schema = "dbo")
        => StoredProcedureExtensions.ExecuteScalarSFAsync<T>(context, functionName, parameters, schema);
    [Obsolete("Use StoredProcedureExecutor.ExecuteFunctionScalarAsync with a parameter dictionary.")]
    public static T? ExecuteScalarSF<T>(DbContext context, string functionName, string parameters = "", string schema = "dbo")
        => StoredProcedureExtensions.ExecuteScalarSF<T>(context, functionName, parameters, schema);
    public static Task<T?> ExecuteScalarSPAsync<T>(DbContext context, string name, DbParameter[] parameters)
        => StoredProcedureExtensions.ExecuteScalarSPAsync<T>(context, name, parameters);
    public static T? ExecuteScalarSP<T>(DbContext context, string name, DbParameter[] parameters)
        => StoredProcedureExtensions.ExecuteScalarSP<T>(context, name, parameters);
    public static Task ExecuteSPVoidAsync(DbContext context, string name, DbParameter[] parameters)
        => StoredProcedureExtensions.ExecuteSPVoidAsync(context, name, parameters);
    public static int ExecuteScalarInt(DbContext context, string name, DbParameter[] parameters)
        => StoredProcedureExtensions.ExecuteScalarInt(context, name, parameters);
    public static bool ExecuteScalarBool(DbContext context, string name, DbParameter[] parameters)
        => StoredProcedureExtensions.ExecuteScalarBool(context, name, parameters);
    public static string? ExecuteScalarString(DbContext context, string name, DbParameter[] parameters)
        => StoredProcedureExtensions.ExecuteScalarString(context, name, parameters);
    public static void ExecuteSPVoid(DbContext context, string name, DbParameter[] parameters)
        => StoredProcedureExtensions.ExecuteSPVoid(context, name, parameters);
    public static Task<T?> ExecuteSPSingleAsync<T>(DbContext context, string name, DbParameter[] parameters)
        => StoredProcedureExtensions.ExecuteSPSingleAsync<T>(context, name, parameters);
    public static T? ExecuteSPSingle<T>(DbContext context, string name, DbParameter[] parameters)
        => StoredProcedureExtensions.ExecuteSPSingle<T>(context, name, parameters);
    public static Task<List<T>> ExecuteSPListAsync<T>(DbContext context, string name, DbParameter[] parameters)
        => StoredProcedureExtensions.ExecuteSPListAsync<T>(context, name, parameters);
    public static List<T> ExecuteSPList<T>(DbContext context, string name, DbParameter[] parameters)
        => StoredProcedureExtensions.ExecuteSPList<T>(context, name, parameters);
    public static List<T> ExecuteSPListNoParam<T>(DbContext context, string name)
        => StoredProcedureExtensions.ExecuteSPListNoParam<T>(context, name);
}
