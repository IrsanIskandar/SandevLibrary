using System;

namespace SandevLibrary.MicroORM;

/// <summary>
/// Excludes a model property from Dapper result mapping.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
public sealed class DbIgnoreAttribute : Attribute
{
}
