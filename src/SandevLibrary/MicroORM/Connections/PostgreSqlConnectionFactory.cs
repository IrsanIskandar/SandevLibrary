using System;
using System.Data.Common;

using System.ComponentModel;

namespace SandevLibrary.MicroORM;

/// <summary>
/// PostgreSQL connection factory.
/// Pass NpgsqlFactory.Instance from an application that references Npgsql.
/// SandevLibrary does not need to take a compile-time dependency on Npgsql.
/// </summary>
[EditorBrowsable(EditorBrowsableState.Advanced)]
public sealed class PostgreSqlConnectionFactory : DbProviderConnectionFactory
{
    public PostgreSqlConnectionFactory(
        DbProviderFactory providerFactory,
        string connectionString)
        : base(providerFactory, connectionString)
    {
        ArgumentNullException.ThrowIfNull(providerFactory);
    }
}
