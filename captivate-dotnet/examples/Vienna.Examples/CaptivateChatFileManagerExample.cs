using Vienna.Services;
using Vienna.Configuration;

namespace Vienna.Examples;

/// <summary>
/// Examples for CaptivateChatFileManager - File upload and text extraction.
/// </summary>
public static class CaptivateChatFileManagerExample
{
    public static async Task RunAsync()
    {
        Console.WriteLine("=== CaptivateChatFileManager Examples ===\n");

        const string apiKey = "your-api-key-here";
        const string userId = "test-user-123";

        try
        {
            // Setup API and conversation
            var api = await CaptivateChatApi.CreateAsync(apiKey, EnvironmentMode.Development);
            var conversation = await api.CreateConversationAsync(userId);
            Console.WriteLine($"Conversation: {conversation.ConversationId}\n");

            // Example 1: Upload file from path with storage
            Console.WriteLine("Example 1: Uploading file from path with storage");
            var sampleText = "This is a sample document.\nIt contains multiple lines for testing.";
            var tempFile = Path.Combine(Path.GetTempPath(), "sample.txt");
            await File.WriteAllTextAsync(tempFile, sampleText);

            var fileManager = await CaptivateChatFileManager.CreateAsync(
                filePath: tempFile,
                storage: true
            );
            Console.WriteLine($"✓ File uploaded");
            Console.WriteLine($"  Filename: {fileManager.GetFilename()}");
            Console.WriteLine($"  Type: {fileManager.GetFileType()}");
            Console.WriteLine($"  Text length: {fileManager.GetTextContent().Length} chars\n");

            // Example 2: Get file information
            Console.WriteLine("Example 2: Getting file information");
            var firstFile = fileManager.GetFirstFile();
            if (firstFile?.Storage != null)
            {
                Console.WriteLine($"  File Key: {firstFile.Storage.FileKey}");
                Console.WriteLine($"  File Size: {firstFile.Storage.FileSize} bytes");
                Console.WriteLine($"  Processing Time: {firstFile.Storage.ProcessingTime}ms");
            }
            Console.WriteLine();

            // Example 3: Send file in message
            Console.WriteLine("Example 3: Sending file in message");
            await conversation.SendMessageAsync(new
            {
                type = "file",
                text = "Here's the document",
                files = fileManager.ToFilesArray()
            });
            Console.WriteLine("✓ File message sent\n");

            await Task.Delay(2000);

            // Example 4: Upload from stream
            Console.WriteLine("Example 4: Uploading from stream");
            var streamContent = "Stream-based file content";
            var streamFile = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(streamContent));

            var fileManager2 = await CaptivateChatFileManager.CreateAsync(
                file: streamFile,
                fileName: "stream-file.txt",
                storage: false,
                url: "https://example.com/stream-file.txt" // Required when storage is false
            );
            Console.WriteLine($"✓ File uploaded from stream");
            Console.WriteLine($"  Text content: {fileManager2.GetTextContent()}\n");

            // Example 5: Upload multiple files
            Console.WriteLine("Example 5: Uploading multiple files");
            var file1Path = Path.Combine(Path.GetTempPath(), "doc1.txt");
            var file2Path = Path.Combine(Path.GetTempPath(), "doc2.txt");
            await File.WriteAllTextAsync(file1Path, "Document 1 content");
            await File.WriteAllTextAsync(file2Path, "Document 2 content");

            using var stream1 = File.OpenRead(file1Path);
            using var stream2 = File.OpenRead(file2Path);

            var multiFileManager = await CaptivateChatFileManager.CreateMultipleAsync(
                files: new List<(Stream, string)>
                {
                    (stream1, "doc1.txt"),
                    (stream2, "doc2.txt")
                },
                storage: true
            );
            Console.WriteLine($"✓ Uploaded {multiFileManager.Files.Count} files");
            foreach (var file in multiFileManager.Files)
            {
                Console.WriteLine($"  - {file.Filename} ({file.Type})");
            }
            Console.WriteLine();

            // Example 6: Get secure file URL
            if (firstFile?.Storage?.FileKey != null)
            {
                Console.WriteLine("Example 6: Getting secure file URL");
                var secureUrl = await CaptivateChatFileManager.GetSecureFileUrlAsync(
                    fileKey: firstFile.Storage.FileKey,
                    expiresIn: 3600
                );
                Console.WriteLine($"✓ Secure URL: {secureUrl[..50]}...\n");
            }

            // Example 7: Refresh secure URL
            Console.WriteLine("Example 7: Refreshing secure URL (instance method)");
            var refreshedUrl = await fileManager.RefreshSecureUrlAsync(expiresIn: 7200);
            if (refreshedUrl != null)
            {
                Console.WriteLine($"✓ Refreshed URL: {refreshedUrl[..50]}...\n");
            }
            else
            {
                Console.WriteLine("✓ No file key available to refresh\n");
            }

            // Cleanup
            File.Delete(tempFile);
            File.Delete(file1Path);
            File.Delete(file2Path);
            await api.DisconnectAsync();

            Console.WriteLine("=== All CaptivateChatFileManager examples completed! ===");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n❌ Error: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
        }
    }
}
