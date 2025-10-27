using System.IO;
using System.IO.Pipes;
using System.Text;
using Newtonsoft.Json;
using PrinterManager.Discovery.Models;
using Serilog;

namespace PrinterManager.UI.Services;

/// <summary>
/// Bridge for communicating with the PrinterManager Service via Named Pipes
/// </summary>
public class ServiceBridge
{
    private const string PipeName = "PrinterManagerService";
    private const int ConnectionTimeoutMs = 5000;
    private readonly ILogger _logger;

    public ServiceBridge()
    {
        _logger = Logging.LoggerFactory.CreateLogger("ServiceBridge");
    }

    /// <summary>
    /// Installs a printer via the service
    /// </summary>
    public async Task<ServiceResult> InstallPrinterAsync(DiscoveredPrinter printer)
    {
        try
        {
            _logger.Information("Requesting printer installation: {Printer}", printer.FriendlyName);

            // Create install command
            var command = new InstallPrinterCommand
            {
                PrinterName = $"{printer.Brand} {printer.Model}".Trim(),
                IpAddress = printer.IpAddress,
                PortName = $"IP_{printer.IpAddress.Replace(".", "_")}",
                DriverName = "Microsoft IPP Class Driver",
                Protocol = printer.Protocol
            };

            // Send command to service
            var result = await SendCommandAsync("InstallPrinter", command);

            return result;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error installing printer via service");
            return ServiceResult.CreateError($"Failed to communicate with service: {ex.Message}");
        }
    }

    /// <summary>
    /// Tests if the service is running and accessible
    /// </summary>
    public async Task<bool> TestConnectionAsync()
    {
        try
        {
            using var client = new NamedPipeClientStream(".", PipeName, PipeDirection.InOut);
            await client.ConnectAsync(1000); // 1 second timeout for test
            return client.IsConnected;
        }
        catch
        {
            return false;
        }
    }

    private async Task<ServiceResult> SendCommandAsync<T>(string commandType, T command) where T : class
    {
        NamedPipeClientStream? client = null;

        try
        {
            // Create client
            client = new NamedPipeClientStream(".", PipeName, PipeDirection.InOut);

            _logger.Debug("Connecting to service pipe: {PipeName}", PipeName);

            // Connect with timeout
            await client.ConnectAsync(ConnectionTimeoutMs);

            if (!client.IsConnected)
            {
                return ServiceResult.CreateError("Failed to connect to service");
            }

            _logger.Debug("Connected to service");

            // Serialize command
            var commandJson = JsonConvert.SerializeObject(command);
            var wrapper = new CommandWrapper
            {
                CommandType = commandType,
                CommandJson = commandJson
            };

            var wrapperJson = JsonConvert.SerializeObject(wrapper);

            // Send command
            var requestBytes = Encoding.UTF8.GetBytes(wrapperJson);
            await client.WriteAsync(requestBytes, 0, requestBytes.Length);
            await client.FlushAsync();

            _logger.Debug("Command sent, waiting for response...");

            // Read response
            var responseJson = await ReadMessageAsync(client);

            _logger.Debug("Response received: {Response}", responseJson.Substring(0, Math.Min(100, responseJson.Length)));

            // Deserialize response
            var commandResult = JsonConvert.DeserializeObject<CommandResult>(responseJson);

            if (commandResult == null)
            {
                return ServiceResult.CreateError("Invalid response from service");
            }

            // Convert to ServiceResult
            return new ServiceResult
            {
                Success = commandResult.Success,
                Message = commandResult.Message,
                ErrorDetails = commandResult.ErrorDetails,
                Data = commandResult.Data
            };
        }
        catch (TimeoutException)
        {
            _logger.Error("Timeout connecting to service");
            return ServiceResult.CreateError("Service connection timeout. Is the service running?");
        }
        catch (IOException ex)
        {
            _logger.Error(ex, "IO error communicating with service");
            return ServiceResult.CreateError("Service communication error. The service may not be running.");
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error sending command to service");
            return ServiceResult.CreateError($"Error: {ex.Message}");
        }
        finally
        {
            client?.Dispose();
        }
    }

    private async Task<string> ReadMessageAsync(NamedPipeClientStream client)
    {
        var buffer = new byte[4096];
        var messageBuilder = new StringBuilder();

        do
        {
            var bytesRead = await client.ReadAsync(buffer, 0, buffer.Length);
            messageBuilder.Append(Encoding.UTF8.GetString(buffer, 0, bytesRead));
        }
        while (!client.IsMessageComplete);

        return messageBuilder.ToString();
    }
}

// Command models (matching service-side models)
public class InstallPrinterCommand
{
    public string CommandId { get; set; } = Guid.NewGuid().ToString();
    public string CommandType { get; set; } = "InstallPrinter";
    public string PrinterName { get; set; } = string.Empty;
    public string IpAddress { get; set; } = string.Empty;
    public string PortName { get; set; } = string.Empty;
    public string DriverName { get; set; } = string.Empty;
    public string? InfPath { get; set; }
    public string Protocol { get; set; } = "WSD";
}

public class CommandWrapper
{
    public string CommandType { get; set; } = string.Empty;
    public string CommandJson { get; set; } = string.Empty;
}

public class CommandResult
{
    public string CommandId { get; set; } = string.Empty;
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? ErrorDetails { get; set; }
    public Dictionary<string, object>? Data { get; set; }
}

/// <summary>
/// Result from service operation
/// </summary>
public class ServiceResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? ErrorDetails { get; set; }
    public Dictionary<string, object>? Data { get; set; }

    public static ServiceResult CreateError(string message, string? details = null)
    {
        return new ServiceResult
        {
            Success = false,
            Message = message,
            ErrorDetails = details
        };
    }

    public static ServiceResult CreateSuccess(string message, Dictionary<string, object>? data = null)
    {
        return new ServiceResult
        {
            Success = true,
            Message = message,
            Data = data
        };
    }
}
