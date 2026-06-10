using System;

namespace Vienna.Models;

/// <summary>
/// Represents a chat message.
/// </summary>
public class Message
{
    /// <summary>
    /// Unique identifier for the message.
    /// </summary>
    public string MessageId { get; set; } = string.Empty;

    /// <summary>
    /// The conversation this message belongs to.
    /// </summary>
    public string ConversationId { get; set; } = string.Empty;

    /// <summary>
    /// The user ID of the sender.
    /// </summary>
    public string SenderId { get; set; } = string.Empty;

    /// <summary>
    /// The display name of the sender (optional).
    /// </summary>
    public string? SenderName { get; set; }

    /// <summary>
    /// The message content.
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// The timestamp when the message was sent.
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
