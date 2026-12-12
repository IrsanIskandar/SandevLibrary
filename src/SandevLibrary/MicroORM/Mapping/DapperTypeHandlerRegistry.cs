using Dapper;
using System;

namespace SandevLibrary.MicroORM;

/// <summary>
/// Registers Dapper type handlers for custom database/CLR type conversions.
/// Registration is process-wide and should happen once during application startup.
/// </summary>
public static class DapperTypeHandlerRegistry
{
    public static void Register<T>(SqlMapper.TypeHandler<T> handler)
    {
        ArgumentNullException.ThrowIfNull(handler);
        SqlMapper.AddTypeHandler(handler);
    }
}
