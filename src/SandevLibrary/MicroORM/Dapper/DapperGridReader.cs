using Dapper;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Threading.Tasks;

namespace SandevLibrary.MicroORM;

/// <summary>
/// Owns a Dapper GridReader and, when applicable, the connection created for it.
/// Dispose this object after consuming the required result sets.
/// </summary>
public sealed class DapperGridReader : IDisposable, IAsyncDisposable
{
    private readonly SqlMapper.GridReader _gridReader;
    private readonly DbConnection? _ownedConnection;
    private int _disposed;

    internal DapperGridReader(
        SqlMapper.GridReader gridReader,
        DbConnection? ownedConnection)
    {
        _gridReader = gridReader ?? throw new ArgumentNullException(nameof(gridReader));
        _ownedConnection = ownedConnection;
    }

    public bool IsConsumed => _gridReader.IsConsumed;

    public IEnumerable<T> Read<T>(bool buffered = true)
    {
        ThrowIfDisposed();
        return _gridReader.Read<T>(buffered);
    }

    public Task<IEnumerable<T>> ReadAsync<T>(bool buffered = true)
    {
        ThrowIfDisposed();
        return _gridReader.ReadAsync<T>(buffered);
    }

    public T ReadFirst<T>()
    {
        ThrowIfDisposed();
        return _gridReader.ReadFirst<T>();
    }

    public T? ReadFirstOrDefault<T>()
    {
        ThrowIfDisposed();
        return _gridReader.ReadFirstOrDefault<T>();
    }

    public T ReadSingle<T>()
    {
        ThrowIfDisposed();
        return _gridReader.ReadSingle<T>();
    }

    public T? ReadSingleOrDefault<T>()
    {
        ThrowIfDisposed();
        return _gridReader.ReadSingleOrDefault<T>();
    }

    public void Dispose()
    {
        if (System.Threading.Interlocked.Exchange(ref _disposed, 1) == 1)
            return;

        try { _gridReader.Dispose(); }
        finally { _ownedConnection?.Dispose(); }
    }

    public async ValueTask DisposeAsync()
    {
        if (System.Threading.Interlocked.Exchange(ref _disposed, 1) == 1)
            return;

        try { await _gridReader.DisposeAsync().ConfigureAwait(false); }
        finally
        {
            if (_ownedConnection is not null)
                await _ownedConnection.DisposeAsync().ConfigureAwait(false);
        }
    }

    private void ThrowIfDisposed()
    {
        if (System.Threading.Volatile.Read(ref _disposed) == 1)
            throw new ObjectDisposedException(nameof(DapperGridReader));
    }
}
