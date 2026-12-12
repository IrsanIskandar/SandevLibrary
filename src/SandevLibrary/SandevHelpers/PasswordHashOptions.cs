using System;

namespace SandevLibrary.SandevHelpers;

public sealed class PasswordHashOptions
{
    /// <summary>
    /// Argon2 memory cost in KiB.
    /// Default: 65536 KiB (64 MiB).
    /// </summary>
    public int MemorySize { get; init; } = 65536;

    /// <summary>
    /// Number of Argon2 iterations.
    /// </summary>
    public int Iterations { get; init; } = 3;

    /// <summary>
    /// Argon2 parallelism degree.
    /// </summary>
    public int DegreeOfParallelism { get; init; } = 4;

    /// <summary>
    /// Random salt size in bytes.
    /// </summary>
    public int SaltSize { get; init; } = 16;

    /// <summary>
    /// Derived hash size in bytes.
    /// </summary>
    public int HashSize { get; init; } = 32;

    internal void Validate()
    {
        if (MemorySize < 19456 || MemorySize > 1048576)
            throw new ArgumentOutOfRangeException(nameof(MemorySize));

        if (Iterations < 2 || Iterations > 10)
            throw new ArgumentOutOfRangeException(nameof(Iterations));

        if (DegreeOfParallelism < 1 || DegreeOfParallelism > 16)
            throw new ArgumentOutOfRangeException(nameof(DegreeOfParallelism));

        if (SaltSize < 16 || SaltSize > 64)
            throw new ArgumentOutOfRangeException(nameof(SaltSize));

        if (HashSize < 32 || HashSize > 128)
            throw new ArgumentOutOfRangeException(nameof(HashSize));
    }
}
