using System;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace SandevLibrary.MicroORM;

/// <summary>
/// Creates transaction scopes using the configured connection factory.
/// The manager is stateless and can be registered as a singleton.
/// </summary>
internal sealed class DapperTransactionManager : IDapperTransactionManager
{
    private readonly IDbConnectionFactory _connectionFactory;

    public DapperTransactionManager(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory
            ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    public async Task<IDapperTransaction> BeginTransactionAsync(
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted,
        CancellationToken cancellationToken = default)
    {
        var connection = await _connectionFactory
            .CreateOpenConnectionAsync(cancellationToken)
            .ConfigureAwait(false);

        try
        {
            var transaction = await connection
                .BeginTransactionAsync(isolationLevel, cancellationToken)
                .ConfigureAwait(false);

            return new DapperTransaction(connection, transaction);
        }
        catch
        {
            await connection.DisposeAsync().ConfigureAwait(false);
            throw;
        }
    }

    public IDapperTransaction BeginTransaction(
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted)
    {
        var connection = _connectionFactory.CreateConnection();

        try
        {
            connection.Open();
            var transaction = connection.BeginTransaction(isolationLevel);
            return new DapperTransaction(connection, transaction);
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }
}
