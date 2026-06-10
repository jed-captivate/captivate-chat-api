namespace Vienna.Models;

/// <summary>
/// Represents a user in the chat system.
/// </summary>
public class User
{
    /// <summary>
    /// Unique identifier for the user.
    /// </summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Display name of the user.
    /// </summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// Optional email address.
    /// </summary>
    public string? Email { get; set; }
}
