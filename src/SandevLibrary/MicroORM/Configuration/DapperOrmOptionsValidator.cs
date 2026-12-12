using System;

namespace SandevLibrary.MicroORM;

internal static class DapperOrmOptionsValidator
{
    public static void Validate(DapperOrmOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        if (string.IsNullOrWhiteSpace(options.ConnectionString))
            throw new ArgumentException(
                "A database connection string must be provided.",
                nameof(options));

        if (options.DefaultCommandTimeout < 0)
            throw new ArgumentOutOfRangeException(
                nameof(options.DefaultCommandTimeout),
                "Command timeout cannot be negative.");
    }
}
