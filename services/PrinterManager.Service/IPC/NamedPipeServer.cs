using System.IO.Pipes;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using Newtonsoft.Json;
using PrinterManager.Service.IPC.Commands;
using Serilog;

namespace PrinterManager.Service.IPC;

/// <summary>
/// Named Pipe server for IPC communication between UI and Service
/// </summary>
public class NamedPipeServer : IDisposable
{
    private const string PipeName = "PrinterManagerService";
    private readonly Serilog.ILogger _logger;
    private readonly CommandHandler _commandHandler;
    private CancellationTokenSource? _cancellationTokenSource;
    private Task? _serverTask;

    public NamedPipeServer(CommandHandler commandHandler)
    {
        _logger = Logging.LoggerFactory.CreateLogger("NamedPipeServer");
        _commandHandler = commandHandler;
    }

    /// <summary>
    /// Starts the Named Pipe server
    /// </summary>
    public void Start()
    {
        _cancellationTokenSource = new CancellationTokenSource();
        _serverTask = Task.Run(() => RunServerAsync(_cancellationTokenSource.Token));
        _logger.Information("Named Pipe server started on pipe: {PipeName}", PipeName);
    }

    /// <summary>
    /// Stops the Named Pipe server
    /// </summary>
    public void Stop()
    {
        _logger.Information("Stopping Named Pipe server...");
        _cancellationTokenSource?.Cancel();
        _serverTask?.Wait(TimeSpan.FromSeconds(5));
        _logger.Information("Named Pipe server stopped");
    }

    private async Task RunServerAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                // Create pipe with security settings
                var pipeSecurity = CreatePipeSecurity();
                
                using var pipeServer = NamedPipeServerStreamAcl.Create(
                    PipeName,
                    PipeDirection.InOut,
                    NamedPipeServerStream.MaxAllowedServerInstances,
                    PipeTransmissionMode.Message,
                    PipeOptions.Asynchronous,
                    4096,
                    4096,
                    pipeSecurity);

                _logger.Debug("Waiting for client connection...");

                // Wait for client connection
                await pipeServer.WaitForConnectionAsync(cancellationToken);
                
                _logger.Information("Client connected");

                // Handle the client in a separate task
                _ = Task.Run(async () => await HandleClientAsync(pipeServer), cancellationToken);
            }
            catch (OperationCanceledException)
            {
                _logger.Information("Server cancelled");
                break;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error in server loop");
                await Task.Delay(1000, cancellationToken); // Wait before retry
            }
        }
    }

    private async Task HandleClientAsync(NamedPipeServerStream pipeServer)
    {
        try
        {
            // Read command from client
            var commandJson = await ReadMessageAsync(pipeServer);
            
            if (string.IsNullOrEmpty(commandJson))
            {
                _logger.Warning("Received empty command");
                return;
            }

            _logger.Information("Received command: {Command}", commandJson.Substring(0, Math.Min(100, commandJson.Length)));

            // Deserialize command
            var commandWrapper = JsonConvert.DeserializeObject<CommandWrapper>(commandJson);
            
            if (commandWrapper == null)
            {
                _logger.Error("Failed to deserialize command");
                await SendErrorAsync(pipeServer, "Invalid command format");
                return;
            }

            // Process command
            var result = await _commandHandler.HandleCommandAsync(commandWrapper);

            // Send result back to client
            await SendResultAsync(pipeServer, result);

            _logger.Information("Command processed successfully: {CommandId}", result.CommandId);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error handling client");
            try
            {
                await SendErrorAsync(pipeServer, $"Error processing command: {ex.Message}");
            }
            catch
            {
                // Ignore errors when sending error response
            }
        }
        finally
        {
            try
            {
                pipeServer.Disconnect();
            }
            catch
            {
                // Ignore disconnect errors
            }
        }
    }

    private async Task<string> ReadMessageAsync(NamedPipeServerStream pipeServer)
    {
        var buffer = new byte[4096];
        var messageBuilder = new StringBuilder();

        do
        {
            var bytesRead = await pipeServer.ReadAsync(buffer, 0, buffer.Length);
            messageBuilder.Append(Encoding.UTF8.GetString(buffer, 0, bytesRead));
        }
        while (!pipeServer.IsMessageComplete);

        return messageBuilder.ToString();
    }

    private async Task SendResultAsync(NamedPipeServerStream pipeServer, CommandResult result)
    {
        var resultJson = JsonConvert.SerializeObject(result);
        var bytes = Encoding.UTF8.GetBytes(resultJson);
        await pipeServer.WriteAsync(bytes, 0, bytes.Length);
        await pipeServer.FlushAsync();
    }

    private async Task SendErrorAsync(NamedPipeServerStream pipeServer, string errorMessage)
    {
        var result = CommandResult.CreateError("unknown", errorMessage);
        await SendResultAsync(pipeServer, result);
    }

    private PipeSecurity CreatePipeSecurity()
    {
        var pipeSecurity = new PipeSecurity();

        // Allow current user
        var identity = WindowsIdentity.GetCurrent();
        var userSid = identity.User;
        if (userSid != null)
        {
            pipeSecurity.AddAccessRule(new PipeAccessRule(
                userSid,
                PipeAccessRights.ReadWrite,
                AccessControlType.Allow));
        }

        // Allow SYSTEM account
        var systemSid = new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null);
        pipeSecurity.AddAccessRule(new PipeAccessRule(
            systemSid,
            PipeAccessRights.FullControl,
            AccessControlType.Allow));

        // Allow Administrators group
        var adminSid = new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null);
        pipeSecurity.AddAccessRule(new PipeAccessRule(
            adminSid,
            PipeAccessRights.ReadWrite,
            AccessControlType.Allow));

        return pipeSecurity;
    }

    public void Dispose()
    {
        Stop();
        _cancellationTokenSource?.Dispose();
    }
}

/// <summary>
/// Wrapper for command serialization
/// </summary>
public class CommandWrapper
{
    public string CommandType { get; set; } = string.Empty;
    public string CommandJson { get; set; } = string.Empty;
}
