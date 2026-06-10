using System.Text.Json.Serialization;

namespace Vienna.DTOs;

/// <summary>
/// Request DTO for requesting live chat.
/// </summary>
public class RequestLiveChatRequestDto
{
    /// <summary>
    /// Gets or sets the conversation ID.
    /// </summary>
    [JsonPropertyName("conversation_id")]
    public string ConversationId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the client message ID.
    /// </summary>
    [JsonPropertyName("client_msg_id")]
    public string ClientMessageId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets optional metadata for the live chat request.
    /// </summary>
    [JsonPropertyName("metadata")]
    public Dictionary<string, object>? Metadata { get; set; }
}

/// <summary>
/// Live chat event payload DTO.
/// </summary>
public class LiveChatEventDto
{
    /// <summary>
    /// Gets or sets the event type.
    /// </summary>
    [JsonPropertyName("event_type")]
    public string EventType { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the conversation ID.
    /// </summary>
    [JsonPropertyName("conversation_id")]
    public string? ConversationId { get; set; }

    /// <summary>
    /// Gets or sets additional event data.
    /// </summary>
    [JsonPropertyName("data")]
    public Dictionary<string, object>? Data { get; set; }
}

/// <summary>
/// Live chat message DTO.
/// Matches API response structure with content blocks.
/// </summary>
public class LiveChatMessageDto
{
    /// <summary>
    /// Gets or sets the message type.
    /// </summary>
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    /// <summary>
    /// Gets or sets the message content blocks.
    /// </summary>
    [JsonPropertyName("content")]
    public List<ContentBlockDto> Content { get; set; } = new();

    /// <summary>
    /// Gets or sets the conversation ID.
    /// </summary>
    [JsonPropertyName("conversation_id")]
    public string? ConversationId { get; set; }

    /// <summary>
    /// Gets or sets the message timestamp.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public long? Timestamp { get; set; }

    /// <summary>
    /// Gets or sets the sender information.
    /// </summary>
    [JsonPropertyName("sender")]
    public Dictionary<string, object>? Sender { get; set; }
}
