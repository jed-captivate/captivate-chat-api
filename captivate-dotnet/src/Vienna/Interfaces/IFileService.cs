using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Vienna.Models;

namespace Vienna.Interfaces;

/// <summary>
/// Abstraction for file operations (Interface Segregation Principle).
/// </summary>
public interface IFileService
{
    /// <summary>
    /// Converts a file to text using the file-to-text API.
    /// </summary>
    Task<FileConversionResult> ConvertFileToTextAsync(
        Stream fileStream,
        string fileName,
        bool includeMetadata = true,
        bool enableStorage = true,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Generates a presigned URL for file access.
    /// </summary>
    Task<PresignedUrlResponse> GetPresignedUrlAsync(
        string fileKey,
        int expirationSeconds = 3600,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// Result of file conversion operation.
/// </summary>
public class FileConversionResult
{
    /// <summary>
    /// Gets or sets the extracted text from the file.
    /// </summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the storage information.
    /// </summary>
    public FileStorage? Storage { get; set; }

    /// <summary>
    /// Gets or sets the file metadata.
    /// </summary>
    public FileMetadata Metadata { get; set; } = new();
}

/// <summary>
/// Response from presigned URL request.
/// </summary>
public class PresignedUrlResponse
{
    /// <summary>
    /// Gets or sets the presigned URL for file access.
    /// </summary>
    public string PresignedUrl { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the expiration time in seconds.
    /// </summary>
    public int ExpiresIn { get; set; }

    /// <summary>
    /// Gets or sets the file key.
    /// </summary>
    public string FileKey { get; set; } = string.Empty;
}
