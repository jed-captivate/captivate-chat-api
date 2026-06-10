using System.Text.Json;
using System.Text.Json.Serialization;

namespace Vienna.DTOs;

/// <summary>
/// Response DTO for getting conversation transcript.
/// </summary>
public class GetTranscriptResponseDto
{
    /// <summary>
    /// Gets or sets the conversation ID.
    /// </summary>
    [JsonPropertyName("conversation_id")]
    public string ConversationId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the transcript messages.
    /// </summary>
    [JsonPropertyName("transcript")]
    public List<TranscriptMessageDto> Transcript { get; set; } = new();
}

/// <summary>
/// Individual transcript message DTO.
/// Handles both user messages (messages = array) and bot messages (messages = object with nested array).
/// </summary>
public class TranscriptMessageDto
{
    /// <summary>
    /// Gets or sets the message ID.
    /// </summary>
    [JsonPropertyName("message_id")]
    public string? MessageId { get; set; }

    /// <summary>
    /// Gets or sets the sender type (e.g., "user", "bot", "agent").
    /// API returns "from" field.
    /// </summary>
    [JsonPropertyName("from")]
    public string SenderType { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the raw messages field (can be array or object).
    /// </summary>
    [JsonPropertyName("messages")]
    public object? MessagesRaw { get; set; }

    /// <summary>
    /// Gets or sets the created at timestamp.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public string? CreatedAt { get; set; }

    /// <summary>
    /// Gets or sets the message timestamp.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public long? Timestamp { get; set; }

    /// <summary>
    /// Gets or sets the files attached to the message.
    /// </summary>
    [JsonPropertyName("files")]
    public List<FileMessageItemDto>? Files { get; set; }

    /// <summary>
    /// Gets or sets the channel name.
    /// </summary>
    [JsonPropertyName("channelName")]
    public string? ChannelName { get; set; }

    /// <summary>
    /// Gets or sets the chatbot name.
    /// </summary>
    [JsonPropertyName("chatbotName")]
    public string? ChatbotName { get; set; }

    /// <summary>
    /// Gets or sets additional metadata.
    /// </summary>
    [JsonPropertyName("metadata")]
    public Dictionary<string, object>? Metadata { get; set; }

    /// <summary>
    /// Gets the role (alias for SenderType for convenience).
    /// </summary>
    [JsonIgnore]
    public string Role => SenderType;

    /// <summary>
    /// Gets the parsed content blocks from the messages field.
    /// Handles both user format (direct array) and bot format (nested object).
    /// </summary>
    [JsonIgnore]
    public List<ContentBlockDto> Messages
    {
        get
        {
            if (MessagesRaw == null)
                return new List<ContentBlockDto>();

            try
            {
                var json = JsonSerializer.Serialize(MessagesRaw);

                // Try to deserialize as direct array first (user messages)
                try
                {
                    var directArray = JsonSerializer.Deserialize<List<ContentBlockDto>>(json);
                    if (directArray != null)
                        return directArray;
                }
                catch
                {
                    // Not a direct array, try nested object format (bot messages)
                }

                // Try nested object format
                var dict = JsonSerializer.Deserialize<Dictionary<string, object>>(json);
                if (dict != null && dict.ContainsKey("messages"))
                {
                    var messagesJson = JsonSerializer.Serialize(dict["messages"]);
                    var nestedArray = JsonSerializer.Deserialize<List<ContentBlockDto>>(messagesJson);
                    if (nestedArray != null)
                        return nestedArray;
                }

                return new List<ContentBlockDto>();
            }
            catch
            {
                return new List<ContentBlockDto>();
            }
        }
    }

    /// <summary>
    /// Gets the combined content as plain text from all message blocks.
    /// </summary>
    [JsonIgnore]
    public string Content
    {
        get
        {
            var messages = Messages;
            if (messages.Count == 0)
                return string.Empty;

            return string.Join("\n", messages
                .Where(m => m.Type == "text")
                .Select(m => m.Text ?? string.Empty));
        }
    }
}
