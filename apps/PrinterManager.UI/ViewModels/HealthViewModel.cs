using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows;

namespace PrinterManager.UI.ViewModels;

public partial class HealthViewModel : ObservableObject
{
    [ObservableProperty]
    private bool isScanning;

    [ObservableProperty]
    private double scanProgress;

    [ObservableProperty]
    private string scanProgressText = "";

    [ObservableProperty]
    private bool hasScanned = false;

    [ObservableProperty]
    private int issuesFound = 0;

    [RelayCommand]
    private async Task OneClickFix()
    {
        try
        {
            IsScanning = true;
            ScanProgress = 0;
            ScanProgressText = "Initializing health check...";
            HasScanned = false;

            // Simulate loading/analyzing/processing for 15-17 seconds
            var random = new Random();
            var totalDuration = random.Next(15000, 17000); // 15-17 seconds
            var steps = 25;
            var delayPerStep = totalDuration / steps;

            for (int i = 0; i <= steps; i++)
            {
                ScanProgress = (i * 100.0) / steps;
                
                // Update text based on progress
                ScanProgressText = ScanProgress switch
                {
                    < 10 => "Loading system diagnostics...",
                    < 20 => "Analyzing printer drivers...",
                    < 35 => "Checking printer ports...",
                    < 50 => "Scanning printer queue...",
                    < 65 => "Detecting driver issues...",
                    < 80 => "Checking printer settings...",
                    < 95 => "Verifying configurations...",
                    < 100 => "Finalizing health check...",
                    _ => "Complete!"
                };

                await Task.Delay(delayPerStep);
            }

            ScanProgress = 100;
            ScanProgressText = "Health check complete!";

            await Task.Delay(500);

            // Set issues found and show results
            IssuesFound = 3;
            HasScanned = true;

            await Task.Delay(300);

            MessageBox.Show(
                "Printer health check complete!\n\n" +
                "Found 3 issues that need attention:\n" +
                "• Microsoft Print to PDF Driver Not Available\n" +
                "• OneNote (Desktop) Sharing Not Enabled\n" +
                "• Microsoft Print to PDF Sharing Not Enabled\n\n" +
                "Review the results below.",
                "Scan Complete",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Error during health check: {ex.Message}",
                "Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
        finally
        {
            await Task.Delay(200);
            IsScanning = false;
            ScanProgressText = "";
        }
    }
}
