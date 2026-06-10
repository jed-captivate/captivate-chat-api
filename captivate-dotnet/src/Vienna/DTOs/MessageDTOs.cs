using System.Text.Json.Serialization;

namespace Vienna.DTOs;

/// <summary>
/// Base event wrapper for WebSocket/HTTP communication.
/// </summary>
public class EventMessageDto
{
    /// <summary>
    /// Gets or sets the action type.
    /// </summary>
    [JsonPropertyName("action")]
    public string Action { get; set; } = "sendMessage";

    /// <summary>
    /// Gets or sets the event details.
    /// </summary>
    [JsonPropertyName("event")]
    public EventDto Event { get; set; } = new();
}

/// <summary>
/// Event details container.
/// </summary>
public class EventDto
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
    public object? EventPayload { get; set; }

    /// <summary>
    /// Gets or sets the socket ID for HTTP requests.
    /// </summary>
    [JsonPropertyName("socket_id")]
    public string? SocketId { get; set; }
}

/// <summary>
/// Request DTO for creating a new conversation.
/// </summary>
public class CreateConversationRequestDto
{
    /// <summary>
    /// Gets or sets the user ID.
    /// </summary>
    [JsonPropertyName("userId")]
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the user basic information.
    /// </summary>
    [JsonPropertyName("userBasicInfo")]
    public Dictionary<string, object>? UserBasicInfo { get; set; }

    /// <summary>
    /// Gets or sets the conversation metadata.
    /// </summary>
    [JsonPropertyName("metadata")]
    public Dictionary<string, object>? Metadata { get; set; }
}

/// <summary>
/// Request DTO for sending a user message.
/// </summary>
public class SendMessageRequestDto
{
    /// <summary>
    /// Gets or sets the message type.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "message_create";

    /// <summary>
    /// Gets or sets the client message ID.
    /// </summary>
    [JsonPropertyName("client_msg_id")]
    public string ClientMessageId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the conversation ID.
    /// </summary>
    [JsonPropertyName("conversation_id")]
    public string ConversationId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the message content.
    /// </summary>
    [JsonPropertyName("content")]
    public object Content { get; set; } = new { };
}

/// <summary>
/// Message content for text messages.
/// </summary>
public class TextMessageContentDto
{
    /// <summary>
    /// Gets or sets the content type.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "text";

    /// <summary>
    /// Gets or sets the text content.
    /// </summary>
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;
}

/// <summary>
/// Message content for file messages.
/// </summary>
public class FileMessageContentDto
{
    /// <summary>
    /// Gets or sets the content type.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "files";

    /// <summary>
    /// Gets or sets the files array.
    /// </summary>
    [JsonPropertyName("files")]
    public List<FileMessageItemDto> Files { get; set; } = new();
}

/// <summary>
/// Individual file item in a message.
/// </summary>
public class FileMessageItemDto
{
    /// <summary>
    /// Gets or sets the filename.
    /// </summary>
    [JsonPropertyName("filename")]
    public string Filename { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the file type (MIME type).
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the file URL (when storage is false).
    /// </summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }

    /// <summary>
    /// Gets or sets the storage information (when storage is true).
    /// </summary>
    [JsonPropertyName("storage")]
    public FileStorageDto? Storage { get; set; }

    /// <summary>
    /// Gets or sets the text content extracted from the file.
    /// </summary>
    [JsonPropertyName("textContent")]
    public FileTextContentDto TextContent { get; set; } = new();
}

/// <summary>
/// File storage information DTO.
/// </summary>
public class FileStorageDto
{
    /// <summary>
    /// Gets or sets the file key.
    /// </summary>
    [JsonPropertyName("fileKey")]
    public string FileKey { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the presigned URL.
    /// </summary>
    [JsonPropertyName("presignedUrl")]
    public string PresignedUrl { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the expiration time in seconds.
    /// </summary>
    [JsonPropertyName("expiresIn")]
    public int ExpiresIn { get; set; }

    /// <summary>
    /// Gets or sets the file size in bytes.
    /// </summary>
    [JsonPropertyName("fileSize")]
    public long FileSize { get; set; }

    /// <summary>
    /// Gets or sets the processing time in milliseconds.
    /// </summary>
    [JsonPropertyName("processingTime")]
    public double ProcessingTime { get; set; }
}

/// <summary>
/// File text content DTO.
/// </summary>
public class FileTextContentDto
{
    /// <summary>
    /// Gets or sets the content type.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "file_content";

    /// <summary>
    /// Gets or sets the extracted text.
    /// </summary>
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the file metadata.
    /// </summary>
    [JsonPropertyName("metadata")]
    public FileMetadataDto Metadata { get; set; } = new();
}

/// <summary>
/// File metadata DTO.
/// </summary>
public class FileMetadataDto
{
    /// <summary>
    /// Gets or sets the source.
    /// </summary>
    [JsonPropertyName("source")]
    public string Source { get; set; } = "file_attachment";

    /// <summary>
    /// Gets or sets the original filename.
    /// </summary>
    [JsonPropertyName("originalFileName")]
    public string OriginalFileName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the storage type.
    /// </summary>
    [JsonPropertyName("storageType")]
    public string? StorageType { get; set; }
}
