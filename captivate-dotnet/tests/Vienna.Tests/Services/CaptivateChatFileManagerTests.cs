using System.Net;
using System.Text;
using System.Text.Json;
using Vienna.DTOs;
using Vienna.Interfaces;
using Vienna.Services;

namespace Vienna.Tests.Services;

/// <summary>
/// Unit tests for CaptivateChatFileManager service.
/// Tests file upload, text extraction, and presigned URL generation.
/// </summary>
public class CaptivateChatFileManagerTests
{
    private readonly Mock<ILogger> _mockLogger;

    public CaptivateChatFileManagerTests()
    {
        _mockLogger = new Mock<ILogger>();
    }

    [Fact]
    public async Task CreateAsync_WithValidFile_ShouldReturnFileManager()
    {
        // Arrange
        var fileContent = "Test file content";
        var fileName = "test.txt";
        var fileStream = new MemoryStream(Encoding.UTF8.GetBytes(fileContent));

        // Act
        var result = await CaptivateChatFileManager.CreateAsync(
            file: fileStream,
            fileName: fileName,
            fileType: "text/plain",
            storage: false,
            url: "https://example.com/test.txt",
            logger: _mockLogger.Object
        );

        // Assert
        result.Should().NotBeNull();
        result.Files.Should().HaveCount(1);
        result.GetFilename().Should().Be(fileName);
    }

    [Fact]
    public async Task CreateAsync_WithStorageFalseAndNoUrl_ShouldThrowException()
    {
        // Arrange
        var fileContent = "Test file content";
        var fileStream = new MemoryStream(Encoding.UTF8.GetBytes(fileContent));

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(async () =>
        {
            await CaptivateChatFileManager.CreateAsync(
                file: fileStream,
                fileName: "test.txt",
                storage: false,
                url: null,
                logger: _mockLogger.Object
            );
        });
    }

    [Fact]
    public async Task CreateAsync_FromFilePath_WithNonExistentFile_ShouldThrowException()
    {
        // Arrange
        var nonExistentPath = "/path/to/nonexistent/file.txt";

        // Act & Assert
        await Assert.ThrowsAsync<FileNotFoundException>(async () =>
        {
            await CaptivateChatFileManager.CreateAsync(
                filePath: nonExistentPath,
                logger: _mockLogger.Object
            );
        });
    }

    [Fact]
    public void GetFirstFile_ShouldReturnFirstFileFromList()
    {
        // Arrange
        var fileObjects = new List<FileObjectDto>
        {
            new FileObjectDto
            {
                Filename = "test1.txt",
                Type = "text/plain",
                TextContent = new FileTextContentDto
                {
                    Type = "file_content",
                    Text = "Test content 1",
                    Metadata = new FileMetadataDto
                    {
                        Source = "file_attachment",
                        OriginalFileName = "test1.txt",
                        StorageType = "direct"
                    }
                }
            },
            new FileObjectDto
            {
                Filename = "test2.txt",
                Type = "text/plain",
                TextContent = new FileTextContentDto
                {
                    Type = "file_content",
                    Text = "Test content 2",
                    Metadata = new FileMetadataDto
                    {
                        Source = "file_attachment",
                        OriginalFileName = "test2.txt",
                        StorageType = "direct"
                    }
                }
            }
        };

        var fileManager = CreateFileManagerWithFiles(fileObjects);

        // Act
        var result = fileManager.GetFirstFile();

        // Assert
        result.Should().NotBeNull();
        result!.Filename.Should().Be("test1.txt");
    }

    [Fact]
    public void GetFilename_ShouldReturnFirstFileName()
    {
        // Arrange
        var fileName = "test-document.pdf";
        var fileObjects = new List<FileObjectDto>
        {
            new FileObjectDto
            {
                Filename = fileName,
                Type = "application/pdf",
                TextContent = new FileTextContentDto
                {
                    Type = "file_content",
                    Text = "PDF content",
                    Metadata = new FileMetadataDto
                    {
                        Source = "file_attachment",
                        OriginalFileName = fileName,
                        StorageType = "direct"
                    }
                }
            }
        };

        var fileManager = CreateFileManagerWithFiles(fileObjects);

        // Act
        var result = fileManager.GetFilename();

        // Assert
        result.Should().Be(fileName);
    }

    [Fact]
    public void GetTextContent_ShouldReturnTextFromFirstFile()
    {
        // Arrange
        var expectedText = "This is the extracted text content";
        var fileObjects = new List<FileObjectDto>
        {
            new FileObjectDto
            {
                Filename = "document.txt",
                Type = "text/plain",
                TextContent = new FileTextContentDto
                {
                    Type = "file_content",
                    Text = expectedText,
                    Metadata = new FileMetadataDto
                    {
                        Source = "file_attachment",
                        OriginalFileName = "document.txt",
                        StorageType = "direct"
                    }
                }
            }
        };

        var fileManager = CreateFileManagerWithFiles(fileObjects);

        // Act
        var result = fileManager.GetTextContent();

        // Assert
        result.Should().Be(expectedText);
    }

    [Fact]
    public void GetTextContent_WithEmptyFiles_ShouldReturnEmptyString()
    {
        // Arrange
        var fileManager = CreateFileManagerWithFiles(new List<FileObjectDto>());

        // Act
        var result = fileManager.GetTextContent();

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public void GetFileType_ShouldReturnTypeFromFirstFile()
    {
        // Arrange
        var expectedType = "application/pdf";
        var fileObjects = new List<FileObjectDto>
        {
            new FileObjectDto
            {
                Filename = "document.pdf",
                Type = expectedType,
                TextContent = new FileTextContentDto
                {
                    Type = "file_content",
                    Text = "PDF content",
                    Metadata = new FileMetadataDto
                    {
                        Source = "file_attachment",
                        OriginalFileName = "document.pdf",
                        StorageType = "direct"
                    }
                }
            }
        };

        var fileManager = CreateFileManagerWithFiles(fileObjects);

        // Act
        var result = fileManager.GetFileType();

        // Assert
        result.Should().Be(expectedType);
    }

    [Fact]
    public void ToFilesArray_ShouldReturnFilesList()
    {
        // Arrange
        var fileObjects = new List<FileObjectDto>
        {
            new FileObjectDto { Filename = "file1.txt", Type = "text/plain" },
            new FileObjectDto { Filename = "file2.txt", Type = "text/plain" }
        };

        var fileManager = CreateFileManagerWithFiles(fileObjects);

        // Act
        var result = fileManager.ToFilesArray();

        // Assert
        result.Should().HaveCount(2);
        result.Should().BeEquivalentTo(fileObjects);
    }

    [Fact]
    public async Task RefreshSecureUrlAsync_WithNoStorage_ShouldReturnNull()
    {
        // Arrange
        var fileObjects = new List<FileObjectDto>
        {
            new FileObjectDto
            {
                Filename = "test.txt",
                Type = "text/plain",
                Storage = null // No storage info
            }
        };

        var fileManager = CreateFileManagerWithFiles(fileObjects);

        // Act
        var result = await fileManager.RefreshSecureUrlAsync();

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task RefreshSecureUrlAsync_WithEmptyFiles_ShouldReturnNull()
    {
        // Arrange
        var fileManager = CreateFileManagerWithFiles(new List<FileObjectDto>());

        // Act
        var result = await fileManager.RefreshSecureUrlAsync();

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public void Type_ShouldReturnFiles()
    {
        // Act
        var result = CaptivateChatFileManager.Type;

        // Assert
        result.Should().Be("files");
    }

    [Theory]
    [InlineData("document.pdf", "application/pdf")]
    [InlineData("image.png", "image/png")]
    [InlineData("data.json", "application/json")]
    [InlineData("script.js", "application/javascript")]
    public void GetFileType_WithDifferentTypes_ShouldReturnCorrectType(string fileName, string fileType)
    {
        // Arrange
        var fileObjects = new List<FileObjectDto>
        {
            new FileObjectDto
            {
                Filename = fileName,
                Type = fileType,
                TextContent = new FileTextContentDto
                {
                    Type = "file_content",
                    Text = "Content",
                    Metadata = new FileMetadataDto
                    {
                        Source = "file_attachment",
                        OriginalFileName = fileName,
                        StorageType = "direct"
                    }
                }
            }
        };

        var fileManager = CreateFileManagerWithFiles(fileObjects);

        // Act
        var result = fileManager.GetFileType();

        // Assert
        result.Should().Be(fileType);
    }

    [Fact]
    public void Files_Property_ShouldBeAccessible()
    {
        // Arrange
        var expectedCount = 3;
        var fileObjects = new List<FileObjectDto>();
        for (int i = 0; i < expectedCount; i++)
        {
            fileObjects.Add(new FileObjectDto
            {
                Filename = $"file{i}.txt",
                Type = "text/plain"
            });
        }

        var fileManager = CreateFileManagerWithFiles(fileObjects);

        // Act
        var files = fileManager.Files;

        // Assert
        files.Should().HaveCount(expectedCount);
        files.Should().BeEquivalentTo(fileObjects);
    }

    [Fact]
    public async Task CreateMultipleAsync_WithStorageFalseAndInsufficientUrls_ShouldThrowException()
    {
        // Arrange
        var files = new List<(Stream stream, string fileName)>
        {
            (new MemoryStream(Encoding.UTF8.GetBytes("content1")), "file1.txt"),
            (new MemoryStream(Encoding.UTF8.GetBytes("content2")), "file2.txt")
        };
        var urls = new List<string> { "https://example.com/file1.txt" }; // Only 1 URL for 2 files

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(async () =>
        {
            await CaptivateChatFileManager.CreateMultipleAsync(
                files: files,
                storage: false,
                urls: urls,
                logger: _mockLogger.Object
            );
        });
    }

    [Fact]
    public async Task CreateMultipleAsync_WithStorageFalseAndNoUrls_ShouldThrowException()
    {
        // Arrange
        var files = new List<(Stream stream, string fileName)>
        {
            (new MemoryStream(Encoding.UTF8.GetBytes("content1")), "file1.txt")
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(async () =>
        {
            await CaptivateChatFileManager.CreateMultipleAsync(
                files: files,
                storage: false,
                urls: null,
                logger: _mockLogger.Object
            );
        });
    }

    // Helper method to create a file manager instance with test data
    private CaptivateChatFileManager CreateFileManagerWithFiles(List<FileObjectDto> files)
    {
        // Use reflection to access the private constructor
        var constructor = typeof(CaptivateChatFileManager)
            .GetConstructor(
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance,
                null,
                new[] { typeof(List<FileObjectDto>), typeof(ILogger), typeof(HttpClient) },
                null
            );

        return (CaptivateChatFileManager)constructor!.Invoke(new object[] { files, _mockLogger.Object, null! });
    }
}
