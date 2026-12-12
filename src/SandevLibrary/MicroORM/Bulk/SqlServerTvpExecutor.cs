using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

using System.ComponentModel;

namespace SandevLibrary.MicroORM;

/// <summary>
/// Executes a SQL Server stored procedure with TVP parameters. A stored procedure should own the
/// update/merge semantics; this class deliberately does not generate unsafe dynamic MERGE SQL.
/// </summary>
[EditorBrowsable(EditorBrowsableState.Advanced)]
public sealed class SqlServerTvpExecutor
{
    public async Task<int> ExecuteAsync(
        SqlConnection connection,
        string storedProcedureName,
        IEnumerable<SqlParameter> parameters,
        SqlTransaction? transaction = null,
        int commandTimeout = 60,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(connection);
        ArgumentNullException.ThrowIfNull(parameters);

        if (string.IsNullOrWhiteSpace(storedProcedureName))
            throw new ArgumentException("Stored procedure name is required.", nameof(storedProcedureName));
        if (commandTimeout < 0)
            throw new ArgumentOutOfRangeException(nameof(commandTimeout));
        if (connection.State != ConnectionState.Open)
            throw new InvalidOperationException("SqlConnection must already be open.");

        await using var command = connection.CreateCommand();
        command.CommandText = storedProcedureName;
        command.CommandType = CommandType.StoredProcedure;
        command.CommandTimeout = commandTimeout;
        command.Transaction = transaction;

        foreach (SqlParameter parameter in parameters)
            command.Parameters.Add(parameter);

        return await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }
}
