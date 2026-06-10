using System.Text.Json.Serialization;

namespace Vienna.DTOs;

/// <summary>
/// Request DTO for getting user conversations.
/// </summary>
public class GetUserConversationsRequestDto
{
    /// <summary>
    /// Gets or sets the user ID.
    /// </summary>
    [JsonPropertyName("userId")]
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the filter criteria.
    /// </summary>
    [JsonPropertyName("filter")]
    public Dictionary<string, object>? Filter { get; set; }

    /// <summary>
    /// Gets or sets the search criteria.
    /// </summary>
    [JsonPropertyName("search")]
    public Dictionary<string, object>? Search { get; set; }

    /// <summary>
    /// Gets or sets the pagination options.
    /// </summary>
    [JsonPropertyName("pagination")]
    public PaginationRequestDto? Pagination { get; set; }

    /// <summary>
    /// Gets or sets the API keys for multi-tenant scenarios.
    /// </summary>
    [JsonPropertyName("apiKeys")]
    public List<string>? ApiKeys { get; set; }
}

/// <summary>
/// Pagination request DTO.
/// </summary>
public class PaginationRequestDto
{
    /// <summary>
    /// Gets or sets the page number.
    /// </summary>
    [JsonPropertyName("page")]
    public int? Page { get; set; }

    /// <summary>
    /// Gets or sets the page size limit.
    /// </summary>
    [JsonPropertyName("limit")]
    public int? Limit { get; set; }
}

/// <summary>
/// Response DTO for getting user conversations.
/// </summary>
public class GetUserConversationsResponseDto
{
    /// <summary>
    /// Gets or sets the list of conversations.
    /// </summary>
    [JsonPropertyName("conversations")]
    public List<ConversationInfoDto> Conversations { get; set; } = new();

    /// <summary>
    /// Gets or sets the pagination information.
    /// </summary>
    [JsonPropertyName("pagination")]
    public PaginationResponseDto? Pagination { get; set; }
}

/// <summary>
/// Individual conversation information DTO.
/// </summary>
public class ConversationInfoDto
{
    /// <summary>
    /// Gets or sets the conversation ID.
    /// </summary>
    [JsonPropertyName("conversation_id")]
    public string ConversationId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the conversation metadata.
    /// </summary>
    [JsonPropertyName("metadata")]
    public Dictionary<string, object>? Metadata { get; set; }

    /// <summary>
    /// Gets or sets the API key associated with the conversation (for multi-tenant scenarios).
    /// </summary>
    [JsonPropertyName("apiKey")]
    public string? ApiKey { get; set; }
}

/// <summary>
/// Pagination response DTO.
/// </summary>
public class PaginationResponseDto
{
    /// <summary>
    /// Gets or sets whether there is a next page.
    /// </summary>
    [JsonPropertyName("hasNextPage")]
    public bool HasNextPage { get; set; }

    /// <summary>
    /// Gets or sets whether there is a previous page.
    /// </summary>
    [JsonPropertyName("hasPrevPage")]
    public bool HasPrevPage { get; set; }

    /// <summary>
    /// Gets or sets the current page number.
    /// </summary>
    [JsonPropertyName("page")]
    public int Page { get; set; }

    /// <summary>
    /// Gets or sets the page size.
    /// </summary>
    [JsonPropertyName("pageSize")]
    public int PageSize { get; set; }

    /// <summary>
    /// Gets or sets the total number of items.
    /// </summary>
    [JsonPropertyName("total")]
    public int Total { get; set; }

    /// <summary>
    /// Gets or sets the total number of pages.
    /// </summary>
    [JsonPropertyName("totalPages")]
    public int TotalPages { get; set; }

    /// <summary>
    /// Gets whether there is a next page (alias for HasNextPage for consistency).
    /// </summary>
    [JsonIgnore]
    public bool HasNext => HasNextPage;

    /// <summary>
    /// Gets whether there is a previous page (alias for HasPrevPage for consistency).
    /// </summary>
    [JsonIgnore]
    public bool HasPrevious => HasPrevPage;
}

/// <summary>
/// Request DTO for setting conversation metadata.
/// </summary>
public class SetMetadataRequestDto
{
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
    /// Gets or sets the metadata to set.
    /// </summary>
    [JsonPropertyName("metadata")]
    public Dictionary<string, object> Metadata { get; set; } = new();
}

/// <summary>
/// Request DTO for deleting user conversations.
/// </summary>
public class DeleteUserConversationsRequestDto
{
    /// <summary>
    /// Gets or sets the user ID.
    /// </summary>
    [JsonPropertyName("userId")]
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the list of conversation IDs to delete.
    /// </summary>
    [JsonPropertyName("conversationIds")]
    public List<string> ConversationIds { get; set; } = new();

    /// <summary>
    /// Gets or sets whether to perform a hard delete (true) or soft delete (false).
    /// </summary>
    [JsonPropertyName("hardDelete")]
    public bool HardDelete { get; set; } = false;

    /// <summary>
    /// Gets or sets whether to perform a soft delete (deprecated, use HardDelete instead).
    /// </summary>
    [JsonPropertyName("softDelete")]
    public bool SoftDelete { get; set; } = true;
}

/// <summary>
/// Request DTO for ending a conversation.
/// </summary>
public class EndConversationRequestDto
{
    /// <summary>
    /// Gets or sets the conversation ID.
    /// </summary>
    [JsonPropertyName("conversation_id")]
    public string ConversationId { get; set; } = string.Empty;
}

/// <summary>
/// Request DTO for starting a conversation (conversation_start event).
/// Matches TypeScript: createConversation(userId, userBasicInfo, metadata, autoConversationStart, privateMetadata)
/// </summary>
public class ConversationStartRequestDto
{
    /// <summary>
    /// Gets or sets the user ID.
    /// </summary>
    [JsonPropertyName("userId")]
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the basic user information (e.g., name, email).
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
/// Response DTO for conversation created event.
/// </summary>
public class ConversationCreatedDto
{
    /// <summary>
    /// Gets or sets the conversation ID.
    /// </summary>
    [JsonPropertyName("conversation_id")]
    public string? ConversationId { get; set; }

    /// <summary>
    /// Gets or sets the user ID.
    /// </summary>
    [JsonPropertyName("user_id")]
    public string? UserId { get; set; }

    /// <summary>
    /// Gets or sets the conversation metadata.
    /// </summary>
    [JsonPropertyName("metadata")]
    public Dictionary<string, object>? Metadata { get; set; }
}
