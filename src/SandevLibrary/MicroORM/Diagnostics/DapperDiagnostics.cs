using System;
using System.Diagnostics;
using System.Diagnostics.Metrics;

using System.ComponentModel;

namespace SandevLibrary.MicroORM;

/// <summary>
/// Lightweight OpenTelemetry-compatible diagnostics. SQL text and parameter values are never recorded.
/// Applications can bridge the callback to Serilog or another logging provider.
/// </summary>
[EditorBrowsable(EditorBrowsableState.Advanced)]
public static class DapperDiagnostics
{
    public const string SourceName = "SandevLibrary.MicroORM";

    private static readonly ActivitySource ActivitySource = new(SourceName);
    private static readonly Meter Meter = new(SourceName);
    private static readonly Counter<long> CommandCounter =
        Meter.CreateCounter<long>("sandev.microorm.commands");
    private static readonly Histogram<double> DurationHistogram =
        Meter.CreateHistogram<double>("sandev.microorm.command.duration", "ms");

    public static Action<DapperDiagnosticEvent>? EventHandler { get; set; }

    internal static Activity? StartActivity(string operation, string? provider = null)
    {
        Activity? activity = ActivitySource.StartActivity(operation, ActivityKind.Client);
        activity?.SetTag("db.system", provider);
        activity?.SetTag("db.operation", operation);
        return activity;
    }

    internal static void Record(DapperDiagnosticEvent diagnosticEvent)
    {
        var tags = new TagList
        {
            { "db.operation", diagnosticEvent.Operation },
            { "db.system", diagnosticEvent.Provider ?? "unknown" },
            { "success", diagnosticEvent.Succeeded }
        };

        CommandCounter.Add(1, tags);
        DurationHistogram.Record(diagnosticEvent.Duration.TotalMilliseconds, tags);

        try
        {
            EventHandler?.Invoke(diagnosticEvent);
        }
        catch
        {
            // Diagnostics must not change database operation outcomes.
        }
    }
}
