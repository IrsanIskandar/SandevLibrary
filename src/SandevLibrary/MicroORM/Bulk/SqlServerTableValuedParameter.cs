using Microsoft.Data.SqlClient;
using System;
using System.Data;

namespace SandevLibrary.MicroORM;

/// <summary>
/// Creates SQL Server table-valued parameters for stored procedures.
/// The matching user-defined table type must already exist in SQL Server.
/// </summary>
public static class SqlServerTableValuedParameter
{
    public static SqlParameter Create(
        string parameterName,
        string typeName,
        DataTable value)
    {
        if (string.IsNullOrWhiteSpace(parameterName))
            throw new ArgumentException("Parameter name is required.", nameof(parameterName));
        if (string.IsNullOrWhiteSpace(typeName))
            throw new ArgumentException("SQL Server table type name is required.", nameof(typeName));

        ArgumentNullException.ThrowIfNull(value);

        return new SqlParameter(parameterName, SqlDbType.Structured)
        {
            TypeName = typeName,
            Value = value
        };
    }
}
