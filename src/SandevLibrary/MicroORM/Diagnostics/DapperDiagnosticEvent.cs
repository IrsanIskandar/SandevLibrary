using System;

namespace SandevLibrary.MicroORM;

public sealed record DapperDiagnosticEvent(
    string Operation,
    string? Provider,
    TimeSpan Duration,
    bool Succeeded,
    Exception? Exception = null,
    int? RowsAffected = null);
