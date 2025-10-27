using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PrinterManager.Service.IPC;

namespace PrinterManager.Service;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private NamedPipeServer? _pipeServer;

    public Worker(ILogger<Worker> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("PrinterManager Service starting at: {time}", DateTimeOffset.Now);

        try
        {
            // Start Named Pipe server for IPC
            var commandHandler = new CommandHandler();
            _pipeServer = new NamedPipeServer(commandHandler);
            _pipeServer.Start();

            _logger.LogInformation("Named Pipe server started successfully");

            // Keep service running
            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(10000, stoppingToken); // Check every 10 seconds
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in PrinterManager Service");
            throw;
        }
        finally
        {
            _logger.LogInformation("PrinterManager Service stopping at: {time}", DateTimeOffset.Now);
            _pipeServer?.Stop();
            _pipeServer?.Dispose();
        }
    }
}
