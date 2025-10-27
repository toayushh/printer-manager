namespace PrinterManager.Discovery.Models;

/// <summary>
/// Represents a printer discovered on the network.
/// </summary>
public class DiscoveredPrinter
{
    /// <summary>
    /// Printer manufacturer/brand (e.g., "HP", "Canon", "Epson")
    /// </summary>
    public string Brand { get; set; } = string.Empty;

    /// <summary>
    /// Printer model name (e.g., "LaserJet Pro M404dn")
    /// </summary>
    public string Model { get; set; } = string.Empty;

    /// <summary>
    /// IP address if resolvable, otherwise empty
    /// </summary>
    public string IpAddress { get; set; } = string.Empty;

    /// <summary>
    /// Discovery protocol used (WSD, IPP, etc.)
    /// </summary>
    public string Protocol { get; set; } = string.Empty;

    /// <summary>
    /// Unique device ID from Windows
    /// </summary>
    public string DeviceId { get; set; } = string.Empty;

    /// <summary>
    /// Friendly name of the printer
    /// </summary>
    public string FriendlyName { get; set; } = string.Empty;

    /// <summary>
    /// Whether the printer is currently available
    /// </summary>
    public bool IsAvailable { get; set; } = true;

    public override string ToString()
    {
        return $"{Brand} {Model} ({Protocol}) - {IpAddress}";
    }
}
