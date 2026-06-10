using System;
using System.Collections.Generic;
using System.Linq;
using Vienna.DTOs;

namespace Vienna.EventArgs;

/// <summary>
/// Event arguments for message received events.
/// </summary>
public class MessageReceivedEventArgs : System.EventArgs
{
    /// <summary>
    /// Initializes a new instance of the MessageReceivedEventArgs class with content blocks.
    /// </summary>
    /// <param name="contentBlocks">The message content blocks.</param>
    /// <param name="messageType">The message type (e.g., "ai_agent", "human_agent").</param>
    public MessageReceivedEventArgs(List<ContentBlockDto> contentBlocks, string messageType)
    {
        ContentBlocks = contentBlocks ?? new List<ContentBlockDto>();
        MessageType = messageType;
        Timestamp = DateTime.UtcNow;

        // Generate combined text content for backward compatibility
        Content = string.Join("\n", contentBlocks?.Where(c => c.Type == "text").Select(c => c.Text ?? "") ?? Enumerable.Empty<string>());
    }

    /// <summary>
    /// Initializes a new instance of the MessageReceivedEventArgs class with string content (legacy).
    /// </summary>
    /// <param name="content">The message content as string.</param>
    /// <param name="messageType">The message type (e.g., "ai_agent", "human_agent").</param>
    public MessageReceivedEventArgs(string content, string messageType)
    {
        Content = content;
        MessageType = messageType;
        Timestamp = DateTime.UtcNow;

        // Create a single text content block for consistency
        ContentBlocks = new List<ContentBlockDto>
        {
            new ContentBlockDto { Type = "text", Text = content }
        };
    }

    /// <summary>
    /// Gets the message content blocks (structured format).
    /// </summary>
    public List<ContentBlockDto> ContentBlocks { get; }

    /// <summary>
    /// Gets the message content as plain text (combined from all text blocks).
    /// </summary>
    public string Content { get; }

    /// <summary>
    /// Gets the message type (e.g., "ai_agent", "human_agent").
    /// </summary>
    public string MessageType { get; }

    /// <summary>
    /// Gets the timestamp when the message was received.
    /// </summary>
    public DateTime Timestamp { get; }
}

/// <summary>
/// Event arguments for action received events.
/// </summary>
public class ActionReceivedEventArgs : System.EventArgs
{
    /// <summary>
    /// Gets the action ID.
    /// </summary>
    public string ActionId { get; }

    /// <summary>
    /// Gets the action data.
    /// </summary>
    public object? Data { get; }

    /// <summary>
    /// Gets the timestamp when the action was received.
    /// </summary>
    public DateTime Timestamp { get; }

    /// <summary>
    /// Initializes a new instance of the ActionReceivedEventArgs class.
    /// </summary>
    public ActionReceivedEventArgs(string actionId, object? data)
    {
        ActionId = actionId;
        Data = data;
        Timestamp = DateTime.UtcNow;
    }
}

/// <summary>
/// Event arguments for live chat events.
/// </summary>
public class LiveChatEventArgs : System.EventArgs
{
    /// <summary>
    /// Gets the event type.
    /// </summary>
    public string EventType { get; }

    /// <summary>
    /// Gets the event payload.
    /// </summary>
    public object? Payload { get; }

    /// <summary>
    /// Gets the timestamp when the event occurred.
    /// </summary>
    public DateTime Timestamp { get; }

    /// <summary>
    /// Initializes a new instance of the LiveChatEventArgs class.
    /// </summary>
    public LiveChatEventArgs(string eventType, object? payload)
    {
        EventType = eventType;
        Payload = payload;
        Timestamp = DateTime.UtcNow;
    }
}

/// <summary>
/// Event arguments for conversation ended events.
/// </summary>
public class ConversationEndedEventArgs : System.EventArgs
{
    /// <summary>
    /// Gets the conversation ID.
    /// </summary>
    public string ConversationId { get; }

    /// <summary>
    /// Gets the reason for ending.
    /// </summary>
    public string? Reason { get; }

    /// <summary>
    /// Gets the timestamp when the conversation ended.
    /// </summary>
    public DateTime Timestamp { get; }

    /// <summary>
    /// Initializes a new instance of the ConversationEndedEventArgs class.
    /// </summary>
    public ConversationEndedEventArgs(string conversationId, string? reason = null)
    {
        ConversationId = conversationId;
        Reason = reason;
        Timestamp = DateTime.UtcNow;
    }
}

/// <summary>
/// Event arguments for conversation update events.
/// </summary>
public class ConversationUpdatedEventArgs : System.EventArgs
{
    /// <summary>
    /// Gets the update type (e.g., "metadata_changed", "status_changed", "participant_joined").
    /// </summary>
    public string UpdateType { get; }

    /// <summary>
    /// Gets the conversation ID.
    /// </summary>
    public string ConversationId { get; }

    /// <summary>
    /// Gets the update data/payload.
    /// </summary>
    public object? Data { get; }

    /// <summary>
    /// Gets the timestamp when the update occurred.
    /// </summary>
    public DateTime Timestamp { get; }

    /// <summary>
    /// Initializes a new instance of the ConversationUpdatedEventArgs class.
    /// </summary>
    public ConversationUpdatedEventArgs(string updateType, string conversationId, object? data = null)
    {
        UpdateType = updateType;
        ConversationId = conversationId;
        Data = data;
        Timestamp = DateTime.UtcNow;
    }
}
