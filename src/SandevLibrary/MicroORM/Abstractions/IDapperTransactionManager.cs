using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace SandevLibrary.MicroORM;

/// <summary>
/// Creates explicit transactions that can be shared by multiple repositories.
/// </summary>
public interface IDapperTransactionManager
{
    Task<IDapperTransaction> BeginTransactionAsync(
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted,
        CancellationToken cancellationToken = default);

    IDapperTransaction BeginTransaction(
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted);
}
