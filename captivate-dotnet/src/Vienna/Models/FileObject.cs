namespace Vienna.Models;

/// <summary>
/// Represents a file object with storage and text content information.
/// </summary>
public class FileObject
{
    /// <summary>
    /// Gets or sets the file ID.
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the file name.
    /// </summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the file type.
    /// </summary>
    public string FileType { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the storage information for the file.
    /// </summary>
    public FileStorage? Storage { get; set; }

    /// <summary>
    /// Gets or sets the text content extracted from the file.
    /// </summary>
    public FileTextContent TextContent { get; set; } = new();
}

/// <summary>
/// Represents file storage information.
/// </summary>
public class FileStorage
{
    /// <summary>
    /// Gets or sets the file key for storage.
    /// </summary>
    public string FileKey { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the presigned URL for file access.
    /// </summary>
    public string PresignedUrl { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the expiration time in seconds.
    /// </summary>
    public int ExpiresIn { get; set; }

    /// <summary>
    /// Gets or sets the file size in bytes.
    /// </summary>
    public long FileSize { get; set; }

    /// <summary>
    /// Gets or sets the processing time in milliseconds.
    /// </summary>
    public double ProcessingTime { get; set; }
}

/// <summary>
/// Represents text content extracted from a file.
/// </summary>
public class FileTextContent
{
    /// <summary>
    /// Gets or sets the content type.
    /// </summary>
    public string Type { get; set; } = "file_content";

    /// <summary>
    /// Gets or sets the extracted text.
    /// </summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the metadata.
    /// </summary>
    public FileMetadata Metadata { get; set; } = new();
}

/// <summary>
/// Represents metadata for a file.
/// </summary>
public class FileMetadata
{
    /// <summary>
    /// Gets or sets the source of the file.
    /// </summary>
    public string Source { get; set; } = "file_attachment";

    /// <summary>
    /// Gets or sets the original file name.
    /// </summary>
    public string OriginalFileName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the storage type.
    /// </summary>
    public string? StorageType { get; set; }
}
