namespace PrinterManager.Service.IPC.Commands;

/// <summary>
/// Base class for all IPC commands
/// </summary>
public abstract class CommandBase
{
    /// <summary>
    /// Unique identifier for this command execution
    /// </summary>
    public string CommandId { get; set; } = Guid.NewGuid().ToString();

    /// <summary>
    /// Type of command (Install, Update, Health, etc.)
    /// </summary>
    public string CommandType { get; set; } = string.Empty;

    /// <summary>
    /// Timestamp when command was created
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
