using Windows.Devices.Enumeration;
using PrinterManager.Discovery.Models;
using Serilog;

namespace PrinterManager.Discovery;

/// <summary>
/// Discovers network printers using Windows Device Enumeration API.
/// Supports WSD (Web Services for Devices) and IPP (Internet Printing Protocol).
/// 
/// Reference: https://github.com/microsoft/Windows-universal-samples/tree/main/Samples/DeviceEnumerationAndPairing
/// </summary>
public class NetworkPrinterDiscovery
{
    private readonly ILogger _logger;
    private DeviceWatcher? _watcher;

    // AQS (Advanced Query Syntax) filter for WSD printers
    private const string WsdPrinterSelector = "System.Devices.InterfaceClassGuid:=\"{0ecef634-6ef0-472a-8085-5ad023ecbccd}\"";

    public NetworkPrinterDiscovery()
    {
        _logger = Logging.LoggerFactory.CreateLogger("Discovery");
    }

    /// <summary>
    /// Finds all network printers currently available.
    /// </summary>
    /// <param name="progress">Optional progress callback (0-100)</param>
    /// <returns>List of discovered printers</returns>
    public async Task<List<DiscoveredPrinter>> FindAllAsync(IProgress<int>? progress = null)
    {
        _logger.Information("Starting network printer discovery...");
        var printers = new List<DiscoveredPrinter>();

        try
        {
            progress?.Report(10);

            // Properties to retrieve from each device
            var properties = new[]
            {
                "System.Devices.Manufacturer",
                "System.Devices.ModelName",
                "System.Devices.IpAddress",
                "System.ItemNameDisplay",
                "System.Devices.InterfaceEnabled"
            };

            progress?.Report(30);

            // Find all WSD printers
            _logger.Information("Searching for WSD printers...");
            var devices = await DeviceInformation.FindAllAsync(
                WsdPrinterSelector,
                properties
            );

            _logger.Information("Found {Count} WSD devices", devices.Count);
            progress?.Report(60);

            // Parse each device
            int deviceCount = 0;
            foreach (var device in devices)
            {
                var printer = ParseDeviceInfo(device);
                if (printer != null && IsRealNetworkPrinter(printer))
                {
                    printers.Add(printer);
                    _logger.Debug("Discovered: {Brand} {Model} at {IP}", 
                        printer.Brand, printer.Model, printer.IpAddress);
                }
                else if (printer != null)
                {
                    _logger.Debug("Filtered out virtual/local printer: {Name}", printer.FriendlyName);
                }
                
                deviceCount++;
                var deviceProgress = 60 + (deviceCount * 30 / Math.Max(devices.Count, 1));
                progress?.Report(deviceProgress);
            }

            // Also try to find network printers via Print Management
            await FindPrintManagementPrintersAsync(printers);

            progress?.Report(100);
            _logger.Information("Discovery complete. Found {Count} printers total", printers.Count);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.Error(ex, "Access denied during printer discovery. May need elevated permissions.");
            throw new InvalidOperationException("Access denied. Try running as administrator.", ex);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error during printer discovery");
            throw;
        }

        return printers;
    }

    /// <summary>
    /// Attempts to find printers via Windows Print Management APIs.
    /// This can find printers that WSD discovery might miss.
    /// </summary>
    private async Task FindPrintManagementPrintersAsync(List<DiscoveredPrinter> existingPrinters)
    {
        try
        {
            _logger.Information("Searching for printers via Print Management...");
            
            // Use PowerShell to get network printers
            // This is a fallback method that can find IPP and other network printers
            await Task.Run(() =>
            {
                try
                {
                    using var process = new System.Diagnostics.Process();
                    process.StartInfo.FileName = "powershell.exe";
                    process.StartInfo.Arguments = "-Command \"Get-Printer | Where-Object {$_.Type -eq 'Connection' -or $_.PortName -like 'WSD*' -or $_.PortName -like 'IP_*'} | Select-Object Name, DriverName, PortName | ConvertTo-Json\"";
                    process.StartInfo.UseShellExecute = false;
                    process.StartInfo.RedirectStandardOutput = true;
                    process.StartInfo.CreateNoWindow = true;
                    process.Start();

                    var output = process.StandardOutput.ReadToEnd();
                    process.WaitForExit();

                    if (!string.IsNullOrWhiteSpace(output))
                    {
                        _logger.Debug("Found installed network printers via PowerShell");
                        // Note: This finds already-installed printers, not new ones
                        // Useful for showing what's already configured
                    }
                }
                catch (Exception ex)
                {
                    _logger.Warning(ex, "Could not query installed printers via PowerShell");
                }
            });
        }
        catch (Exception ex)
        {
            _logger.Warning(ex, "Error in Print Management discovery");
        }
    }

    /// <summary>
    /// Starts a watcher for real-time printer discovery (plug-and-play).
    /// </summary>
    /// <param name="onAdded">Callback when a printer is added</param>
    /// <param name="onRemoved">Callback when a printer is removed</param>
    public void StartWatcher(
        Action<DiscoveredPrinter> onAdded,
        Action<string> onRemoved)
    {
        _logger.Information("Starting device watcher for real-time discovery");

        var properties = new[]
        {
            "System.Devices.Manufacturer",
            "System.Devices.ModelName",
            "System.Devices.IpAddress",
            "System.ItemNameDisplay"
        };

        _watcher = DeviceInformation.CreateWatcher(
            WsdPrinterSelector,
            properties
        );

        _watcher.Added += (sender, deviceInfo) =>
        {
            var printer = ParseDeviceInfo(deviceInfo);
            if (printer != null)
            {
                _logger.Information("Printer added: {Printer}", printer);
                onAdded(printer);
            }
        };

        _watcher.Removed += (sender, deviceInfoUpdate) =>
        {
            _logger.Information("Printer removed: {DeviceId}", deviceInfoUpdate.Id);
            onRemoved(deviceInfoUpdate.Id);
        };

        _watcher.Start();
    }

    /// <summary>
    /// Stops the device watcher.
    /// </summary>
    public void StopWatcher()
    {
        if (_watcher != null)
        {
            _logger.Information("Stopping device watcher");
            _watcher.Stop();
            _watcher = null;
        }
    }

    /// <summary>
    /// Parses device information into a DiscoveredPrinter object.
    /// </summary>
    private DiscoveredPrinter? ParseDeviceInfo(DeviceInformation device)
    {
        try
        {
            var printer = new DiscoveredPrinter
            {
                DeviceId = device.Id,
                FriendlyName = device.Name,
                Protocol = "WSD", // Default for this discovery method
                IsAvailable = device.IsEnabled
            };

            // Log all available properties for debugging
            _logger.Debug("Device {Name} properties:", device.Name);
            foreach (var prop in device.Properties)
            {
                _logger.Debug("  {Key} = {Value}", prop.Key, prop.Value);
            }

            // Try multiple property names for manufacturer
            var manufacturerKeys = new[] 
            { 
                "System.Devices.Manufacturer",
                "System.ItemAuthors",
                "System.Devices.Manufacturer.Display"
            };
            
            foreach (var key in manufacturerKeys)
            {
                if (device.Properties.TryGetValue(key, out var manufacturer) && manufacturer != null)
                {
                    var brandValue = manufacturer.ToString();
                    if (!string.IsNullOrWhiteSpace(brandValue))
                    {
                        printer.Brand = brandValue;
                        break;
                    }
                }
            }

            // Try multiple property names for model
            var modelKeys = new[] 
            { 
                "System.Devices.ModelName",
                "System.ItemNameDisplay",
                "System.Devices.FriendlyName",
                "System.Devices.ModelNumber"
            };
            
            foreach (var key in modelKeys)
            {
                if (device.Properties.TryGetValue(key, out var model) && model != null)
                {
                    var modelValue = model.ToString();
                    if (!string.IsNullOrWhiteSpace(modelValue))
                    {
                        printer.Model = modelValue;
                        break;
                    }
                }
            }

            // Try to extract IP address from multiple sources
            var ipKeys = new[] 
            { 
                "System.Devices.IpAddress",
                "System.Devices.NetworkedDevice.IpAddress",
                "System.Devices.Connected"
            };
            
            foreach (var key in ipKeys)
            {
                if (device.Properties.TryGetValue(key, out var ipAddress) && ipAddress != null)
                {
                    var ipValue = ipAddress.ToString();
                    if (!string.IsNullOrWhiteSpace(ipValue) && ipValue.Contains("."))
                    {
                        printer.IpAddress = ipValue;
                        break;
                    }
                }
            }

            // Try to extract IP from DeviceId if not found
            if (string.IsNullOrEmpty(printer.IpAddress))
            {
                printer.IpAddress = ExtractIpFromDeviceId(device.Id);
            }

            // If no brand/model, try to parse from friendly name
            if (string.IsNullOrEmpty(printer.Brand) || printer.Brand == "Unknown" ||
                string.IsNullOrEmpty(printer.Model) || printer.Model == "Unknown")
            {
                ParseFriendlyName(printer);
            }

            // If still unknown, use friendly name as model
            if (string.IsNullOrEmpty(printer.Model) || printer.Model == "Unknown")
            {
                printer.Model = device.Name;
            }

            _logger.Information("Parsed printer: Brand={Brand}, Model={Model}, IP={IP}, Name={Name}", 
                printer.Brand, printer.Model, printer.IpAddress, printer.FriendlyName);

            return printer;
        }
        catch (Exception ex)
        {
            _logger.Warning(ex, "Failed to parse device info for {DeviceId}", device.Id);
            return null;
        }
    }

    /// <summary>
    /// Attempts to extract IP address from device ID string.
    /// Device IDs sometimes contain IP addresses in various formats.
    /// </summary>
    private string ExtractIpFromDeviceId(string deviceId)
    {
        try
        {
            // Look for IP pattern in device ID
            var ipPattern = @"\b(?:\d{1,3}\.){3}\d{1,3}\b";
            var match = System.Text.RegularExpressions.Regex.Match(deviceId, ipPattern);
            if (match.Success)
            {
                return match.Value;
            }
        }
        catch (Exception ex)
        {
            _logger.Debug(ex, "Could not extract IP from device ID");
        }
        
        return string.Empty;
    }

    /// <summary>
    /// Determines if a discovered printer is a real network printer (not virtual/local).
    /// </summary>
    private bool IsRealNetworkPrinter(DiscoveredPrinter printer)
    {
        // List of virtual/local printers to exclude
        var virtualPrinters = new[]
        {
            "Microsoft Print to PDF",
            "Microsoft XPS Document Writer",
            "OneNote",
            "Fax",
            "Send to OneNote",
            "Adobe PDF",
            "Foxit Reader PDF Printer",
            "CutePDF Writer",
            "Snagit",
            "Print to Image"
        };

        // Check if the model/name matches any virtual printer
        foreach (var virtualName in virtualPrinters)
        {
            if (printer.Model?.Contains(virtualName, StringComparison.OrdinalIgnoreCase) == true ||
                printer.FriendlyName?.Contains(virtualName, StringComparison.OrdinalIgnoreCase) == true)
            {
                return false;
            }
        }

        // Microsoft printers are usually virtual
        if (printer.Brand?.Equals("Microsoft", StringComparison.OrdinalIgnoreCase) == true)
        {
            return false;
        }

        // Real network printers should have WSD protocol
        // (We're only discovering WSD devices, so this should be true)
        if (printer.Protocol != "WSD")
        {
            return false;
        }

        return true;
    }

    /// <summary>
    /// Attempts to extract brand and model from friendly name.
    /// Example: "HP LaserJet Pro M404dn" -> Brand: "HP", Model: "LaserJet Pro M404dn"
    /// </summary>
    private void ParseFriendlyName(DiscoveredPrinter printer)
    {
        if (string.IsNullOrEmpty(printer.FriendlyName))
            return;

        var knownBrands = new[] { "HP", "Canon", "Epson", "Brother", "Xerox", "Lexmark", "Samsung", "Dell", "Ricoh" };

        foreach (var brand in knownBrands)
        {
            if (printer.FriendlyName.StartsWith(brand, StringComparison.OrdinalIgnoreCase))
            {
                printer.Brand = brand;
                printer.Model = printer.FriendlyName.Substring(brand.Length).Trim();
                return;
            }
        }

        // Fallback: use entire name as model
        printer.Brand = "Unknown";
        printer.Model = printer.FriendlyName;
    }
}
