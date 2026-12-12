using System;
using Microsoft.Data.SqlClient;

using System.ComponentModel;

namespace SandevLibrary.MicroORM;

/// <summary>
/// SQL Server connection factory.
/// </summary>
[EditorBrowsable(EditorBrowsableState.Advanced)]
public sealed class SqlServerConnectionFactory : DbProviderConnectionFactory
{
    public SqlServerConnectionFactory(string connectionString)
        : base(SqlClientFactory.Instance, connectionString)
    {
    }
}
