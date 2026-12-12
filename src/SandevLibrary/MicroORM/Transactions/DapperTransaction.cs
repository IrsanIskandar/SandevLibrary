using System;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;

namespace SandevLibrary.MicroORM;

/// <summary>
/// Owns a database connection and transaction for an explicit unit of work.
/// Dispose without committing to roll back an unfinished transaction.
/// </summary>
internal sealed class DapperTransaction : IDapperTransaction
{
    private readonly DbConnection _connection;
    private readonly DbTransaction _transaction;
    private int _completed;
    private int _disposed;

    internal DapperTransaction(DbConnection connection, DbTransaction transaction)
    {
        _connection = connection ?? throw new ArgumentNullException(nameof(connection));
        _transaction = transaction ?? throw new ArgumentNullException(nameof(transaction));
    }

    public DbConnection Connection => _connection;

    public DbTransaction DbTransaction => _transaction;

    public bool IsCompleted => Volatile.Read(ref _completed) == 1;

    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        EnsureActive();
        await _transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        Interlocked.Exchange(ref _completed, 1);
    }

    public async Task RollbackAsync(CancellationToken cancellationToken = default)
    {
        EnsureActive();
        await _transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
        Interlocked.Exchange(ref _completed, 1);
    }

    public void Commit()
    {
        EnsureActive();
        _transaction.Commit();
        Interlocked.Exchange(ref _completed, 1);
    }

    public void Rollback()
    {
        EnsureActive();
        _transaction.Rollback();
        Interlocked.Exchange(ref _completed, 1);
    }

    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) == 1)
            return;

        try
        {
            if (!IsCompleted)
            {
                try { _transaction.Rollback(); }
                catch { /* Preserve disposal and original operation behavior. */ }
            }
        }
        finally
        {
            _transaction.Dispose();
            _connection.Dispose();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (Interlocked.Exchange(ref _disposed, 1) == 1)
            return;

        try
        {
            if (!IsCompleted)
            {
                try { await _transaction.RollbackAsync(CancellationToken.None).ConfigureAwait(false); }
                catch { /* Preserve disposal and original operation behavior. */ }
            }
        }
        finally
        {
            await _transaction.DisposeAsync().ConfigureAwait(false);
            await _connection.DisposeAsync().ConfigureAwait(false);
        }
    }

    private void EnsureActive()
    {
        if (Volatile.Read(ref _disposed) == 1)
            throw new ObjectDisposedException(nameof(DapperTransaction));

        if (IsCompleted)
            throw new InvalidOperationException("The transaction has already been committed or rolled back.");

        if (_connection.State != System.Data.ConnectionState.Open)
            throw new InvalidOperationException("The transaction connection is not open.");
    }
}
