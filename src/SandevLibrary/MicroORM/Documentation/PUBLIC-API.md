# SandevLibrary MicroORM — Public API Guide

This guide describes the intended entry points for application developers. The library keeps
legacy compatibility APIs available while directing new code to the interface-first API.

## 1. Choose the normal entry point

Register one provider at application startup:

```csharp
builder.Services.AddSandevSqlServerMicroOrm(options =>
{
    options.ConnectionString =
        builder.Configuration.GetConnectionString("DefaultConnection")!;
    options.DefaultCommandTimeout = 60;
});
```

For PostgreSQL, register the Npgsql provider factory:

```csharp
builder.Services.AddSandevPostgreSqlMicroOrm(
    options =>
    {
        options.ConnectionString =
            builder.Configuration.GetConnectionString("DefaultConnection")!;
        options.DefaultCommandTimeout = 60;
    },
    Npgsql.NpgsqlFactory.Instance);
```

Inject `IDapperExecutor` into repositories:

```csharp
public sealed class PatientRepository
{
    private readonly IDapperExecutor _db;

    public PatientRepository(IDapperExecutor db) => _db = db;

    public Task<List<PatientDto>> GetPatientsAsync(CancellationToken cancellationToken)
        => _db.QueryListAsync<PatientDto>(
            "SELECT PatientId, PatientName FROM dbo.MstPatient",
            cancellationToken: cancellationToken);
}
```

`IDapperExecutor` is the normal query/command API. It supports text commands, stored-procedure
commands, asynchronous operations, cancellation, optional timeouts, transactions and streaming.

## 2. Transactions

Inject `IDapperTransactionManager`. A transaction is represented by `IDapperTransaction`:

```csharp
await using IDapperTransaction transaction =
    await transactionManager.BeginTransactionAsync(
        cancellationToken: cancellationToken);

try
{
    await db.ExecuteAsync(
        "UPDATE dbo.MstPatient SET PatientName = @Name WHERE PatientId = @Id",
        new { Id = patientId, Name = patientName },
        transaction: transaction,
        cancellationToken: cancellationToken);

    await transaction.CommitAsync(cancellationToken);
}
catch
{
    await transaction.RollbackAsync(CancellationToken.None);
    throw;
}
```

Disposing an unfinished transaction rolls it back. Do not share one transaction concurrently
between unrelated operations unless the provider and application flow explicitly serialize them.

## 3. Stored procedures

For EF Core `DbContext` applications, use the `StoredProcedureExtensions` extension methods:

```csharp
List<PatientDto> patients =
    await dbContext.ExecuteSPListAsync<PatientDto>(
        "dbo.spGetPatients",
        parameters: sqlParameters,
        cancellationToken: cancellationToken);
```

Other common methods include `ExecuteSPVoidAsync`, `ExecuteSPSingleAsync`,
`ExecuteScalarSPAsync<T>` and their synchronous counterparts. Output parameters are copied
back to the supplied ADO.NET parameter objects by the extension implementation.

For provider-neutral Dapper execution without `DbContext`, use `IDapperExecutor` with
`CommandType.StoredProcedure`.

## 4. Mapping

Register attribute-aware mappings once during application startup:

```csharp
DapperTypeMapRegistry.Register<PatientDto>();
```

Use `[DbColumn("ColumnName")]` to map a property and `[DbIgnore]` to exclude a property.
`DapperTypeHandlerRegistry.Register<T>()` is available for custom Dapper type handlers.
Dapper type maps and type handlers are process-wide; configure them once during startup.

## 5. SQL Server-specific bulk operations

Bulk copy and TVP APIs are SQL Server-specific; they are not provider-neutral.
Use `SqlServerBulkExecutor`, `SqlServerBulkOptions`, `SqlServerTvpExecutor` and
`SqlServerTableValuedParameter` only when the application targets SQL Server.

## 6. Diagnostics and retry

`DapperDiagnostics.EventHandler` can forward structured `DapperDiagnosticEvent` values to
Serilog or another logging system. SQL text and parameter values should not be logged by
default. Diagnostic callbacks must not throw into database operations.

`IDapperRetryPolicy` is opt-in. Apply retries only to operations known to be idempotent or
protected by an idempotency key. Do not automatically retry billing, inventory movement,
payment, or other write operations without an idempotency design.

## 7. Legacy compatibility

The following types remain for existing applications:

- `DapperConfigOrm`
- `IDapperTaskAction`
- `SQLAutoMapper`
- `StoredProcedureExecutorMicrosoftDataSqlClient`
- `StoredProcedureExecutorSystemDataSqlClient`

Keep these APIs while existing EMR applications depend on them. New application code should
prefer `IDapperExecutor`, `IDapperTransactionManager`, and `StoredProcedureExtensions`.
Do not remove or rename compatibility members in a patch/minor release. Plan removal only
for a major release after usage has been audited.

## 8. Public vs implementation types

Normal application code should start with:

- `IDapperExecutor`
- `IDapperTransactionManager` / `IDapperTransaction`
- `DapperOrmOptions`
- `DapperTypeMapRegistry` / `DapperTypeHandlerRegistry`
- `StoredProcedureExtensions`
- `DapperDiagnostics.EventHandler`
- SQL Server bulk APIs when needed

Connection factories and low-level converters are advanced extension points.
Executor, transaction-manager, validation, parameter-mapping and retry-policy implementation
classes are internal implementation details and are registered through dependency injection.
