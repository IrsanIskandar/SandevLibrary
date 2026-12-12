using Dapper;
using System;
using System.Data;
using System.Data.Common;

namespace SandevLibrary.MicroORM;

internal sealed class StoredProcedureParameterSet
{
    private readonly DbParameter[] _original;

    public StoredProcedureParameterSet(DbParameter[]? parameters)
    {
        _original = parameters ?? Array.Empty<DbParameter>();
        DynamicParameters = new DynamicParameters();

        foreach (DbParameter parameter in _original)
        {
            if (parameter is null)
                continue;

            string name = StoredProcedureParameterMapper.Normalize(parameter.ParameterName);
            DynamicParameters.Add(
                name,
                parameter.Value is DBNull ? null : parameter.Value,
                parameter.DbType,
                parameter.Direction,
                parameter.Size,
                parameter.Precision,
                parameter.Scale);
        }
    }

    public DynamicParameters DynamicParameters { get; }

    public void CopyOutputValues()
    {
        foreach (DbParameter parameter in _original)
        {
            if (parameter is null || parameter.Direction == ParameterDirection.Input)
                continue;

            string name = StoredProcedureParameterMapper.Normalize(parameter.ParameterName);
            parameter.Value = DynamicParameters.Get<object?>(name) ?? DBNull.Value;
        }
    }
}
