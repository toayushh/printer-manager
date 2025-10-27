namespace PrinterManager.Service.IPC.Commands;

/// <summary>
/// Result of a command execution
/// </summary>
public class CommandResult
{
    /// <summary>
    /// ID of the command this result is for
    /// </summary>
    public string CommandId { get; set; } = string.Empty;

    /// <summary>
    /// Whether the command succeeded
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Result message
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Detailed error message if failed
    /// </summary>
    public string? ErrorDetails { get; set; }

    /// <summary>
    /// Additional data returned from command
    /// </summary>
    public Dictionary<string, object>? Data { get; set; }

    /// <summary>
    /// Timestamp when result was created
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public static CommandResult CreateSuccess(string commandId, string message, Dictionary<string, object>? data = null)
    {
        return new CommandResult
        {
            CommandId = commandId,
            Success = true,
            Message = message,
            Data = data
        };
    }

    public static CommandResult CreateError(string commandId, string message, string? errorDetails = null)
    {
        return new CommandResult
        {
            CommandId = commandId,
            Success = false,
            Message = message,
            ErrorDetails = errorDetails
        };
    }
}
