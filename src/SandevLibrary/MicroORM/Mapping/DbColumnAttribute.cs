using System;

namespace SandevLibrary.MicroORM;

/// <summary>
/// Maps a model property to a database result column.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false, Inherited = true)]
public sealed class DbColumnAttribute : Attribute
{
    public DbColumnAttribute(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Column name cannot be empty.", nameof(name));

        Name = name;
    }

    public string Name { get; }
}
