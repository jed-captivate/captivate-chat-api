using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Vienna.DTOs;
using Vienna.Interfaces;

namespace Vienna.Services;

/// <summary>
/// Manages file uploads, text extraction, and storage for Captivate Chat conversations.
/// Provides automatic file-to-text conversion and supports both stored and non-stored file modes.
/// </summary>
/// <remarks>
/// The CaptivateChatFileManager handles the complexities of file uploading for chat conversations.
/// It can:
/// - Upload files and automatically extract text content (PDF, DOCX, images with OCR, etc.)
/// - Store files in Captivate's storage with presigned URLs
/// - Reference external files without storing them
/// - Generate presigned URLs for secure file access
/// 
/// Use storage mode when you want Captivate to host the files. Use non-storage mode when 
/// files are hosted elsewhere and you just want text extraction.
/// </remarks>
/// <example>
/// Upload a file with storage:
/// <code>
/// var api = await CaptivateChatApi.CreateAsync("your-api-key");
/// var conversation = await api.CreateConversationAsync("user-123");
/// 
/// // Upload a PDF file
/// using var fileStream = File.OpenRead("document.pdf");
/// var fileManager = await CaptivateChatFileManager.CreateAsync(
///     file: fileStream,
///     fileName: "document.pdf",
///     fileType: "application/pdf",
///     storage: true
/// );
/// 
/// // Send the file in a message
/// await conversation.SendMessageAsync(new
/// {
///     type = "file",
///     text = "Here's the document you requested",
///     files = fileManager.Files
/// });
/// 
/// // File info is available
/// var fileInfo = fileManager.Files[0];
/// Console.WriteLine($"File: {fileInfo.Filename}");
/// Console.WriteLine($"Size: {fileInfo.Storage?.FileSize} bytes");
/// Console.WriteLine($"Processing time: {fileInfo.Storage?.ProcessingTime}ms");
/// Console.WriteLine($"Extracted text length: {fileInfo.Text?.Length} characters");
/// </code>
/// 
/// Upload without storage (external URL):
/// <code>
/// // File is hosted elsewhere
/// using var fileStream = File.OpenRead("image.jpg");
/// var fileManager = await CaptivateChatFileManager.CreateAsync(
///     file: fileStream,
///     fileName: "image.jpg",
///     fileType: "image/jpeg",
///     storage: false,  // Don't store in Captivate
///     url: "https://mycdn.com/images/image.jpg"  // External URL
/// );
/// 
/// // Send with external URL
/// await conversation.SendMessageAsync(new
/// {
///     type = "image",
///     text = "Here's the screenshot",
///     files = fileManager.Files
/// });
/// 
/// // Text extraction still works
/// Console.WriteLine($"Extracted OCR text: {fileManager.Files[0].Text}");
/// </code>
/// 
/// Multiple file upload:
/// <code>
/// var fileManagers = new List&lt;CaptivateChatFileManager&gt;();
/// 
/// // Upload multiple files
/// var filePaths = new[] { "doc1.pdf", "doc2.pdf", "image.png" };
/// foreach (var filePath in filePaths)
/// {
///     using var stream = File.OpenRead(filePath);
///     var manager = await CaptivateChatFileManager.CreateAsync(
///         stream,
///         Path.GetFileName(filePath),
///         storage: true
///     );
///     fileManagers.Add(manager);
/// }
/// 
/// // Combine all files into one message
/// var allFiles = fileManagers.SelectMany(fm =&gt; fm.Files).ToList();
/// await conversation.SendMessageAsync(new
/// {
///     type = "files",
///     text = "Here are all the documents",
///     files = allFiles
/// });
/// </code>
/// 
/// Generate presigned URL for existing file:
/// <code>
/// var presignedUrl = await CaptivateChatFileManager.GeneratePresignedUrlAsync(
///     fileKey: "uploads/abc123/document.pdf",
///     expiresIn: 3600  // URL valid for 1 hour
/// );
/// 
/// Console.WriteLine($"Temporary download URL: {presignedUrl.Url}");
/// Console.WriteLine($"Expires in: {presignedUrl.ExpiresIn} seconds");
/// </code>
/// </example>
public class CaptivateChatFileManager
{
    private const string FILE_TO_TEXT_API_URL = "https://file-to-text.prod.captivat.io/api/file-to-text";
    private const string PRESIGNED_URL_API_URL = "https://file-to-text.prod.captivat.io/api/presigned-url";

    private readonly ILogger _logger;
    private readonly HttpClient _httpClient;

    /// <summary>
    /// Gets the type identifier for this file manager.
    /// </summary>
    public static string Type => "files";

    /// <summary>
    /// Gets the list of files managed by this instance.
    /// </summary>
    public List<FileObjectDto> Files { get; private set; }

    /// <summary>
    /// Initializes a new instance of the CaptivateChatFileManager class.
    /// </summary>
    private CaptivateChatFileManager(
        List<FileObjectDto> files,
        ILogger? logger = null,
        HttpClient? httpClient = null)
    {
        Files = files ?? throw new ArgumentNullException(nameof(files));
        _logger = logger ?? new Utilities.CaptivateLogger();
        _httpClient = httpClient ?? new HttpClient();
    }

    /// <summary>
    /// Creates a CaptivateChatFileManager with automatic file-to-text conversion and optional storage.
    /// This is the primary method for uploading files to use in conversations.
    /// </summary>
    /// <param name="file">The file stream to upload and process.</param>
    /// <param name="fileName">The name of the file including extension (e.g., "document.pdf").</param>
    /// <param name="fileType">Optional MIME type (e.g., "application/pdf"). If not provided, defaults to "application/octet-stream".</param>
    /// <param name="storage">True to store the file in Captivate's storage with presigned URL, false to reference an external URL.</param>
    /// <param name="url">Required when storage=false. The external URL where the file is hosted.</param>
    /// <param name="logger">Optional custom logger instance. If not provided, uses default CaptivateLogger.</param>
    /// <param name="cancellationToken">Optional cancellation token to cancel the upload operation.</param>
    /// <returns>A CaptivateChatFileManager instance containing the processed file information and extracted text.</returns>
    /// <exception cref="ArgumentNullException">Thrown when file or fileName is null.</exception>
    /// <exception cref="ArgumentException">Thrown when storage=false and url is not provided.</exception>
    /// <exception cref="HttpRequestException">Thrown when the file upload or text extraction fails.</exception>
    /// <remarks>
    /// When storage=true:
    /// - File is uploaded to Captivate's storage
    /// - A presigned URL is generated for secure access
    /// - File key is provided for future reference
    /// - Text is extracted from the file content
    /// 
    /// When storage=false:
    /// - File is NOT stored in Captivate
    /// - You must provide the external URL
    /// - Text extraction still occurs
    /// - Use this when files are hosted on your CDN or external storage
    /// 
    /// Supported file types for text extraction:
    /// - PDF documents
    /// - Microsoft Office (DOCX, XLSX, PPTX)
    /// - Images with text (OCR: JPG, PNG, etc.)
    /// - Plain text files (TXT, CSV, etc.)
    /// </remarks>
    /// <example>
    /// Upload PDF with storage:
    /// <code>
    /// using var fileStream = File.OpenRead("contract.pdf");
    /// var fileManager = await CaptivateChatFileManager.CreateAsync(
    ///     file: fileStream,
    ///     fileName: "contract.pdf",
    ///     fileType: "application/pdf",
    ///     storage: true
    /// );
    /// 
    /// var fileInfo = fileManager.Files[0];
    /// Console.WriteLine($"Uploaded: {fileInfo.Filename}");
    /// Console.WriteLine($"File key: {fileInfo.Storage.FileKey}");
    /// Console.WriteLine($"Presigned URL: {fileInfo.Storage.PresignedUrl}");
    /// Console.WriteLine($"Expires in: {fileInfo.Storage.ExpiresIn} seconds");
    /// Console.WriteLine($"Extracted {fileInfo.Text.Length} characters of text");
    /// </code>
    /// 
    /// Reference external file without storage:
    /// <code>
    /// using var fileStream = File.OpenRead("image.jpg");
    /// var fileManager = await CaptivateChatFileManager.CreateAsync(
    ///     file: fileStream,
    ///     fileName: "product-image.jpg",
    ///     fileType: "image/jpeg",
    ///     storage: false,
    ///     url: "https://cdn.example.com/products/image123.jpg"
    /// );
    /// 
    /// // File is not stored, but OCR text is extracted
    /// Console.WriteLine($"OCR extracted: {fileManager.Files[0].Text}");
    /// Console.WriteLine($"External URL: {fileManager.Files[0].Url}");
    /// </code>
    /// </example>
    public static async Task<CaptivateChatFileManager> CreateAsync(
        Stream file,
        string fileName,
        string? fileType = null,
        bool storage = true,
        string? url = null,
        ILogger? logger = null,
        CancellationToken cancellationToken = default)
    {
        // If storage is false, URL is required for sendMessage compatibility
        if (!storage && string.IsNullOrEmpty(url))
        {
            throw new ArgumentException("URL is required when storage is false for sendMessage compatibility", nameof(url));
        }

        var finalType = fileType ?? "application/octet-stream";

        // Convert file to text
        var conversionResult = await ConvertFileToTextAsync(
            file,
            fileName,
            includeMetadata: true,
            storage: storage,
            logger,
            cancellationToken
        );

        var fileObject = new FileObjectDto
        {
            Filename = fileName,
            Type = finalType,
            Url = storage ? null : url,
            Storage = storage ? new FileStorageDto
            {
                FileKey = conversionResult.FileKey ?? string.Empty,
                PresignedUrl = conversionResult.PresignedUrl ?? string.Empty,
                ExpiresIn = (int)conversionResult.ExpiresIn,
                FileSize = conversionResult.FileSize,
                ProcessingTime = conversionResult.ProcessingTime
            } : null,
            TextContent = new FileTextContentDto
            {
                Type = "file_content",
                Text = conversionResult.Text,
                Metadata = new FileMetadataDto
                {
                    Source = "file_attachment",
                    OriginalFileName = fileName,
                    StorageType = "direct"
                }
            }
        };

        return new CaptivateChatFileManager(
            new List<FileObjectDto> { fileObject },
            logger
        );
    }

    /// <summary>
    /// Factory method to create a CaptivateChatFileManager from a file path.
    /// Matches TypeScript: CaptivateChatFileManager.create(options)
    /// </summary>
    public static async Task<CaptivateChatFileManager> CreateAsync(
        string filePath,
        string? fileType = null,
        bool storage = true,
        string? url = null,
        ILogger? logger = null,
        CancellationToken cancellationToken = default)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"File not found: {filePath}", filePath);
        }

        var fileName = Path.GetFileName(filePath);

        using var fileStream = File.OpenRead(filePath);
        return await CreateAsync(
            fileStream,
            fileName,
            fileType,
            storage,
            url,
            logger,
            cancellationToken
        );
    }

    /// <summary>
    /// Factory method to create a single file object with automatic file-to-text conversion.
    /// Returns just the file object instead of the full CaptivateChatFileManager wrapper.
    /// Matches TypeScript: CaptivateChatFileManager.createFile(options)
    /// </summary>
    public static async Task<FileObjectDto> CreateFileAsync(
        Stream file,
        string fileName,
        string? fileType = null,
        bool storage = true,
        string? url = null,
        ILogger? logger = null,
        CancellationToken cancellationToken = default)
    {
        var fileManager = await CreateAsync(
            file,
            fileName,
            fileType,
            storage,
            url,
            logger,
            cancellationToken
        );

        return fileManager.GetFirstFile()!;
    }

    /// <summary>
    /// Factory method to create multiple file inputs from an array of file streams.
    /// Processes all files in parallel and returns a single CaptivateChatFileManager with all files.
    /// Matches TypeScript: CaptivateChatFileManager.createMultiple(options)
    /// </summary>
    public static async Task<CaptivateChatFileManager> CreateMultipleAsync(
        List<(Stream stream, string fileName)> files,
        bool storage = true,
        List<string>? urls = null,
        ILogger? logger = null,
        CancellationToken cancellationToken = default)
    {
        // If storage is false, URLs are required for sendMessage compatibility
        if (!storage && (urls == null || urls.Count != files.Count))
        {
            throw new ArgumentException("URLs array is required when storage is false and must match the number of files", nameof(urls));
        }

        // Process multiple files in parallel
        var tasks = files.Select((fileInfo, index) =>
            CreateAsync(
                fileInfo.stream,
                fileInfo.fileName,
                fileType: null,
                storage: storage,
                url: storage ? null : urls![index],
                logger: logger,
                cancellationToken: cancellationToken
            )
        ).ToList();

        var fileManagers = await Task.WhenAll(tasks);

        // Combine all files into a single array
        var allFiles = fileManagers.SelectMany(fm => fm.Files).ToList();

        return new CaptivateChatFileManager(allFiles, logger);
    }

    /// <summary>
    /// Gets the first file from the files array for convenience.
    /// Matches TypeScript: fileManager.getFirstFile()
    /// </summary>
    public FileObjectDto? GetFirstFile() => Files.FirstOrDefault();

    /// <summary>
    /// Gets the filename of the first file.
    /// Matches TypeScript: fileManager.getFilename()
    /// </summary>
    public string? GetFilename() => Files.FirstOrDefault()?.Filename;

    /// <summary>
    /// Gets the text content of the first file.
    /// Matches TypeScript: fileManager.getTextContent()
    /// </summary>
    public string GetTextContent() => Files.FirstOrDefault()?.TextContent?.Text ?? string.Empty;

    /// <summary>
    /// Gets the file type of the first file.
    /// Matches TypeScript: fileManager.getFileType()
    /// </summary>
    public string? GetFileType() => Files.FirstOrDefault()?.Type;

    /// <summary>
    /// Returns the files array directly for compatibility.
    /// Matches TypeScript: fileManager.toFilesArray()
    /// </summary>
    public List<FileObjectDto> ToFilesArray() => Files;

    /// <summary>
    /// Refreshes the secure URL for the first file (if it has storage information).
    /// Matches TypeScript: fileManager.refreshSecureUrl(expiresIn)
    /// </summary>
    public async Task<string?> RefreshSecureUrlAsync(
        int expiresIn = 7200,
        CancellationToken cancellationToken = default)
    {
        var firstFile = Files.FirstOrDefault();
        if (firstFile?.Storage?.FileKey == null)
        {
            return null;
        }

        var newUrl = await GetSecureFileUrlAsync(
            firstFile.Storage.FileKey,
            expiresIn,
            cancellationToken
        );

        // Update the storage with new URL and expiration
        if (firstFile.Storage != null)
        {
            firstFile.Storage.PresignedUrl = newUrl;
            firstFile.Storage.ExpiresIn = (int)(DateTimeOffset.UtcNow.ToUnixTimeSeconds() + expiresIn);
        }

        return newUrl;
    }

    /// <summary>
    /// Generates a secure URL for accessing a stored file.
    /// Matches TypeScript: CaptivateChatFileManager.getSecureFileUrl(fileKey, expiresIn)
    /// </summary>
    public static async Task<string> GetSecureFileUrlAsync(
        string fileKey,
        int expiresIn = 7200,
        CancellationToken cancellationToken = default)
    {
        using var httpClient = new HttpClient();

        var request = new
        {
            fileKey = fileKey,
            expiresIn = expiresIn
        };

        var content = new StringContent(
            JsonSerializer.Serialize(request),
            System.Text.Encoding.UTF8,
            "application/json"
        );

        try
        {
            var response = await httpClient.PostAsync(
                PRESIGNED_URL_API_URL,
                content,
                cancellationToken
            );

            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync(cancellationToken);
                throw new HttpRequestException(
                    $"Secure URL generation failed: {response.StatusCode} {response.ReasonPhrase}. {errorText}"
                );
            }

            var responseText = await response.Content.ReadAsStringAsync(cancellationToken);
            var responseData = JsonSerializer.Deserialize<PresignedUrlResponseDto>(responseText);

            if (responseData == null || !responseData.Success)
            {
                throw new InvalidOperationException(
                    $"Secure URL generation failed: {responseData?.Error ?? "Unknown error"}"
                );
            }

            return responseData.PresignedUrl ?? string.Empty;
        }
        catch (Exception ex) when (ex is not HttpRequestException && ex is not InvalidOperationException)
        {
            throw new InvalidOperationException($"Failed to generate secure URL: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Converts a file to text using the file-to-text API endpoint.
    /// Matches TypeScript: CaptivateChatFileManager.convertFileToText()
    /// </summary>
    private static async Task<FileConversionResultDto> ConvertFileToTextAsync(
        Stream file,
        string fileName,
        bool includeMetadata,
        bool storage,
        ILogger? logger = null,
        CancellationToken cancellationToken = default)
    {
        using var httpClient = new HttpClient();
        using var formData = new MultipartFormDataContent();

        // Add file
        var fileContent = new StreamContent(file);
        formData.Add(fileContent, "file", fileName);

        // Add parameters
        formData.Add(new StringContent(includeMetadata.ToString().ToLower()), "includeMetadata");
        formData.Add(new StringContent(storage.ToString().ToLower()), "storage");

        try
        {
            var response = await httpClient.PostAsync(
                FILE_TO_TEXT_API_URL,
                formData,
                cancellationToken
            );

            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync(cancellationToken);
                throw new HttpRequestException(
                    $"File conversion failed: {response.StatusCode} {response.ReasonPhrase}. {errorText}"
                );
            }

            var responseText = await response.Content.ReadAsStringAsync(cancellationToken);
            var responseData = JsonSerializer.Deserialize<FileConversionResponseDto>(responseText);

            if (responseData == null || !responseData.Success)
            {
                throw new InvalidOperationException(
                    $"File conversion failed: {responseData?.Error ?? "Unknown error"}"
                );
            }

            logger?.LogDebug($"File {fileName} converted successfully, text length: {responseData.Text?.Length ?? 0}");

            return new FileConversionResultDto
            {
                Text = responseData.Text ?? string.Empty,
                FileKey = responseData.FileKey,
                PresignedUrl = responseData.PresignedUrl,
                ExpiresIn = responseData.ExpiresIn ?? 0,
                FileSize = responseData.FileSize ?? 0,
                ProcessingTime = responseData.ProcessingTime ?? 0
            };
        }
        catch (Exception ex) when (ex is not HttpRequestException && ex is not InvalidOperationException)
        {
            throw new InvalidOperationException($"Failed to convert file to text: {ex.Message}", ex);
        }
    }
}
