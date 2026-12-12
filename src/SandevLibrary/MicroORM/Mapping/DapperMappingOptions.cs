namespace SandevLibrary.MicroORM;

/// <summary>
/// Controls SandevLibrary's attribute-aware Dapper type mapping.
/// </summary>
public sealed class DapperMappingOptions
{
    /// <summary>
    /// Match database column names without case sensitivity. Default: true.
    /// </summary>
    public bool CaseInsensitive { get; set; } = true;

    /// <summary>
    /// Match snake_case columns to PascalCase model properties. Default: true.
    /// </summary>
    public bool MatchNamesWithUnderscores { get; set; } = true;

    /// <summary>
    /// Honor DbColumnAttribute and DbIgnoreAttribute. Default: true.
    /// </summary>
    public bool UseAttributes { get; set; } = true;
}
