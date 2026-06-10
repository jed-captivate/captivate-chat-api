using System.Text.Json.Serialization;

namespace Vienna.DTOs;

/// <summary>
/// Request DTO for sending an action.
/// </summary>
public class SendActionRequestDto
{
    /// <summary>
    /// Gets or sets the action type.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "normal";

    /// <summary>
    /// Gets or sets the action ID.
    /// </summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the action data.
    /// </summary>
    [JsonPropertyName("data")]
    public Dictionary<string, object>? Data { get; set; }

    /// <summary>
    /// Gets or sets the conversation ID.
    /// </summary>
    [JsonPropertyName("conversation_id")]
    public string ConversationId { get; set; } = string.Empty;
}

/// <summary>
/// Action received from server DTO.
/// </summary>
public class ActionReceivedDto
{
    /// <summary>
    /// Gets or sets the action ID.
    /// </summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the action data.
    /// </summary>
    [JsonPropertyName("data")]
    public Dictionary<string, object>? Data { get; set; }

    /// <summary>
    /// Gets or sets the conversation ID.
    /// </summary>
    [JsonPropertyName("conversation_id")]
    public string? ConversationId { get; set; }
}
