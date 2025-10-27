using System.IO;
using Newtonsoft.Json;
using PrinterManager.Service.IPC.Commands;
using Serilog;

namespace PrinterManager.Service.IPC;

/// <summary>
/// Handles IPC commands from the UI
/// </summary>
public class CommandHandler
{
    private readonly Serilog.ILogger _logger;

    public CommandHandler()
    {
        _logger = Logging.LoggerFactory.CreateLogger("CommandHandler");
    }

    /// <summary>
    /// Handles a command and returns the result
    /// </summary>
    public async Task<CommandResult> HandleCommandAsync(CommandWrapper wrapper)
    {
        try
        {
            _logger.Information("Handling command type: {CommandType}", wrapper.CommandType);

            return wrapper.CommandType switch
            {
                "InstallPrinter" => await HandleInstallPrinterAsync(wrapper.CommandJson),
                _ => CommandResult.CreateError("unknown", $"Unknown command type: {wrapper.CommandType}")
            };
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error handling command");
            return CommandResult.CreateError("unknown", "Internal error", ex.ToString());
        }
    }

    private async Task<CommandResult> HandleInstallPrinterAsync(string commandJson)
    {
        try
        {
            var command = JsonConvert.DeserializeObject<InstallPrinterCommand>(commandJson);
            
            if (command == null)
            {
                return CommandResult.CreateError("unknown", "Failed to deserialize InstallPrinterCommand");
            }

            _logger.Information("Installing printer: {PrinterName} at {IpAddress}", 
                command.PrinterName, command.IpAddress);

            // Validate command
            if (string.IsNullOrEmpty(command.PrinterName))
            {
                return CommandResult.CreateError(command.CommandId, "Printer name is required");
            }

            if (string.IsNullOrEmpty(command.IpAddress))
            {
                return CommandResult.CreateError(command.CommandId, "IP address is required");
            }

            // Execute PowerShell script to install printer
            var result = await ExecuteInstallScriptAsync(command);

            if (result.Success)
            {
                _logger.Information("Printer installed successfully: {PrinterName}", command.PrinterName);
            }
            else
            {
                _logger.Error("Failed to install printer: {Error}", result.Message);
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error in HandleInstallPrinterAsync");
            return CommandResult.CreateError("unknown", "Failed to install printer", ex.ToString());
        }
    }

    private async Task<CommandResult> ExecuteInstallScriptAsync(InstallPrinterCommand command)
    {
        try
        {
            // Build PowerShell command
            var scriptPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "InstallPrinter.ps1");
            
            if (!File.Exists(scriptPath))
            {
                _logger.Warning("PowerShell script not found at: {ScriptPath}", scriptPath);
                return CommandResult.CreateError(command.CommandId, 
                    "Installation script not found. Using direct installation...");
            }

            var portName = $"IP_{command.IpAddress.Replace(".", "_")}";
            var driverName = string.IsNullOrEmpty(command.DriverName) ? "Microsoft IPP Class Driver" : command.DriverName;

            var psCommand = $@"
                & '{scriptPath}' `
                    -PortName '{portName}' `
                    -PrinterIP '{command.IpAddress}' `
                    -PrinterName '{command.PrinterName}' `
                    -DriverName '{driverName}'
            ";

            _logger.Debug("Executing PowerShell: {Command}", psCommand);

            using var process = new System.Diagnostics.Process();
            process.StartInfo.FileName = "powershell.exe";
            process.StartInfo.Arguments = $"-ExecutionPolicy Bypass -Command \"{psCommand}\"";
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.RedirectStandardError = true;
            process.StartInfo.CreateNoWindow = true;

            var output = new System.Text.StringBuilder();
            var error = new System.Text.StringBuilder();

            process.OutputDataReceived += (sender, e) => {
                if (!string.IsNullOrEmpty(e.Data))
                {
                    output.AppendLine(e.Data);
                    _logger.Debug("PS Output: {Output}", e.Data);
                }
            };

            process.ErrorDataReceived += (sender, e) => {
                if (!string.IsNullOrEmpty(e.Data))
                {
                    error.AppendLine(e.Data);
                    _logger.Warning("PS Error: {Error}", e.Data);
                }
            };

            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();

            await process.WaitForExitAsync();

            var exitCode = process.ExitCode;
            var outputText = output.ToString();
            var errorText = error.ToString();

            if (exitCode == 0)
            {
                return CommandResult.CreateSuccess(
                    command.CommandId,
                    $"Printer '{command.PrinterName}' installed successfully",
                    new Dictionary<string, object>
                    {
                        { "PrinterName", command.PrinterName },
                        { "IpAddress", command.IpAddress },
                        { "PortName", portName },
                        { "DriverName", driverName },
                        { "Output", outputText }
                    });
            }
            else
            {
                return CommandResult.CreateError(
                    command.CommandId,
                    $"Failed to install printer (Exit code: {exitCode})",
                    $"Output: {outputText}\nError: {errorText}");
            }
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error executing PowerShell script");
            return CommandResult.CreateError(command.CommandId, "Failed to execute installation script", ex.ToString());
        }
    }
}
