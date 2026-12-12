using Dapper;
using System;
using System.Data.Common;

using System.ComponentModel;

namespace SandevLibrary.MicroORM;

/// <summary>
/// Compatibility helper for converting ADO.NET parameters to Dapper parameters.
/// Use StoredProcedureParameterSet internally when output values must be copied back.
/// </summary>
[EditorBrowsable(EditorBrowsableState.Advanced)]
internal static class StoredProcedureParameterMapper
{
    public static DynamicParameters ToDynamicParameters(DbParameter[]? parameters)
    {
        var set = new StoredProcedureParameterSet(parameters);
        return set.DynamicParameters;
    }

    internal static string Normalize(string? name)
        => (name ?? string.Empty).TrimStart('@', ':', '?');
}
