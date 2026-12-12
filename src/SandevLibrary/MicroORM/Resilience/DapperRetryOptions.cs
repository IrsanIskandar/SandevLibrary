using System;

namespace SandevLibrary.MicroORM;

/// <summary>
/// Retry settings. Retries are disabled by default because retrying writes may duplicate side effects.
/// </summary>
public sealed class DapperRetryOptions
{
    public int MaxRetryAttempts { get; set; }
    public TimeSpan BaseDelay { get; set; } = TimeSpan.FromMilliseconds(200);
    public TimeSpan MaxDelay { get; set; } = TimeSpan.FromSeconds(5);
    public Func<Exception, bool>? ShouldRetry { get; set; }

    internal void Validate()
    {
        if (MaxRetryAttempts < 0)
            throw new ArgumentOutOfRangeException(nameof(MaxRetryAttempts));
        if (BaseDelay < TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(BaseDelay));
        if (MaxDelay < TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(MaxDelay));
    }
}
