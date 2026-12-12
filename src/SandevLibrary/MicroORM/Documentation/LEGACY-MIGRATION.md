# MicroORM Legacy API Migration

## Compatibility policy

The `Compatibility` folder is retained because existing EMR applications may compile against
these classes. Do not delete it merely because the new interface-first API exists.

| Existing API | Recommended API for new code |
|---|---|
| `DapperConfigOrm` | Inject `IDapperExecutor` |
| `IDapperTaskAction` | Inject `IDapperExecutor` |
| `SQLAutoMapper` | Dapper mapping via `DapperTypeMapRegistry` where appropriate |
| `StoredProcedureExecutorMicrosoftDataSqlClient` | `StoredProcedureExtensions` or `IDapperExecutor` |
| `StoredProcedureExecutorSystemDataSqlClient` | `StoredProcedureExtensions` or `IDapperExecutor` |

## Safe migration sequence

1. Keep the compatibility classes and their public signatures.
2. Migrate one application/module at a time.
3. Build each consuming application against the new package.
4. Search source repositories for references to the compatibility types.
5. Remove compatibility APIs only in a planned major release after all consumers have migrated.

The compatibility wrappers should delegate to the new implementation where possible. If an old
method cannot be implemented safely, retain its signature and mark it obsolete with a clear
replacement rather than silently changing its behavior.
