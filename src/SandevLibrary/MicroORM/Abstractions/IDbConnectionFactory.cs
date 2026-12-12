using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;

namespace SandevLibrary.MicroORM;

/// <summary>
/// Creates database connections. Each call returns a new connection instance.
/// The caller owns and must dispose the returned connection.
/// </summary>
public interface IDbConnectionFactory
{
    /// <summary>
    /// Creates a new, unopened database connection.
    /// </summary>
    DbConnection CreateConnection();

    /// <summary>
    /// Creates and opens a new database connection asynchronously.
    /// The caller owns and must dispose the returned connection.
    /// </summary>
    Task<DbConnection> CreateOpenConnectionAsync(
        CancellationToken cancellationToken = default);
}
