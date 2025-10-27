using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PrinterManager.UI.Services;
using Serilog;
using System;
using System.Windows;

namespace PrinterManager.UI.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly ServiceBridge _serviceBridge;
    private readonly ILogger _logger;

    [ObservableProperty]
    private object? currentPage;

    [ObservableProperty]
    private bool isServiceConnected;

    [ObservableProperty]
    private string serviceStatusText = "Checking service...";

    [ObservableProperty]
    private string serviceStatusColor = "#FFA500"; // Orange

    public MainViewModel()
    {
        _logger = Logging.LoggerFactory.CreateLogger("MainViewModel");
        _serviceBridge = new ServiceBridge();
        
        CurrentPage = new Views.AutoInstallPage();
        
        // Check service connection on startup
        _ = CheckServiceConnectionAsync();
    }

    [RelayCommand]
    private void Navigate(string pageName)
    {
        try
        {
            CurrentPage = pageName switch
            {
                "AutoInstall" => new Views.AutoInstallPage(),
                "ManualInstall" => new Views.ManualInstallPage(),
                "Health" => new Views.HealthPage(),
                "HardwareInfo" => new Views.HardwareInfoPage(),
                "About" => new Views.AboutPage(),
                _ => CurrentPage
            };
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error navigating to {pageName}: {ex.Message}", "Navigation Error", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async Task CheckServiceConnectionAsync()
    {
        try
        {
            _logger.Information("Checking PrinterManager Service connection...");
            
            var isConnected = await _serviceBridge.TestConnectionAsync();
            
            IsServiceConnected = isConnected;
            
            if (isConnected)
            {
                ServiceStatusText = "Service Connected";
                ServiceStatusColor = "#4CAF50"; // Green
                _logger.Information("Successfully connected to PrinterManager Service");
            }
            else
            {
                ServiceStatusText = "Service Unavailable";
                ServiceStatusColor = "#F44336"; // Red
                _logger.Warning("PrinterManager Service is not running");
                
                // Don't show popup on startup - just log the warning
                // Users can still use the application with direct PowerShell execution
            }
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error checking service connection");
            ServiceStatusText = "Service Check Failed";
            ServiceStatusColor = "#F44336"; // Red
            IsServiceConnected = false;
        }
    }

    [RelayCommand]
    private async Task RefreshServiceStatus()
    {
        ServiceStatusText = "Checking...";
        ServiceStatusColor = "#FFA500"; // Orange
        await CheckServiceConnectionAsync();
    }
}
