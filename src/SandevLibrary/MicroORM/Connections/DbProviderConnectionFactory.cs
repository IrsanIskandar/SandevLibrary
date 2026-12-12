using System;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;

using System.ComponentModel;

namespace SandevLibrary.MicroORM;

/// <summary>
/// Generic connection factory backed by a registered ADO.NET provider factory.
/// </summary>
[EditorBrowsable(EditorBrowsableState.Advanced)]
public class DbProviderConnectionFactory : IDbConnectionFactory
{
    private readonly DbProviderFactory _providerFactory;
    private readonly string _connectionString;

    public DbProviderConnectionFactory(
        DbProviderFactory providerFactory,
        string connectionString)
    {
        _providerFactory = providerFactory
            ?? throw new ArgumentNullException(nameof(providerFactory));

        if (string.IsNullOrWhiteSpace(connectionString))
            throw new ArgumentException(
                "Connection string cannot be null or empty.",
                nameof(connectionString));

        _connectionString = connectionString;
    }

    public DbConnection CreateConnection()
    {
        DbConnection connection = _providerFactory.CreateConnection()
            ?? throw new InvalidOperationException(
                $"Provider '{_providerFactory.GetType().FullName}' did not create a connection.");

        connection.ConnectionString = _connectionString;
        return connection;
    }

    public async Task<DbConnection> CreateOpenConnectionAsync(
        CancellationToken cancellationToken = default)
    {
        DbConnection connection = CreateConnection();

        try
        {
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            return connection;
        }
        catch
        {
            await connection.DisposeAsync().ConfigureAwait(false);
            throw;
        }
    }
}
