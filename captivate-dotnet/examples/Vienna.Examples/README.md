# Captivate Chat SDK - Examples

This project demonstrates how to use the Captivate Chat SDK for .NET.

## Prerequisites

- .NET 10.0 SDK (LTS) or later
- Captivate Chat API key(s)

## Setup

1. **Configure API Keys**:
   ```bash
   # Copy the example configuration
   cp appsettings.example.json appsettings.json
   
   # Edit appsettings.json and add your API key(s)
   ```

2. **Build the Project**:
   ```bash
   dotnet build
   ```

3. **Run the Examples**:
   ```bash
   dotnet run
   ```

## Available Examples

### 1. CaptivateChatAPI
Main API class for WebSocket connection and conversation management:
- Creating and connecting to the API
- Creating conversations
- Getting user conversations (v1 and v2)
- Pagination, filtering, and search
- Deleting conversations
- Connection status checking

**Key Methods**: `CreateAsync()`, `CreateConversationAsync()`, `GetConversation()`, `GetUserConversationsAsync()`, `DeleteUserConversationsAsync()`, `IsSocketActive()`

### 2. Conversation
Event-driven messaging and conversation management:
- Setting up event handlers
- Sending text and custom content messages
- Setting metadata and private metadata
- Sending actions
- Requesting live chat
- Getting transcript
- Ending conversations

**Key Methods**: `SendMessageAsync()`, `SetMetadataAsync()`, `SendActionAsync()`, `RequestLiveChatAsync()`, `GetTranscriptAsync()`, `EndConversationAsync()`

### 3. CaptivateChatFileManager
File upload and text extraction:
- Uploading files from path or stream
- Uploading multiple files
- Text extraction from files
- Getting secure file URLs
- Refreshing secure URLs
- Sending files in messages

**Key Methods**: `CreateAsync()`, `CreateMultipleAsync()`, `GetSecureFileUrlAsync()`, `RefreshSecureUrlAsync()`, `ToFilesArray()`

### 4. CaptivateChatManager
Managing multiple API keys:
- Creating manager with multiple API keys
- Connecting all instances
- Getting conversations across all API keys
- Filtering by specific API keys
- Accessing individual API instances
- Cross-API queries with filter and search

**Key Methods**: `CreateAsync()`, `ConnectAllAsync()`, `GetUserConversationsAsync()`, `GetApiInstance()`, `HasApiKey()`, `DisconnectAllAsync()`

## Configuration

### Using appsettings.json

```json
{
  "Vienna": {
    "ApiKey": "your-api-key-here",
    "Environment": "Development",
    "UserId": "test-user-123",
    "MultiTenant": {
      "ApiKeys": [
        "api-key-tenant-1",
        "api-key-tenant-2"
      ]
    }
  }
}
```

### Using Environment Variables

```bash
export CAPTIVATE_API_KEY="your-api-key-here"
export CAPTIVATE_ENVIRONMENT="Production"
```

## Project Structure

```
Vienna.Examples/
├── Program.cs                          # Main entry point with menu
├── CaptivateChatAPIExample.cs          # CaptivateChatAPI examples
├── ConversationExample.cs              # Conversation examples
├── CaptivateChatFileManagerExample.cs  # File manager examples
├── CaptivateChatManagerExample.cs      # Manager examples (multiple API keys)
├── appsettings.example.json            # Configuration template
├── appsettings.json                    # Your actual config (ignored by git)
└── README.md                           # This file
```

## Quick Start Guide

### CaptivateChatAPI - Create and Connect

```csharp
using Vienna.Services;
using Vienna.Configuration;

// Connect to API
var api = await CaptivateChatAPI.CreateAsync(
    "your-api-key", 
    EnvironmentMode.Development
);

// Create conversation
var conversation = await api.CreateConversationAsync("user-123");

// Send a message
await conversation.SendMessageAsync("Hello!");

// Clean up
await api.DisconnectAsync();
```

### Conversation - Messaging and Events

```csharp
// Subscribe to events
conversation.MessageReceived += (sender, e) =>
{
    Console.WriteLine($"Received: {e.Content}");
};

// Send message
await conversation.SendMessageAsync("Hello!");

// Set metadata
await conversation.SetMetadataAsync(new Dictionary<string, object>
{
    { "priority", "high" }
});

// Get transcript
var transcript = await conversation.GetTranscriptAsync();
```

### CaptivateChatFileManager - File Upload

```csharp
using Vienna.Services;

// Upload with text extraction
var fileManager = await CaptivateChatFileManager.CreateAsync(
    filePath: "document.pdf",
    storage: true
);

// Use in conversation
await conversation.SendMessageAsync(new
{
    type = "file",
    text = "Here's the document",
    files = fileManager.ToFilesArray()
});
```

### CaptivateChatManager - Multiple API Keys

```csharp
using Vienna.Services;

// Create manager
var manager = await CaptivateChatManager.CreateAsync(
    new[] { "key1", "key2", "key3" },
    EnvironmentMode.Production
);

// Get conversations across all API keys
var (conversations, pagination) = await manager.GetUserConversationsAsync("user-123");

Console.WriteLine($"Found {conversations.Count} conversations");
```

## Error Handling

All examples include comprehensive error handling:

```csharp
try
{
    var api = await CaptivateChatAPI.CreateAsync(apiKey, environment);
    // ... use API
}
catch (HttpRequestException ex)
{
    Console.WriteLine($"Network error: {ex.Message}");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Invalid operation: {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"Unexpected error: {ex.Message}");
}
```

## Event Handling

Subscribe to events to handle real-time updates:

```csharp
conversation.MessageReceived += (sender, e) =>
{
    Console.WriteLine($"Message: {e.Content}");
};

conversation.ActionReceived += (sender, e) =>
{
    Console.WriteLine($"Action: {e.ActionId}");
};

conversation.ErrorOccurred += (sender, error) =>
{
    Console.WriteLine($"Error: {error.Message}");
};

conversation.ConversationEnded += (sender, e) =>
{
    Console.WriteLine($"Conversation ended: {e.ConversationId}");
};
```

## Best Practices

1. **Always dispose connections**: Use `DisconnectAsync()` when done
2. **Handle events**: Subscribe to error events for robust applications
3. **Use configuration files**: Keep API keys out of source code
4. **Check connection status**: Use `IsSocketActive()` before operations
5. **Implement retry logic**: Handle transient network failures
6. **Use async/await**: All SDK methods are async for better performance

## Troubleshooting

### Connection Issues
- Verify API key is correct
- Check network connectivity
- Ensure correct environment (Development/Production)

### File Upload Errors
- Verify file exists and is readable
- Check file size limits
- Ensure proper file permissions

### Event Not Firing
- Verify WebSocket is connected: `conversation.IsSocketActive()`
- Check event subscription before sending messages
- Ensure proper async/await usage

## Support

For issues or questions:
- GitHub Issues: [Repository URL]
- Documentation: [API Documentation URL]
- Email: support@captivate.chat

## License

MIT License - See LICENSE file for details
