using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using System.Diagnostics;

using System.ComponentModel;

namespace SandevLibrary.MicroORM;

/// <summary>
/// SQL Server-specific bulk copy operations. This feature is intentionally not advertised as provider-neutral.
/// </summary>
[EditorBrowsable(EditorBrowsableState.Advanced)]
public sealed class SqlServerBulkExecutor
{
    public async Task BulkInsertAsync(
        SqlConnection connection,
        DataTable data,
        SqlServerBulkOptions options,
        SqlTransaction? transaction = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(connection);
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(options);
        options.Validate();

        if (connection.State != ConnectionState.Open)
            throw new InvalidOperationException("SqlConnection must already be open.");

        var stopwatch = Stopwatch.StartNew();
        using Activity? activity = DapperDiagnostics.StartActivity("sqlserver-bulk-insert", "sqlserver");
        bool succeeded = false;

        try
        {
            using var bulkCopy = transaction is null
                ? new SqlBulkCopy(connection, options.CopyOptions, null)
                : new SqlBulkCopy(connection, options.CopyOptions, transaction);

            bulkCopy.DestinationTableName = options.DestinationTableName!;
            bulkCopy.BatchSize = options.BatchSize;
            bulkCopy.BulkCopyTimeout = options.BulkCopyTimeout;
            bulkCopy.EnableStreaming = options.EnableStreaming;

            foreach (DataColumn column in data.Columns)
                bulkCopy.ColumnMappings.Add(column.ColumnName, column.ColumnName);

            await bulkCopy.WriteToServerAsync(data, cancellationToken).ConfigureAwait(false);
            succeeded = true;
        }
        finally
        {
            stopwatch.Stop();
            activity?.SetStatus(succeeded ? ActivityStatusCode.Ok : ActivityStatusCode.Error);
            DapperDiagnostics.Record(new DapperDiagnosticEvent(
                "sqlserver-bulk-insert", "sqlserver", stopwatch.Elapsed, succeeded, RowsAffected: succeeded ? data.Rows.Count : null));
        }
    }
}
