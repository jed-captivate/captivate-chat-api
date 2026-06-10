using System.Text.Json.Serialization;

namespace Vienna.DTOs;

/// <summary>
/// Request DTO for file-to-text conversion.
/// </summary>
public class FileToTextRequestDto
{
    /// <summary>
    /// Gets or sets whether to include metadata in the response.
    /// </summary>
    [JsonPropertyName("includeMetadata")]
    public bool IncludeMetadata { get; set; } = true;

    /// <summary>
    /// Gets or sets whether to store the file.
    /// </summary>
    [JsonPropertyName("storage")]
    public bool Storage { get; set; } = true;
}

/// <summary>
/// Response DTO for file-to-text conversion.
/// </summary>
public class FileToTextResponseDto
{
    /// <summary>
    /// Gets or sets the extracted text.
    /// </summary>
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the storage information (when storage is enabled).
    /// </summary>
    [JsonPropertyName("storage")]
    public FileStorageDto? Storage { get; set; }

    /// <summary>
    /// Gets or sets the file metadata.
    /// </summary>
    [JsonPropertyName("metadata")]
    public FileMetadataDto? Metadata { get; set; }
}

/// <summary>
/// Request DTO for getting presigned URL.
/// </summary>
public class GetPresignedUrlRequestDto
{
    /// <summary>
    /// Gets or sets the file key.
    /// </summary>
    [JsonPropertyName("fileKey")]
    public string FileKey { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the expiration time in seconds.
    /// </summary>
    [JsonPropertyName("expirationSeconds")]
    public int ExpirationSeconds { get; set; } = 3600;
}

/// <summary>
/// Response DTO for getting presigned URL.
/// </summary>
public class GetPresignedUrlResponseDto
{
    /// <summary>
    /// Gets or sets the presigned URL.
    /// </summary>
    [JsonPropertyName("presignedUrl")]
    public string PresignedUrl { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the file key.
    /// </summary>
    [JsonPropertyName("fileKey")]
    public string FileKey { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the expiration time in seconds.
    /// </summary>
    [JsonPropertyName("expiresIn")]
    public int ExpiresIn { get; set; }
}

/// <summary>
/// DTO representing a file object with text content and storage information.
/// </summary>
public class FileObjectDto
{
    /// <summary>
    /// Gets or sets the filename.
    /// </summary>
    [JsonPropertyName("filename")]
    public string Filename { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the file type.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the URL (when storage is false).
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
    public FileTextContentDto? TextContent { get; set; }
}

/// <summary>
/// Response DTO for file conversion operations.
/// </summary>
public class FileConversionResponseDto
{
    /// <summary>
    /// Gets or sets whether the conversion was successful.
    /// </summary>
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    /// <summary>
    /// Gets or sets the extracted text.
    /// </summary>
    [JsonPropertyName("text")]
    public string? Text { get; set; }

    /// <summary>
    /// Gets or sets the file key (when storage is enabled).
    /// </summary>
    [JsonPropertyName("fileKey")]
    public string? FileKey { get; set; }

    /// <summary>
    /// Gets or sets the presigned URL (when storage is enabled).
    /// </summary>
    [JsonPropertyName("presignedUrl")]
    public string? PresignedUrl { get; set; }

    /// <summary>
    /// Gets or sets the expiration time in seconds.
    /// </summary>
    [JsonPropertyName("expiresIn")]
    public int? ExpiresIn { get; set; }

    /// <summary>
    /// Gets or sets the file size in bytes.
    /// </summary>
    [JsonPropertyName("fileSize")]
    public long? FileSize { get; set; }

    /// <summary>
    /// Gets or sets the processing time in milliseconds.
    /// </summary>
    [JsonPropertyName("processingTime")]
    public int? ProcessingTime { get; set; }

    /// <summary>
    /// Gets or sets the error message (when conversion fails).
    /// </summary>
    [JsonPropertyName("error")]
    public string? Error { get; set; }
}

/// <summary>
/// DTO representing the result of a file conversion.
/// </summary>
public class FileConversionResultDto
{
    /// <summary>
    /// Gets or sets the extracted text.
    /// </summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the file key.
    /// </summary>
    public string? FileKey { get; set; }

    /// <summary>
    /// Gets or sets the presigned URL.
    /// </summary>
    public string? PresignedUrl { get; set; }

    /// <summary>
    /// Gets or sets the expiration time.
    /// </summary>
    public long ExpiresIn { get; set; }

    /// <summary>
    /// Gets or sets the file size.
    /// </summary>
    public long FileSize { get; set; }

    /// <summary>
    /// Gets or sets the processing time.
    /// </summary>
    public int ProcessingTime { get; set; }
}

/// <summary>
/// Response DTO for presigned URL generation.
/// </summary>
public class PresignedUrlResponseDto
{
    /// <summary>
    /// Gets or sets whether the request was successful.
    /// </summary>
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    /// <summary>
    /// Gets or sets the presigned URL.
    /// </summary>
    [JsonPropertyName("presignedUrl")]
    public string? PresignedUrl { get; set; }

    /// <summary>
    /// Gets or sets the error message (when generation fails).
    /// </summary>
    [JsonPropertyName("error")]
    public string? Error { get; set; }
}
