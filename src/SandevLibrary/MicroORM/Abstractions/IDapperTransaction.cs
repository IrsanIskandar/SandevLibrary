using System;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;

namespace SandevLibrary.MicroORM;

/// <summary>
/// Represents an explicitly managed database transaction.
/// The transaction owns its connection until it is disposed.
/// A transaction must not be used concurrently by multiple commands.
/// </summary>
public interface IDapperTransaction : IDisposable, IAsyncDisposable
{
    DbConnection Connection { get; }

    DbTransaction DbTransaction { get; }

    bool IsCompleted { get; }

    Task CommitAsync(CancellationToken cancellationToken = default);

    Task RollbackAsync(CancellationToken cancellationToken = default);

    void Commit();

    void Rollback();
}
