using System.Text.Json.Serialization;

namespace Vienna.DTOs;

/// <summary>
/// Generic API response wrapper DTO.
/// </summary>
/// <typeparam name="T">The type of the response data.</typeparam>
public class ApiResponseDto<T>
{
    /// <summary>
    /// Gets or sets the response status.
    /// </summary>
    [JsonPropertyName("status")]
    public string Status { get; set; } = "success";

    /// <summary>
    /// Gets or sets the response message.
    /// </summary>
    [JsonPropertyName("message")]
    public string? Message { get; set; }

    /// <summary>
    /// Gets or sets the response data.
    /// </summary>
    [JsonPropertyName("data")]
    public T? Data { get; set; }

    /// <summary>
    /// Gets or sets the event (for event-wrapped responses).
    /// </summary>
    [JsonPropertyName("event")]
    public EventDto? Event { get; set; }
}

/// <summary>
/// Simple success response DTO.
/// </summary>
public class SuccessResponseDto
{
    /// <summary>
    /// Gets or sets the response status.
    /// </summary>
    [JsonPropertyName("status")]
    public string Status { get; set; } = "success";

    /// <summary>
    /// Gets or sets the response message.
    /// </summary>
    [JsonPropertyName("message")]
    public string Message { get; set; } = "OK";
}

/// <summary>
/// Error response DTO.
/// </summary>
public class ErrorResponseDto
{
    /// <summary>
    /// Gets or sets the error status.
    /// </summary>
    [JsonPropertyName("status")]
    public string Status { get; set; } = "error";

    /// <summary>
    /// Gets or sets the error message.
    /// </summary>
    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the error code.
    /// </summary>
    [JsonPropertyName("error_code")]
    public string? ErrorCode { get; set; }

    /// <summary>
    /// Gets or sets additional error details.
    /// </summary>
    [JsonPropertyName("details")]
    public Dictionary<string, object>? Details { get; set; }
}
