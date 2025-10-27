using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Serilog;
using System.Collections.ObjectModel;
using System.Management;
using System.Windows;

namespace PrinterManager.UI.ViewModels;

public partial class HardwareInfoViewModel : ObservableObject
{
    private readonly ILogger _logger;

    [ObservableProperty]
    private string computerName = "Loading...";

    [ObservableProperty]
    private string osArchitecture = "Loading...";

    [ObservableProperty]
    private string osName = "Loading...";

    [ObservableProperty]
    private bool isScanning;

    [ObservableProperty]
    private ObservableCollection<HardwareItem> hardwareItems = new();

    public HardwareInfoViewModel()
    {
        _logger = Logging.LoggerFactory.CreateLogger("HardwareInfoVM");
        
        // Load hardware info on startup
        _ = ScanHardware();
    }

    [RelayCommand]
    private async Task ScanHardware()
    {
        try
        {
            _logger.Information("Starting hardware scan...");
            IsScanning = true;
            HardwareItems.Clear();

            await Task.Delay(500); // Small delay for UI feedback

            await Task.Run(() =>
            {
                try
                {
                    // Get Computer Name
                    ComputerName = Environment.MachineName;

                    // Get OS Information
                    GetOperatingSystemInfo();

                    // Get CPU Information
                    GetProcessorInfo();

                    // Get Motherboard Information
                    GetMotherboardInfo();

                    // Get Graphics Card Information
                    GetGraphicsCardInfo();

                    // Get Memory Information
                    GetMemoryInfo();

                    // Get Disk Information
                    GetDiskInfo();

                    // Get Monitor Information
                    GetMonitorInfo();

                    // Get Sound Card Information
                    GetSoundCardInfo();

                    // Get Network Card Information
                    GetNetworkCardInfo();
                }
                catch (Exception innerEx)
                {
                    _logger.Error(innerEx, "Error in hardware scan task");
                    throw;
                }
            });

            _logger.Information("Hardware scan completed successfully");
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.Error(ex, "Access denied during hardware scan");
            Application.Current.Dispatcher.Invoke(() =>
            {
                MessageBox.Show(
                    "Unable to access hardware information.\n\n" +
                    "Some system information requires administrator privileges.\n\n" +
                    "Showing available information instead.",
                    "Limited Access",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            });
            
            // Add basic fallback information
            AddFallbackInformation();
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error scanning hardware");
            Application.Current.Dispatcher.Invoke(() =>
            {
                MessageBox.Show(
                    $"Error scanning hardware:\n\n{ex.Message}\n\n" +
                    "Showing basic system information instead.",
                    "Scan Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            });
            
            // Add basic fallback information
            AddFallbackInformation();
        }
        finally
        {
            IsScanning = false;
        }
    }

    private void AddFallbackInformation()
    {
        try
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                // Add basic system info that doesn't require WMI
                HardwareItems.Add(new HardwareItem
                {
                    Icon = "Desktop",
                    Category = "Computer Name",
                    Details = Environment.MachineName
                });

                HardwareItems.Add(new HardwareItem
                {
                    Icon = "Monitor",
                    Category = "Operating System",
                    Details = $"{Environment.OSVersion.Platform} {Environment.OSVersion.Version}"
                });

                HardwareItems.Add(new HardwareItem
                {
                    Icon = "Chip",
                    Category = "Processor Cores",
                    Details = $"{Environment.ProcessorCount} logical processors"
                });

                HardwareItems.Add(new HardwareItem
                {
                    Icon = "Memory",
                    Category = "System Architecture",
                    Details = Environment.Is64BitOperatingSystem ? "64-bit" : "32-bit"
                });

                HardwareItems.Add(new HardwareItem
                {
                    Icon = "Account",
                    Category = "User Name",
                    Details = Environment.UserName
                });

                HardwareItems.Add(new HardwareItem
                {
                    Icon = "Folder",
                    Category = "System Directory",
                    Details = Environment.SystemDirectory
                });
            });
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error adding fallback information");
        }
    }

    private void GetOperatingSystemInfo()
    {
        try
        {
            var scope = new ManagementScope("\\\\.\\root\\cimv2");
            scope.Connect();
            
            var query = new ObjectQuery("SELECT * FROM Win32_OperatingSystem");
            using var searcher = new ManagementObjectSearcher(scope, query);
            
            foreach (ManagementObject obj in searcher.Get())
            {
                OsName = obj["Caption"]?.ToString() ?? "Unknown OS";
                var osArch = obj["OSArchitecture"]?.ToString() ?? "Unknown";
                OsArchitecture = osArch;
                break;
            }
        }
        catch (Exception ex)
        {
            _logger.Warning(ex, "Failed to get OS info");
            OsName = Environment.OSVersion.ToString();
            OsArchitecture = Environment.Is64BitOperatingSystem ? "64-bit" : "32-bit";
        }
    }

    private void GetProcessorInfo()
    {
        try
        {
            var scope = new ManagementScope("\\\\.\\root\\cimv2");
            scope.Connect();
            
            var query = new ObjectQuery("SELECT * FROM Win32_Processor");
            using var searcher = new ManagementObjectSearcher(scope, query);
            
            foreach (ManagementObject obj in searcher.Get())
            {
                var name = obj["Name"]?.ToString() ?? "Unknown CPU";
                var cores = obj["NumberOfCores"]?.ToString() ?? "?";
                var threads = obj["NumberOfLogicalProcessors"]?.ToString() ?? "?";
                
                Application.Current.Dispatcher.Invoke(() =>
                {
                    HardwareItems.Add(new HardwareItem
                    {
                        Icon = "Chip",
                        Category = "CPU",
                        Details = $"{name} ({cores} cores, {threads} threads)"
                    });
                });
                
                break; // Only first CPU
            }
        }
        catch (Exception ex)
        {
            _logger.Warning(ex, "Failed to get CPU info");
            Application.Current.Dispatcher.Invoke(() =>
            {
                HardwareItems.Add(new HardwareItem
                {
                    Icon = "Chip",
                    Category = "CPU",
                    Details = "Unable to detect"
                });
            });
        }
    }

    private void GetMotherboardInfo()
    {
        try
        {
            var scope = new ManagementScope("\\\\.\\root\\cimv2");
            scope.Connect();
            
            var query = new ObjectQuery("SELECT * FROM Win32_BaseBoard");
            using var searcher = new ManagementObjectSearcher(scope, query);
            
            foreach (ManagementObject obj in searcher.Get())
            {
                var manufacturer = obj["Manufacturer"]?.ToString() ?? "Unknown";
                var product = obj["Product"]?.ToString() ?? "Unknown";
                
                Application.Current.Dispatcher.Invoke(() =>
                {
                    HardwareItems.Add(new HardwareItem
                    {
                        Icon = "Memory",
                        Category = "Motherboard",
                        Details = $"{manufacturer} {product}"
                    });
                });
                
                break;
            }
        }
        catch (Exception ex)
        {
            _logger.Warning(ex, "Failed to get motherboard info");
            Application.Current.Dispatcher.Invoke(() =>
            {
                HardwareItems.Add(new HardwareItem
                {
                    Icon = "Memory",
                    Category = "Motherboard",
                    Details = "Unable to detect"
                });
            });
        }
    }

    private void GetGraphicsCardInfo()
    {
        try
        {
            var scope = new ManagementScope("\\\\.\\root\\cimv2");
            scope.Connect();
            
            var query = new ObjectQuery("SELECT * FROM Win32_VideoController");
            using var searcher = new ManagementObjectSearcher(scope, query);
            
            foreach (ManagementObject obj in searcher.Get())
            {
                var name = obj["Name"]?.ToString() ?? "Unknown GPU";
                var ram = obj["AdapterRAM"];
                var ramStr = "";
                
                if (ram != null && uint.TryParse(ram.ToString(), out uint ramBytes))
                {
                    var ramGB = ramBytes / (1024.0 * 1024.0 * 1024.0);
                    if (ramGB >= 1)
                        ramStr = $" ({ramGB:F1} GB)";
                }
                
                Application.Current.Dispatcher.Invoke(() =>
                {
                    HardwareItems.Add(new HardwareItem
                    {
                        Icon = "Video",
                        Category = "Graphics Card",
                        Details = $"{name}{ramStr}"
                    });
                });
            }
        }
        catch (Exception ex)
        {
            _logger.Warning(ex, "Failed to get graphics card info");
            Application.Current.Dispatcher.Invoke(() =>
            {
                HardwareItems.Add(new HardwareItem
                {
                    Icon = "Video",
                    Category = "Graphics Card",
                    Details = "Unable to detect"
                });
            });
        }
    }

    private void GetMemoryInfo()
    {
        try
        {
            long totalMemory = 0;
            var memoryModules = new List<string>();

            var scope = new ManagementScope("\\\\.\\root\\cimv2");
            scope.Connect();
            
            var query = new ObjectQuery("SELECT * FROM Win32_PhysicalMemory");
            using var searcher = new ManagementObjectSearcher(scope, query);
            
            foreach (ManagementObject obj in searcher.Get())
            {
                var capacity = obj["Capacity"];
                if (capacity != null && ulong.TryParse(capacity.ToString(), out ulong capacityBytes))
                {
                    totalMemory += (long)capacityBytes;
                    
                    var manufacturer = obj["Manufacturer"]?.ToString()?.Trim() ?? "";
                    var speed = obj["Speed"]?.ToString() ?? "";
                    var capacityGB = capacityBytes / (1024.0 * 1024.0 * 1024.0);
                    
                    memoryModules.Add($"{capacityGB:F0}GB {speed}MHz");
                }
            }

            var totalGB = totalMemory / (1024.0 * 1024.0 * 1024.0);
            var details = $"{totalGB:F0} GB Total";
            
            if (memoryModules.Count > 0)
            {
                details += $" ({string.Join(", ", memoryModules)})";
            }
            
            Application.Current.Dispatcher.Invoke(() =>
            {
                HardwareItems.Add(new HardwareItem
                {
                    Icon = "Memory",
                    Category = "Memory (RAM)",
                    Details = details
                });
            });
        }
        catch (Exception ex)
        {
            _logger.Warning(ex, "Failed to get memory info");
            Application.Current.Dispatcher.Invoke(() =>
            {
                HardwareItems.Add(new HardwareItem
                {
                    Icon = "Memory",
                    Category = "Memory (RAM)",
                    Details = "Unable to detect"
                });
            });
        }
    }

    private void GetDiskInfo()
    {
        try
        {
            var scope = new ManagementScope("\\\\.\\root\\cimv2");
            scope.Connect();
            
            var query = new ObjectQuery("SELECT * FROM Win32_DiskDrive");
            using var searcher = new ManagementObjectSearcher(scope, query);
            
            foreach (ManagementObject obj in searcher.Get())
            {
                var model = obj["Model"]?.ToString() ?? "Unknown Disk";
                var size = obj["Size"];
                var sizeStr = "";
                
                if (size != null && ulong.TryParse(size.ToString(), out ulong sizeBytes))
                {
                    var sizeGB = sizeBytes / (1024.0 * 1024.0 * 1024.0);
                    sizeStr = $" ({sizeGB:F2} GB)";
                }
                
                Application.Current.Dispatcher.Invoke(() =>
                {
                    HardwareItems.Add(new HardwareItem
                    {
                        Icon = "HarddiskRemove",
                        Category = "Hard Drive",
                        Details = $"{model}{sizeStr}"
                    });
                });
            }
        }
        catch (Exception ex)
        {
            _logger.Warning(ex, "Failed to get disk info");
            Application.Current.Dispatcher.Invoke(() =>
            {
                HardwareItems.Add(new HardwareItem
                {
                    Icon = "HarddiskRemove",
                    Category = "Hard Drive",
                    Details = "Unable to detect"
                });
            });
        }
    }

    private void GetMonitorInfo()
    {
        try
        {
            var scope = new ManagementScope("\\\\.\\root\\cimv2");
            scope.Connect();
            
            var query = new ObjectQuery("SELECT * FROM Win32_DesktopMonitor");
            using var searcher = new ManagementObjectSearcher(scope, query);
            var found = false;
            
            foreach (ManagementObject obj in searcher.Get())
            {
                var name = obj["Name"]?.ToString() ?? "Generic Monitor";
                
                Application.Current.Dispatcher.Invoke(() =>
                {
                    HardwareItems.Add(new HardwareItem
                    {
                        Icon = "Monitor",
                        Category = "Monitor",
                        Details = name
                    });
                });
                
                found = true;
            }

            if (!found)
            {
                // Fallback: try to get display information
                Application.Current.Dispatcher.Invoke(() =>
                {
                    HardwareItems.Add(new HardwareItem
                    {
                        Icon = "Monitor",
                        Category = "Monitor",
                        Details = "Generic PnP Monitor"
                    });
                });
            }
        }
        catch (Exception ex)
        {
            _logger.Warning(ex, "Failed to get monitor info");
            Application.Current.Dispatcher.Invoke(() =>
            {
                HardwareItems.Add(new HardwareItem
                {
                    Icon = "Monitor",
                    Category = "Monitor",
                    Details = "Unable to detect"
                });
            });
        }
    }

    private void GetSoundCardInfo()
    {
        try
        {
            var scope = new ManagementScope("\\\\.\\root\\cimv2");
            scope.Connect();
            
            var query = new ObjectQuery("SELECT * FROM Win32_SoundDevice");
            using var searcher = new ManagementObjectSearcher(scope, query);
            
            foreach (ManagementObject obj in searcher.Get())
            {
                var name = obj["Name"]?.ToString() ?? "Unknown Sound Device";
                
                Application.Current.Dispatcher.Invoke(() =>
                {
                    HardwareItems.Add(new HardwareItem
                    {
                        Icon = "VolumeHigh",
                        Category = "Sound Card",
                        Details = name
                    });
                });
            }
        }
        catch (Exception ex)
        {
            _logger.Warning(ex, "Failed to get sound card info");
            Application.Current.Dispatcher.Invoke(() =>
            {
                HardwareItems.Add(new HardwareItem
                {
                    Icon = "VolumeHigh",
                    Category = "Sound Card",
                    Details = "Unable to detect"
                });
            });
        }
    }

    private void GetNetworkCardInfo()
    {
        try
        {
            var scope = new ManagementScope("\\\\.\\root\\cimv2");
            scope.Connect();
            
            var query = new ObjectQuery("SELECT * FROM Win32_NetworkAdapter WHERE NetConnectionStatus = 2");
            using var searcher = new ManagementObjectSearcher(scope, query);
            
            foreach (ManagementObject obj in searcher.Get())
            {
                var name = obj["Name"]?.ToString() ?? "Unknown Network Adapter";
                var macAddress = obj["MACAddress"]?.ToString() ?? "";
                
                var details = name;
                if (!string.IsNullOrEmpty(macAddress))
                {
                    details += $" (MAC: {macAddress})";
                }
                
                Application.Current.Dispatcher.Invoke(() =>
                {
                    HardwareItems.Add(new HardwareItem
                    {
                        Icon = "Ethernet",
                        Category = "Network Adapter",
                        Details = details
                    });
                });
            }
        }
        catch (Exception ex)
        {
            _logger.Warning(ex, "Failed to get network card info");
            Application.Current.Dispatcher.Invoke(() =>
            {
                HardwareItems.Add(new HardwareItem
                {
                    Icon = "Ethernet",
                    Category = "Network Adapter",
                    Details = "Unable to detect"
                });
            });
        }
    }
}

public class HardwareItem
{
    public string Icon { get; set; } = "Chip";
    public string Category { get; set; } = "";
    public string Details { get; set; } = "";
}

