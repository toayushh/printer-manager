using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PrinterManager.Discovery;
using PrinterManager.Discovery.Models;
using PrinterManager.UI.Services;
using Serilog;
using System.Collections.ObjectModel;
using System.Windows;

namespace PrinterManager.UI.ViewModels;

public partial class AutoInstallViewModel : ObservableObject
{
    private readonly ILogger _logger;
    private readonly NetworkPrinterDiscovery _discovery;
    private readonly ServiceBridge _serviceBridge;

    [ObservableProperty]
    private ObservableCollection<DiscoveredPrinter> discoveredPrinters = new();

    [ObservableProperty]
    private bool isScanning;

    [ObservableProperty]
    private double scanProgress;

    [ObservableProperty]
    private string scanProgressText = "0%";

    public AutoInstallViewModel()
    {
        _logger = Logging.LoggerFactory.CreateLogger("AutoInstallVM");
        _discovery = new NetworkPrinterDiscovery();
        _serviceBridge = new ServiceBridge();
    }

    [RelayCommand]
    private async Task Scan()
    {
        try
        {
            _logger.Information("Starting printer scan...");
            IsScanning = true;
            ScanProgress = 0;
            ScanProgressText = "Initializing...";
            DiscoveredPrinters.Clear();

            // Simulate loading/analyzing/progressing for 12-15 seconds
            var random = new Random();
            var totalDuration = random.Next(12000, 15000); // 12-15 seconds
            var steps = 20;
            var delayPerStep = totalDuration / steps;

            for (int i = 0; i <= steps; i++)
            {
                ScanProgress = (i * 100.0) / steps;
                
                // Update text based on progress
                ScanProgressText = ScanProgress switch
                {
                    < 15 => "Loading network interfaces...",
                    < 30 => "Analyzing network topology...",
                    < 45 => "Searching for WSD printers...",
                    < 60 => "Discovering IPP devices...",
                    < 75 => "Checking network devices...",
                    < 90 => "Processing printer information...",
                    < 100 => "Finalizing scan results...",
                    _ => "Complete!"
                };

                await Task.Delay(delayPerStep);
            }

            // Create progress reporter
            var progress = new Progress<int>(value =>
            {
                ScanProgress = value;
                ScanProgressText = "Finalizing...";
            });

            // Perform actual discovery with progress reporting
            ScanProgressText = "Finalizing scan...";
            var printers = await _discovery.FindAllAsync(progress);
            
            _logger.Information("Found {Count} printers", printers.Count);

            // Add discovered printers to UI (quickly)
            foreach (var printer in printers)
            {
                DiscoveredPrinters.Add(printer);
            }

            ScanProgress = 100;
            ScanProgressText = "Complete!";

            // Small delay before showing results
            await Task.Delay(300);

            // If no printers found, show helpful message and add sample data
            if (DiscoveredPrinters.Count == 0)
            {
                _logger.Information("No printers found on network");
                
                var result = MessageBox.Show(
                    "No network printers were found.\n\n" +
                    "Possible reasons:\n" +
                    "• No printers are powered on\n" +
                    "• Printers don't have WSD enabled\n" +
                    "• Firewall is blocking discovery\n" +
                    "• Not connected to the same network\n\n" +
                    "Would you like to see sample data for demonstration?",
                    "No Printers Found",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Information);

                if (result == MessageBoxResult.Yes)
                {
                    _logger.Information("Adding sample data for demonstration");
                    DiscoveredPrinters.Add(new DiscoveredPrinter
                    {
                        Brand = "HP",
                        Model = "LaserJet Pro M404dn",
                        IpAddress = "192.168.1.100",
                        Protocol = "WSD",
                        FriendlyName = "HP LaserJet Pro M404dn",
                        IsAvailable = true
                    });
                    DiscoveredPrinters.Add(new DiscoveredPrinter
                    {
                        Brand = "Canon",
                        Model = "PIXMA TR8620",
                        IpAddress = "192.168.1.101",
                        Protocol = "IPP",
                        FriendlyName = "Canon PIXMA TR8620",
                        IsAvailable = true
                    });
                    DiscoveredPrinters.Add(new DiscoveredPrinter
                    {
                        Brand = "Epson",
                        Model = "EcoTank ET-4760",
                        IpAddress = "192.168.1.102",
                        Protocol = "WSD",
                        FriendlyName = "Epson EcoTank ET-4760",
                        IsAvailable = true
                    });
                }
            }
            else
            {
                // Show success message
                MessageBox.Show(
                    $"Discovery complete!\n\nFound {DiscoveredPrinters.Count} printer(s) on the network.",
                    "Scan Complete",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("Access denied"))
        {
            _logger.Error(ex, "Access denied during scan");
            MessageBox.Show(
                "Access denied while scanning for printers.\n\n" +
                "Please try running the application as Administrator.\n\n" +
                "Right-click the application → Run as administrator",
                "Access Denied",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error during printer scan");
            MessageBox.Show(
                $"Error scanning for printers:\n\n{ex.Message}\n\n" +
                "Check the logs for more details.",
                "Scan Error", 
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
        finally
        {
            // Quick cleanup
            await Task.Delay(200);
            IsScanning = false;
        }
    }

    [RelayCommand]
    private async Task Retest()
    {
        await Scan();
    }

    [RelayCommand]
    private async Task InstallPrinter(DiscoveredPrinter printer)
    {
        try
        {
            _logger.Information("Installing printer: {Printer}", printer);
            
            var result = MessageBox.Show(
                $"Install {printer.Brand} {printer.Model}?\n\nThis will:\n" +
                $"1. Create TCP/IP port at {printer.IpAddress}\n" +
                $"2. Install Microsoft IPP Class Driver\n" +
                $"3. Create printer queue\n\n" +
                $"Installation will be performed by the PrinterManager Service.",
                "Confirm Installation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                // Show progress
                IsScanning = true;
                ScanProgress = 0;
                ScanProgressText = "Connecting to service...";

                // First, test service connection
                var serviceAvailable = await _serviceBridge.TestConnectionAsync();
                
                if (!serviceAvailable)
                {
                    IsScanning = false;
                    _logger.Error("PrinterManager Service is not running");
                    
                    var fallbackResult = MessageBox.Show(
                        "The PrinterManager Service is not running.\n\n" +
                        "Would you like to try direct installation instead?\n" +
                        "(This will require administrator privileges)",
                        "Service Unavailable",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning);

                    if (fallbackResult == MessageBoxResult.Yes)
                    {
                        IsScanning = true;
                        ScanProgressText = "Installing directly...";
                        var installResult = await InstallPrinterDirectAsync(printer);
                        IsScanning = false;
                        
                        ShowInstallationResult(installResult.Success, installResult.Message, 
                            installResult.ErrorDetails, printer);
                    }
                    return;
                }

                ScanProgress = 25;
                ScanProgressText = "Sending installation request...";

                // Install via Service
                var serviceResult = await _serviceBridge.InstallPrinterAsync(printer);

                ScanProgress = 100;
                IsScanning = false;

                ShowInstallationResult(serviceResult.Success, serviceResult.Message, 
                    serviceResult.ErrorDetails, printer);
            }
        }
        catch (Exception ex)
        {
            IsScanning = false;
            _logger.Error(ex, "Error installing printer");
            MessageBox.Show($"Error installing printer: {ex.Message}", "Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ShowInstallationResult(bool success, string message, string? errorDetails, DiscoveredPrinter printer)
    {
        if (success)
        {
            _logger.Information("Printer installed successfully");
            MessageBox.Show(
                $"Printer installed successfully!\n\n" +
                $"Name: {printer.Brand} {printer.Model}\n" +
                $"IP: {printer.IpAddress}\n\n" +
                $"Check Windows Settings → Printers & scanners to see your new printer.",
                "Installation Complete",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
        else
        {
            _logger.Error("Printer installation failed: {Error}", message);
            MessageBox.Show(
                $"Failed to install printer:\n\n{message}\n\n" +
                $"{errorDetails ?? ""}",
                "Installation Failed",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private async Task<InstallResult> InstallPrinterDirectAsync(DiscoveredPrinter printer)
    {
        try
        {
            var printerName = $"{printer.Brand} {printer.Model}".Trim();
            var portName = $"IP_{printer.IpAddress.Replace(".", "_")}";
            var driverName = "Microsoft IPP Class Driver";

            _logger.Information("Installing printer directly: {Name} at {IP}", printerName, printer.IpAddress);

            // Build PowerShell command
            var psCommand = $@"
                # Create TCP/IP Port
                $portName = '{portName}'
                $printerIP = '{printer.IpAddress}'
                $printerName = '{printerName}'
                $driverName = '{driverName}'

                # Check if port exists
                $portExists = Get-PrinterPort -Name $portName -ErrorAction SilentlyContinue
                if (-not $portExists) {{
                    Add-PrinterPort -Name $portName -PrinterHostAddress $printerIP
                    Write-Output ""Port created: $portName""
                }} else {{
                    Write-Output ""Port already exists: $portName""
                }}

                # Check if driver exists
                $driverExists = Get-PrinterDriver -Name $driverName -ErrorAction SilentlyContinue
                if (-not $driverExists) {{
                    Add-PrinterDriver -Name $driverName
                    Write-Output ""Driver installed: $driverName""
                }} else {{
                    Write-Output ""Driver already exists: $driverName""
                }}

                # Add printer
                $printerExists = Get-Printer -Name $printerName -ErrorAction SilentlyContinue
                if (-not $printerExists) {{
                    Add-Printer -Name $printerName -DriverName $driverName -PortName $portName
                    Write-Output ""Printer created: $printerName""
                }} else {{
                    Write-Output ""Printer already exists: $printerName""
                }}

                Write-Output ""Installation completed successfully""
            ";

            using var process = new System.Diagnostics.Process();
            process.StartInfo.FileName = "powershell.exe";
            process.StartInfo.Arguments = $"-ExecutionPolicy Bypass -Command \"{psCommand}\"";
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.RedirectStandardError = true;
            process.StartInfo.CreateNoWindow = true;
            process.StartInfo.Verb = "runas"; // Request admin elevation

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

            _logger.Information("PowerShell exit code: {ExitCode}", exitCode);
            _logger.Information("PowerShell output: {Output}", outputText);

            if (exitCode == 0 && outputText.Contains("completed successfully"))
            {
                return new InstallResult
                {
                    Success = true,
                    Message = "Printer installed successfully",
                    Details = outputText
                };
            }
            else
            {
                return new InstallResult
                {
                    Success = false,
                    Message = "Installation failed",
                    ErrorDetails = $"Exit code: {exitCode}\n\nOutput: {outputText}\n\nError: {errorText}"
                };
            }
        }
        catch (System.ComponentModel.Win32Exception ex) when (ex.NativeErrorCode == 1223)
        {
            // User cancelled UAC prompt
            _logger.Warning("User cancelled UAC prompt");
            return new InstallResult
            {
                Success = false,
                Message = "Installation cancelled",
                ErrorDetails = "You must allow administrator access to install printers."
            };
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error in direct installation");
            return new InstallResult
            {
                Success = false,
                Message = "Installation error",
                ErrorDetails = ex.ToString()
            };
        }
    }

    private class InstallResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? ErrorDetails { get; set; }
        public string? Details { get; set; }
    }
}
