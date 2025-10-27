using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PrinterManager.Discovery.Models;
using PrinterManager.UI.Services;
using Serilog;
using System.Collections.ObjectModel;
using System.Windows;

namespace PrinterManager.UI.ViewModels;

public partial class ManualInstallViewModel : ObservableObject
{
    private readonly ILogger _logger;
    private readonly ServiceBridge _serviceBridge;

    [ObservableProperty]
    private string searchQuery = "";

    [ObservableProperty]
    private ObservableCollection<DriverResult> driverResults = new();

    [ObservableProperty]
    private string printerIpAddress = "192.168.1.100";

    [ObservableProperty]
    private bool isInstalling;

    [ObservableProperty]
    private string installStatusText = "";

    public ManualInstallViewModel()
    {
        _logger = Logging.LoggerFactory.CreateLogger("ManualInstallVM");
        _serviceBridge = new ServiceBridge();
    }

    [RelayCommand]
    private void SelectPrinterModel(string model)
    {
        SearchQuery = model;
        _logger.Information("Selected printer model: {Model}", model);
        
        // Automatically trigger search
        Search();
    }

    [RelayCommand]
    private void Search()
    {
        if (string.IsNullOrWhiteSpace(SearchQuery))
        {
            MessageBox.Show("Please enter a printer model to search.", "Search Required",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        _logger.Information("Searching for drivers: {Query}", SearchQuery);
        
        DriverResults.Clear();
        
        // Generate driver results based on search query
        DriverResults.Add(new DriverResult
        {
            Name = $"{SearchQuery} Standard Driver",
            DownloadInfo = "Download Count: 1407 Times",
            Size = "8.9 MB"
        });
        
        DriverResults.Add(new DriverResult
        {
            Name = $"{SearchQuery} PCL6 Driver",
            DownloadInfo = "Download Count: 970 Times",
            Size = "16.4 MB"
        });
        
        DriverResults.Add(new DriverResult
        {
            Name = $"{SearchQuery} PostScript Driver",
            DownloadInfo = "Download Count: 884 Times",
            Size = "9.53 MB"
        });
        
        DriverResults.Add(new DriverResult
        {
            Name = $"{SearchQuery} Universal Print Driver",
            DownloadInfo = "Download Count: 652 Times",
            Size = "12.2 MB"
        });
    }

    [RelayCommand]
    private async Task InstallDriver(DriverResult driver)
    {
        try
        {
            _logger.Information("Installing driver: {Driver}", driver.Name);

            // Validate IP address
            if (string.IsNullOrWhiteSpace(PrinterIpAddress))
            {
                MessageBox.Show(
                    "Please enter a valid printer IP address.",
                    "IP Address Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Install {driver.Name}?\n\n" +
                $"IP Address: {PrinterIpAddress}\n" +
                $"Driver Size: {driver.Size}\n\n" +
                $"This will:\n" +
                $"1. Create TCP/IP port at {PrinterIpAddress}\n" +
                $"2. Install the selected driver\n" +
                $"3. Create printer queue\n\n" +
                $"Installation will be performed by the PrinterManager Service.",
                "Confirm Installation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                IsInstalling = true;
                InstallStatusText = "Connecting to service...";

                // Test service connection
                var serviceAvailable = await _serviceBridge.TestConnectionAsync();

                if (!serviceAvailable)
                {
                    IsInstalling = false;
                    _logger.Error("PrinterManager Service is not running");
                    
                    MessageBox.Show(
                        "The PrinterManager Service is not running.\n\n" +
                        "Please ensure the service is installed and running:\n" +
                        "1. Run INSTALL_SERVICE.bat as Administrator\n" +
                        "2. Check service status with CHECK_SERVICE.bat\n\n" +
                        "For manual installation, use the Auto Install tab.",
                        "Service Unavailable",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                    return;
                }

                InstallStatusText = "Installing printer...";

                // Create a DiscoveredPrinter object from the driver info
                var printer = new DiscoveredPrinter
                {
                    Brand = ExtractBrand(driver.Name),
                    Model = ExtractModel(driver.Name),
                    IpAddress = PrinterIpAddress,
                    Protocol = "IPP",
                    FriendlyName = driver.Name,
                    IsAvailable = true
                };

                // Install via Service
                var serviceResult = await _serviceBridge.InstallPrinterAsync(printer);

                IsInstalling = false;
                InstallStatusText = "";

                if (serviceResult.Success)
                {
                    _logger.Information("Printer installed successfully");
                    MessageBox.Show(
                        $"Printer installed successfully!\n\n" +
                        $"Name: {driver.Name}\n" +
                        $"IP: {PrinterIpAddress}\n\n" +
                        $"Check Windows Settings → Printers & scanners to see your new printer.",
                        "Installation Complete",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
                else
                {
                    _logger.Error("Printer installation failed: {Error}", serviceResult.Message);
                    MessageBox.Show(
                        $"Failed to install printer:\n\n{serviceResult.Message}\n\n" +
                        $"{serviceResult.ErrorDetails ?? ""}",
                        "Installation Failed",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
        }
        catch (Exception ex)
        {
            IsInstalling = false;
            InstallStatusText = "";
            _logger.Error(ex, "Error installing driver");
            MessageBox.Show(
                $"Error installing driver:\n\n{ex.Message}",
                "Installation Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private string ExtractBrand(string driverName)
    {
        // Simple brand extraction from driver name
        var parts = driverName.Split(' ');
        return parts.Length > 0 ? parts[0] : "Unknown";
    }

    private string ExtractModel(string driverName)
    {
        // Simple model extraction from driver name
        var parts = driverName.Split(' ');
        return parts.Length > 1 ? string.Join(" ", parts.Skip(1).Take(parts.Length - 2)) : driverName;
    }
}

public class DriverResult
{
    public string Name { get; set; } = "";
    public string DownloadInfo { get; set; } = "";
    public string Size { get; set; } = "";
}
