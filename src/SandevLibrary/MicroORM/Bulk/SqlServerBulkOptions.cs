using Microsoft.Data.SqlClient;
using System;

namespace SandevLibrary.MicroORM;

/// <summary>
/// Configuration for SQL Server SqlBulkCopy.
/// </summary>
public sealed class SqlServerBulkOptions
{
    public SqlBulkCopyOptions CopyOptions { get; set; } = SqlBulkCopyOptions.Default;
    public int BatchSize { get; set; } = 5_000;
    public int BulkCopyTimeout { get; set; } = 120;
    public bool EnableStreaming { get; set; } = true;
    public string? DestinationTableName { get; set; }

    internal void Validate()
    {
        if (BatchSize < 0)
            throw new ArgumentOutOfRangeException(nameof(BatchSize));
        if (BulkCopyTimeout < 0)
            throw new ArgumentOutOfRangeException(nameof(BulkCopyTimeout));
        if (string.IsNullOrWhiteSpace(DestinationTableName))
            throw new ArgumentException("DestinationTableName is required.");
    }
}
