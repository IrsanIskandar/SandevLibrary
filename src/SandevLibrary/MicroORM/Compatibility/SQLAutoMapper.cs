using Dapper;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;

namespace SandevLibrary.MicroORM;

/// <summary>
/// Legacy DbDataReader mapping helpers retained for compatibility.
/// Dapper's cached row parser is used internally to support registered type maps,
/// constructor mapping and immutable models.
/// </summary>
public static class SQLAutoMapper
{
    public static async Task<T> ToSingleAsync<T>(
        this DbDataReader dataReader,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dataReader);

        if (!await dataReader.ReadAsync(cancellationToken).ConfigureAwait(false))
            return default!;

        var parser = SqlMapper.GetRowParser<T>(dataReader);
        return parser(dataReader);
    }

    public static T ToSingle<T>(this DbDataReader dataReader)
    {
        ArgumentNullException.ThrowIfNull(dataReader);

        if (!dataReader.Read())
            return default!;

        var parser = SqlMapper.GetRowParser<T>(dataReader);
        return parser(dataReader);
    }

    public static async Task<List<T>> ToListAsync<T>(
        this DbDataReader dataReader,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dataReader);

        var result = new List<T>();
        var parser = SqlMapper.GetRowParser<T>(dataReader);

        while (await dataReader.ReadAsync(cancellationToken).ConfigureAwait(false))
            result.Add(parser(dataReader));

        return result;
    }

    public static List<T> ToList<T>(this DbDataReader dataReader)
    {
        ArgumentNullException.ThrowIfNull(dataReader);

        var result = new List<T>();
        var parser = SqlMapper.GetRowParser<T>(dataReader);

        while (dataReader.Read())
            result.Add(parser(dataReader));

        return result;
    }
}
