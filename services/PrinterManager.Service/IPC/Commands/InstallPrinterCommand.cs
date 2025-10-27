namespace PrinterManager.Service.IPC.Commands;

/// <summary>
/// Command to install a printer
/// </summary>
public class InstallPrinterCommand : CommandBase
{
    public InstallPrinterCommand()
    {
        CommandType = "InstallPrinter";
    }

    /// <summary>
    /// Printer name to display in Windows
    /// </summary>
    public string PrinterName { get; set; } = string.Empty;

    /// <summary>
    /// IP address of the printer
    /// </summary>
    public string IpAddress { get; set; } = string.Empty;

    /// <summary>
    /// Port name (e.g., "IP_192.168.1.100")
    /// </summary>
    public string PortName { get; set; } = string.Empty;

    /// <summary>
    /// Driver name to use (e.g., "Microsoft IPP Class Driver")
    /// </summary>
    public string DriverName { get; set; } = string.Empty;

    /// <summary>
    /// Optional: Path to INF file for OEM drivers
    /// </summary>
    public string? InfPath { get; set; }

    /// <summary>
    /// Protocol used (WSD, IPP, etc.)
    /// </summary>
    public string Protocol { get; set; } = "WSD";
}
