using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace SandevLibrary.MicroORM;

/// <summary>
/// Provider-independent Dapper execution contract.
/// An optional IDapperTransaction allows repositories to participate in a shared transaction.
/// </summary>
public interface IDapperExecutor
{
    Task<IEnumerable<T>> QueryAsync<T>(
        string commandText,
        object? parameters = null,
        CommandType commandType = CommandType.Text,
        int? commandTimeout = null,
        bool useTransaction = false,
        CancellationToken cancellationToken = default,
        IDapperTransaction? transaction = null);

    IEnumerable<T> Query<T>(
        string commandText,
        object? parameters = null,
        CommandType commandType = CommandType.Text,
        int? commandTimeout = null,
        bool useTransaction = false,
        IDapperTransaction? transaction = null);

    Task<List<T>> QueryListAsync<T>(
        string commandText,
        object? parameters = null,
        CommandType commandType = CommandType.Text,
        int? commandTimeout = null,
        bool useTransaction = false,
        CancellationToken cancellationToken = default,
        IDapperTransaction? transaction = null);

    List<T> QueryList<T>(
        string commandText,
        object? parameters = null,
        CommandType commandType = CommandType.Text,
        int? commandTimeout = null,
        bool useTransaction = false,
        IDapperTransaction? transaction = null);

    Task<T?> QueryFirstAsync<T>(
        string commandText,
        object? parameters = null,
        CommandType commandType = CommandType.Text,
        int? commandTimeout = null,
        bool useTransaction = false,
        CancellationToken cancellationToken = default,
        IDapperTransaction? transaction = null);

    T? QueryFirst<T>(
        string commandText,
        object? parameters = null,
        CommandType commandType = CommandType.Text,
        int? commandTimeout = null,
        bool useTransaction = false,
        IDapperTransaction? transaction = null);

    Task<T?> QueryFirstOrDefaultAsync<T>(
        string commandText,
        object? parameters = null,
        CommandType commandType = CommandType.Text,
        int? commandTimeout = null,
        bool useTransaction = false,
        CancellationToken cancellationToken = default,
        IDapperTransaction? transaction = null);

    T? QueryFirstOrDefault<T>(
        string commandText,
        object? parameters = null,
        CommandType commandType = CommandType.Text,
        int? commandTimeout = null,
        bool useTransaction = false,
        IDapperTransaction? transaction = null);

    Task<T> QuerySingleAsync<T>(
        string commandText,
        object? parameters = null,
        CommandType commandType = CommandType.Text,
        int? commandTimeout = null,
        bool useTransaction = false,
        CancellationToken cancellationToken = default,
        IDapperTransaction? transaction = null);

    T QuerySingle<T>(
        string commandText,
        object? parameters = null,
        CommandType commandType = CommandType.Text,
        int? commandTimeout = null,
        bool useTransaction = false,
        IDapperTransaction? transaction = null);

    Task<T?> QuerySingleOrDefaultAsync<T>(
        string commandText,
        object? parameters = null,
        CommandType commandType = CommandType.Text,
        int? commandTimeout = null,
        bool useTransaction = false,
        CancellationToken cancellationToken = default,
        IDapperTransaction? transaction = null);

    T? QuerySingleOrDefault<T>(
        string commandText,
        object? parameters = null,
        CommandType commandType = CommandType.Text,
        int? commandTimeout = null,
        bool useTransaction = false,
        IDapperTransaction? transaction = null);

    Task<int> ExecuteAsync(
        string commandText,
        object? parameters = null,
        CommandType commandType = CommandType.Text,
        int? commandTimeout = null,
        bool useTransaction = false,
        CancellationToken cancellationToken = default,
        IDapperTransaction? transaction = null);

    int Execute(
        string commandText,
        object? parameters = null,
        CommandType commandType = CommandType.Text,
        int? commandTimeout = null,
        bool useTransaction = false,
        IDapperTransaction? transaction = null);

    Task<T?> ExecuteScalarAsync<T>(
        string commandText,
        object? parameters = null,
        CommandType commandType = CommandType.Text,
        int? commandTimeout = null,
        bool useTransaction = false,
        CancellationToken cancellationToken = default,
        IDapperTransaction? transaction = null);

    T? ExecuteScalar<T>(
        string commandText,
        object? parameters = null,
        CommandType commandType = CommandType.Text,
        int? commandTimeout = null,
        bool useTransaction = false,
        IDapperTransaction? transaction = null);

    Task<DapperGridReader> QueryMultipleAsync(
        string commandText,
        object? parameters = null,
        CommandType commandType = CommandType.Text,
        int? commandTimeout = null,
        CancellationToken cancellationToken = default,
        IDapperTransaction? transaction = null);

    DapperGridReader QueryMultiple(
        string commandText,
        object? parameters = null,
        CommandType commandType = CommandType.Text,
        int? commandTimeout = null,
        IDapperTransaction? transaction = null);

    IAsyncEnumerable<T> StreamAsync<T>(
        string commandText,
        object? parameters = null,
        CommandType commandType = CommandType.Text,
        int? commandTimeout = null,
        CancellationToken cancellationToken = default,
        IDapperTransaction? transaction = null);
}
