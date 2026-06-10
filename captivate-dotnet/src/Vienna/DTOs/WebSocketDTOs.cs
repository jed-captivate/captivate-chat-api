using System.Text.Json.Serialization;

namespace Vienna.DTOs;

/// <summary>
/// WebSocket message wrapper DTO.
/// </summary>
public class WebSocketMessageDto
{
    /// <summary>
    /// Gets or sets the event.
    /// </summary>
    [JsonPropertyName("event")]
    public WebSocketEventDto? Event { get; set; }
}

/// <summary>
/// WebSocket event DTO.
/// </summary>
public class WebSocketEventDto
{
    /// <summary>
    /// Gets or sets the event type.
    /// </summary>
    [JsonPropertyName("event_type")]
    public string EventType { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the event payload.
    /// </summary>
    [JsonPropertyName("event_payload")]
    public Dictionary<string, object>? EventPayload { get; set; }
}

/// <summary>
/// Socket connected event payload DTO.
/// </summary>
public class SocketConnectedDto
{
    /// <summary>
    /// Gets or sets the socket ID.
    /// </summary>
    [JsonPropertyName("socket_id")]
    public string SocketId { get; set; } = string.Empty;
}

/// <summary>
/// Conversation start success event payload DTO.
/// </summary>
public class ConversationStartSuccessDto
{
    /// <summary>
    /// Gets or sets the conversation ID.
    /// </summary>
    [JsonPropertyName("conversation_id")]
    public string ConversationId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the user ID.
    /// </summary>
    [JsonPropertyName("userId")]
    public string? UserId { get; set; }

    /// <summary>
    /// Gets or sets the metadata.
    /// </summary>
    [JsonPropertyName("metadata")]
    public Dictionary<string, object>? Metadata { get; set; }
}

/// <summary>
/// Content block DTO for messages.
/// Matches TypeScript: { type: 'text', text: string } or other content types.
/// </summary>
public class ContentBlockDto
{
    /// <summary>
    /// Gets or sets the content type (e.g., "text", "image", "file").
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the text content (for text type).
    /// </summary>
    [JsonPropertyName("text")]
    public string? Text { get; set; }

    /// <summary>
    /// Gets or sets the URL (for image/file types).
    /// </summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }

    /// <summary>
    /// Gets or sets additional properties for extensibility.
    /// </summary>
    [JsonExtensionData]
    public Dictionary<string, object>? AdditionalProperties { get; set; }
}

/// <summary>
/// Bot information DTO.
/// </summary>
public class BotInfoDto
{
    /// <summary>
    /// Gets or sets the bot ID.
    /// </summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the bot name.
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

/// <summary>
/// Bot message event payload DTO.
/// Matches API response: { type: "message_create", bot: {...}, content: [{type: "text", text: "..."}] }
/// </summary>
public class BotMessageDto
{
    /// <summary>
    /// Gets or sets the message type (e.g., "message_create").
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the bot information.
    /// </summary>
    [JsonPropertyName("bot")]
    public BotInfoDto? Bot { get; set; }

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
    /// Gets or sets the message ID.
    /// </summary>
    [JsonPropertyName("message_id")]
    public string? MessageId { get; set; }

    /// <summary>
    /// Gets or sets the timestamp.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public long? Timestamp { get; set; }
}

/// <summary>
/// General error event payload DTO.
/// </summary>
public class GeneralErrorDto
{
    /// <summary>
    /// Gets or sets the conversation ID.
    /// </summary>
    [JsonPropertyName("conversation_id")]
    public string? ConversationId { get; set; }

    /// <summary>
    /// Gets or sets the error code.
    /// </summary>
    [JsonPropertyName("error_code")]
    public string ErrorCode { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the error description.
    /// </summary>
    [JsonPropertyName("error_desc")]
    public string ErrorDescription { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the message link for large messages (error code 413).
    /// </summary>
    [JsonPropertyName("message_link")]
    public string? MessageLink { get; set; }

    /// <summary>
    /// Gets the error message (alias for ErrorDescription for convenience).
    /// </summary>
    [JsonIgnore]
    public string Message => ErrorDescription;
}
