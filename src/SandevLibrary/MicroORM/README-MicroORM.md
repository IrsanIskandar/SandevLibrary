# SandevLibrary MicroORM

Provider-aware Dapper infrastructure for .NET applications, with SQL Server and PostgreSQL
connection support, transaction abstractions, stored-procedure helpers, mapping, SQL Server
bulk operations, diagnostics and opt-in retry policies.

## Quick start

```csharp
builder.Services.AddSandevSqlServerMicroOrm(options =>
{
    options.ConnectionString =
        builder.Configuration.GetConnectionString("DefaultConnection")!;
    options.DefaultCommandTimeout = 60;
});
```

Inject `IDapperExecutor` into repositories and use parameterized commands:

```csharp
var patients = await db.QueryListAsync<PatientDto>(
    "SELECT PatientId, PatientName FROM dbo.MstPatient WHERE IsActive = @IsActive",
    new { IsActive = true },
    cancellationToken: cancellationToken);
```

## Documentation

- [Public API Guide](Documentation/PUBLIC-API.md)
- [Legacy Migration Guide](Documentation/LEGACY-MIGRATION.md)

## Compatibility

The `Compatibility` namespace/folder is intentionally retained for existing applications.
New code should use the interface-first API. See the migration guide before removing legacy
classes.

## Provider notes

- SQL Server: `AddSandevSqlServerMicroOrm`.
- PostgreSQL: `AddSandevPostgreSqlMicroOrm` with `NpgsqlFactory.Instance`.
- Bulk copy and TVP helpers are SQL Server-specific.
- EF Core transaction adapters require the same underlying DbConnection and DbTransaction.

## Security and reliability

Always parameterize values. Do not concatenate untrusted values into SQL or raw function
argument strings. Retry write operations only when idempotency is guaranteed.
