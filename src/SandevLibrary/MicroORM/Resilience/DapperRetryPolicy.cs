using System;
using System.Threading;
using System.Threading.Tasks;

namespace SandevLibrary.MicroORM;

/// <summary>
/// Explicit retry wrapper. No retry occurs unless configured and the exception predicate approves it.
/// Use only for operations known to be idempotent or protected by an idempotency key.
/// </summary>
internal sealed class DapperRetryPolicy : IDapperRetryPolicy
{
    private readonly DapperRetryOptions _options;

    public DapperRetryPolicy(DapperRetryOptions options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
        _options.Validate();
    }

    public async Task<T> ExecuteAsync<T>(
        Func<CancellationToken, Task<T>> operation,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(operation);

        for (int attempt = 0; ; attempt++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                return await operation(cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex) when (
                attempt < _options.MaxRetryAttempts &&
                _options.ShouldRetry?.Invoke(ex) == true &&
                !cancellationToken.IsCancellationRequested)
            {
                double multiplier = Math.Pow(2, attempt);
                TimeSpan delay = TimeSpan.FromMilliseconds(
                    Math.Min(_options.BaseDelay.TotalMilliseconds * multiplier,
                             _options.MaxDelay.TotalMilliseconds));

                await Task.Delay(delay, cancellationToken).ConfigureAwait(false);
            }
        }
    }
}
