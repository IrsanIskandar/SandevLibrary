using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;

namespace SandevLibrary.MicroORM;

/// <summary>
/// Adapts an EF Core transaction so DapperExecutor can participate in the same
/// DbConnection and DbTransaction. The DbContext remains the connection owner.
/// </summary>
internal sealed class EfCoreDapperTransactionAdapter : IDapperTransaction
{
    private readonly IDbContextTransaction _efTransaction;
    private readonly bool _ownsEfTransaction;
    private int _completed;
    private int _disposed;

    internal EfCoreDapperTransactionAdapter(
        DbConnection connection,
        IDbContextTransaction efTransaction,
        bool ownsEfTransaction)
    {
        Connection = connection ?? throw new ArgumentNullException(nameof(connection));
        _efTransaction = efTransaction ?? throw new ArgumentNullException(nameof(efTransaction));
        _ownsEfTransaction = ownsEfTransaction;

        DbTransaction = efTransaction.GetDbTransaction();

        if (!ReferenceEquals(DbTransaction.Connection, Connection))
            throw new InvalidOperationException(
                "The EF Core transaction is not associated with the DbContext connection.");
    }

    public DbConnection Connection { get; }

    public DbTransaction DbTransaction { get; }

    public bool IsCompleted => System.Threading.Volatile.Read(ref _completed) == 1 || System.Threading.Volatile.Read(ref _disposed) == 1;

    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        EnsureActive();
        await _efTransaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        System.Threading.Interlocked.Exchange(ref _completed, 1);
    }

    public async Task RollbackAsync(CancellationToken cancellationToken = default)
    {
        EnsureActive();
        await _efTransaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
        System.Threading.Interlocked.Exchange(ref _completed, 1);
    }

    public void Commit()
    {
        EnsureActive();
        _efTransaction.Commit();
        System.Threading.Interlocked.Exchange(ref _completed, 1);
    }

    public void Rollback()
    {
        EnsureActive();
        _efTransaction.Rollback();
        System.Threading.Interlocked.Exchange(ref _completed, 1);
    }

    public void Dispose()
    {
        if (System.Threading.Interlocked.Exchange(ref _disposed, 1) == 1)
            return;

        if (_ownsEfTransaction)
            _efTransaction.Dispose();
    }

    public async ValueTask DisposeAsync()
    {
        if (System.Threading.Interlocked.Exchange(ref _disposed, 1) == 1)
            return;

        if (_ownsEfTransaction)
            await _efTransaction.DisposeAsync().ConfigureAwait(false);
    }

    private void EnsureActive()
    {
        if (System.Threading.Volatile.Read(ref _disposed) == 1)
            throw new ObjectDisposedException(nameof(EfCoreDapperTransactionAdapter));

        if (IsCompleted)
            throw new InvalidOperationException("The transaction has already completed.");

        if (Connection.State != System.Data.ConnectionState.Open)
            throw new InvalidOperationException("The EF Core transaction connection is not open.");
    }
}

public static class DapperEfCoreTransactionExtensions
{
    /// <summary>
    /// Creates an adapter over an already-started EF Core transaction.
    /// Dapper and EF Core will then execute against the same connection and transaction.
    /// </summary>
    public static IDapperTransaction AsDapperTransaction(
        this IDbContextTransaction efTransaction,
        DbContext context,
        bool ownsEfTransaction = false)
    {
        ArgumentNullException.ThrowIfNull(efTransaction);
        ArgumentNullException.ThrowIfNull(context);

        return new EfCoreDapperTransactionAdapter(
            context.Database.GetDbConnection(),
            efTransaction,
            ownsEfTransaction);
    }
}
