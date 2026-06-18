using Microsoft.Extensions.Configuration;
using Serilog;
using Serilog.Context;

var configuration = BuildConfiguration();

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(configuration)
    .Filter.ByExcluding(logEvent => logEvent.Properties.ContainsKey("SkipLogging"))
    .Enrich.WithThreadId()
    .Enrich.WithProperty("Application", "SerilogDemoConsole")
    .CreateLogger();

try
{
    Log.Information("Application start");
    await RunDemoAsync();
    Log.Information("Application stop");
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    await Log.CloseAndFlushAsync();
}

static IConfiguration BuildConfiguration()
{
    return new ConfigurationBuilder()
        .SetBasePath(AppContext.BaseDirectory)
        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
        .Build();
}

static async Task RunDemoAsync()
{
    var position = new { Latitude = 25, Longitude = 134 };
    var elapsedMs = 34;

    Log.Information("Processed {@Position} in {Elapsed:000} ms", position, elapsedMs);

    object unknownPayload = new[] { 1, 2, 3 };
    Log.Information("Stringified payload {$Payload}", unknownPayload);

    Log.ForContext("SkipLogging", true)
        .Information("This noisy event is filtered and should not be persisted");

    using (LogContext.PushProperty("CorrelationId", Guid.NewGuid()))
    using (LogContext.PushProperty("Feature", "OrderSync"))
    {
        var syncLogger = Log.ForContext("SourceContext", "Demo.OrderSync");

        syncLogger.Debug("Sync started for {OrdersCount} orders", 12);

        try
        {
            SimulateBusinessFailure();
        }
        catch (InvalidOperationException ex)
        {
            syncLogger.Error(ex, "Order synchronization failed for {OrderId}", 42);
        }

        syncLogger.Warning("Retrying synchronization in {DelaySeconds} seconds", 5);
    }

    await Task.Delay(100);
}

static void SimulateBusinessFailure()
{
    throw new InvalidOperationException("Simulated business error");
}
