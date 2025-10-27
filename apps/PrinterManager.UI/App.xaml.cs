using System.Windows;

namespace PrinterManager.UI;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        
        // Initialize logging
        var logger = Logging.LoggerFactory.CreateLogger("UI");
        logger.Information("PrinterManager UI starting...");
    }
}
