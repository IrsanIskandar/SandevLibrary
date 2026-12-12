using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace SandevLibrary.MicroORM;

/// <summary>
/// Legacy Dapper contract retained for backward compatibility.
/// New code should prefer <see cref="IDapperExecutor"/>.
/// </summary>
public interface IDapperTaskAction
{
    Task<IEnumerable<TEntity>> ExecuteEnumerableAsync<TEntity>(
        string spName, object? param = null,
        CommandType commandType = CommandType.Text,
        bool sqlTransaction = false, int commandTimeout = 60);

    IEnumerable<TEntity> ExecuteEnumerable<TEntity>(
        string spName, object? param = null,
        CommandType commandType = CommandType.Text,
        bool sqlTransaction = false, int commandTimeout = 60);

    Task<List<TEntity>> ExecuteListAsync<TEntity>(
        string spName, object? param = null,
        CommandType commandType = CommandType.Text,
        bool sqlTransaction = false, int commandTimeout = 60);

    List<TEntity> ExecuteList<TEntity>(
        string spName, object? param = null,
        CommandType commandType = CommandType.Text,
        bool sqlTransaction = false, int commandTimeout = 60);

    Task<TEntity> ExecuteSingleAsync<TEntity>(
        string spName, object? param = null,
        CommandType commandType = CommandType.Text,
        bool sqlTransaction = false, int commandTimeout = 60);

    TEntity ExecuteSingle<TEntity>(
        string spName, object? param = null,
        CommandType commandType = CommandType.Text,
        bool sqlTransaction = false, int commandTimeout = 60);

    Task<bool> ExecuteBooleanReturnAsync(
        string spName, object? param = null,
        CommandType commandType = CommandType.Text,
        bool sqlTransaction = false, int commandTimeout = 60);

    bool ExecuteBooleanReturn(
        string spName, object? param = null,
        CommandType commandType = CommandType.Text,
        bool sqlTransaction = false, int commandTimeout = 60);
}
