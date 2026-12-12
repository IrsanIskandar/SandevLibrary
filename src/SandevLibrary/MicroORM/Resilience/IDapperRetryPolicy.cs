using System;
using System.Threading;
using System.Threading.Tasks;

namespace SandevLibrary.MicroORM;

public interface IDapperRetryPolicy
{
    Task<T> ExecuteAsync<T>(
        Func<CancellationToken, Task<T>> operation,
        CancellationToken cancellationToken = default);
}
