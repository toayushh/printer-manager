using Serilog;
using Serilog.Events;
using System.IO;

namespace PrinterManager.Logging;

/// <summary>
/// Factory for creating configured Serilog loggers.
/// Logs are written to: C:\ProgramData\PrinterManager\Logs\
/// </summary>
public static class LoggerFactory
{
    private static readonly string LogDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
        "PrinterManager",
        "Logs"
    );

    /// <summary>
    /// Creates a logger for the specified component.
    /// </summary>
    /// <param name="componentName">Name of the component (e.g., "Discovery", "UI", "Service")</param>
    /// <returns>Configured ILogger instance</returns>
    public static ILogger CreateLogger(string componentName)
    {
        // Ensure log directory exists
        Directory.CreateDirectory(LogDirectory);

        var logFilePath = Path.Combine(LogDirectory, $"{componentName}-.log");

        return new LoggerConfiguration()
            .MinimumLevel.Debug()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
            .Enrich.FromLogContext()
            .Enrich.WithProperty("Component", componentName)
            .WriteTo.Console(
                outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}"
            )
            .WriteTo.File(
                logFilePath,
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 30,
                outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] [{Component}] {Message:lj}{NewLine}{Exception}"
            )
            .CreateLogger();
    }

    /// <summary>
    /// Creates a logger with a correlation ID for tracking operations across components.
    /// </summary>
    /// <param name="componentName">Name of the component</param>
    /// <param name="correlationId">Unique ID to track this operation</param>
    /// <returns>Configured ILogger instance with correlation ID</returns>
    public static ILogger CreateLoggerWithCorrelation(string componentName, string correlationId)
    {
        var logger = CreateLogger(componentName);
        return logger.ForContext("CorrelationId", correlationId);
    }
}
