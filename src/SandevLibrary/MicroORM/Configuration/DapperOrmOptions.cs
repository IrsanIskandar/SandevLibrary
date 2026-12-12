namespace SandevLibrary.MicroORM;

/// <summary>
/// Common options for the provider-independent MicroORM execution engine.
/// Provider-specific pooling settings belong in the provider connection string.
/// </summary>
public sealed class DapperOrmOptions
{
    /// <summary>
    /// Database connection string.
    /// </summary>
    public string ConnectionString { get; set; } = string.Empty;

    /// <summary>
    /// Default command timeout in seconds. Use zero for no timeout.
    /// </summary>
    public int DefaultCommandTimeout { get; set; } = 60;

    /// <summary>
    /// Reserved for optional diagnostic detail in later phases.
    /// SQL parameter values must never be logged by default.
    /// </summary>
    public bool EnableDetailedErrors { get; set; }
}
