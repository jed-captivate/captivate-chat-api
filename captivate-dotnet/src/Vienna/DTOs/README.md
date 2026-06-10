# Data Transfer Objects (DTOs) Documentation

## Overview

This document describes all DTOs (Data Transfer Objects) in the Captivate Chat SDK following **Microsoft .NET standards**.

### Microsoft Standards Applied

✅ **Naming Conventions:**
- Class names: PascalCase with `Dto` suffix (e.g., `MessageDto`)
- Properties: PascalCase (e.g., `ConversationId`)
- JSON property names: camelCase via `[JsonPropertyName]`

✅ **Structure:**
- Immutable by default (init-only setters can be added)
- XML documentation for all public members
- `System.Text.Json` attributes for serialization
- Nullable reference types where appropriate

✅ **Organization:**
- Grouped by domain (Messages, Conversations, Actions, etc.)
- Request/Response pairs clearly named
- Shared DTOs for common structures

---

## DTO Categories

### 1. Message DTOs (`MessageDTOs.cs`)

**Purpose:** Handle all message-related communication (sending, receiving, content types).

#### Core Classes:

**`EventMessageDto`**
- Base wrapper for all WebSocket/HTTP communication
- Contains `Action` and `Event` properties
- Used for sending events to the server

**`SendMessageRequestDto`**
- User message payload
- Includes conversation ID, client message ID, and content

**`TextMessageContentDto`**
- Simple text message content
- Properties: `Type` = "text", `Text`

**`FileMessageContentDto`**
- File message content with attachments
- Properties: `Type` = "files", `Files` array

**`FileMessageItemDto`**
- Individual file in a message
- Includes filename, type, URL/storage, and text content

**Example Usage:**
```csharp
// Text message
var textContent = new TextMessageContentDto
{
    Type = "text",
    Text = "Hello, how can I help you?"
};

var message = new SendMessageRequestDto
{
    Type = "message_create",
    ClientMessageId = $"msg-{Guid.NewGuid()}",
    ConversationId = conversationId,
    Content = textContent
};

// File message
var fileContent = new FileMessageContentDto
{
    Type = "files",
    Files = new List<FileMessageItemDto>
    {
        new FileMessageItemDto
        {
            Filename = "document.pdf",
            Type = "application/pdf",
            TextContent = new FileTextContentDto { Text = "..." }
        }
    }
};
```

---

### 2. Conversation DTOs (`ConversationDTOs.cs`)

**Purpose:** Manage conversations (create, list, update, delete).

#### Core Classes:

**`GetUserConversationsRequestDto`**
- Request for fetching user conversations
- Supports filtering, searching, pagination
- Multi-tenant support via `ApiKeys` array

**`GetUserConversationsResponseDto`**
- Response with conversation list and pagination

**`ConversationInfoDto`**
- Individual conversation details
- Includes ID, metadata, API key

**`PaginationRequestDto` / `PaginationResponseDto`**
- Standard pagination patterns
- Request: page, limit
- Response: hasNextPage, hasPrevPage, total, totalPages

**`SetMetadataRequestDto`**
- Update conversation metadata

**`DeleteUserConversationsRequestDto`**
- Supports soft/hard delete

**`EndConversationRequestDto`**
- End a specific conversation

**Example Usage:**
```csharp
// Get conversations with pagination
var request = new GetUserConversationsRequestDto
{
    UserId = "user123",
    Pagination = new PaginationRequestDto
    {
        Page = 1,
        Limit = 20
    },
    Filter = new Dictionary<string, object>
    {
        { "status", "active" }
    }
};

// Set metadata
var metadataRequest = new SetMetadataRequestDto
{
    ConversationId = conversationId,
    ClientMessageId = $"meta-{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}",
    Metadata = new Dictionary<string, object>
    {
        { "priority", "high" },
        { "category", "support" }
    }
};
```

---

### 3. Action DTOs (`ActionDTOs.cs`)

**Purpose:** Handle action sending and receiving.

#### Core Classes:

**`SendActionRequestDto`**
- Send action to conversation
- Properties: Type, Id, Data, ConversationId

**`ActionReceivedDto`**
- Action received from server
- Parsed from WebSocket events

**Example Usage:**
```csharp
var action = new SendActionRequestDto
{
    Type = "normal",
    Id = "submit_form",
    Data = new Dictionary<string, object>
    {
        { "formId", "contact_form" },
        { "values", new { name = "John", email = "john@example.com" } }
    },
    ConversationId = conversationId
};
```

---

### 4. Live Chat DTOs (`LiveChatDTOs.cs`)

**Purpose:** Handle live chat requests and events.

#### Core Classes:

**`RequestLiveChatRequestDto`**
- Request human agent assistance

**`LiveChatEventDto`**
- Live chat status events (started, ended, agent joined, etc.)

**`LiveChatMessageDto`**
- Messages from human agents

**Example Usage:**
```csharp
var liveChatRequest = new RequestLiveChatRequestDto
{
    ConversationId = conversationId,
    ClientMessageId = $"livechat-{Guid.NewGuid()}",
    Metadata = new Dictionary<string, object>
    {
        { "reason", "technical_support" }
    }
};
```

---

### 5. WebSocket DTOs (`WebSocketDTOs.cs`)

**Purpose:** Parse WebSocket messages and events.

#### Core Classes:

**`WebSocketMessageDto`**
- Top-level wrapper for all WebSocket messages

**`WebSocketEventDto`**
- Event type and payload container

**`SocketConnectedDto`**
- Socket connection confirmation with socket ID

**`ConversationStartSuccessDto`**
- Conversation creation confirmation

**`BotMessageDto`**
- AI bot messages received

**`GeneralErrorDto`**
- Error events from server

**Example Usage:**
```csharp
// Parse WebSocket message
var wsMessage = JsonSerializer.Deserialize<WebSocketMessageDto>(jsonString);

if (wsMessage?.Event?.EventType == "socket_connected")
{
    var payload = JsonSerializer.Deserialize<SocketConnectedDto>(
        JsonSerializer.Serialize(wsMessage.Event.EventPayload)
    );
    var socketId = payload.SocketId;
}
```

---

### 6. Transcript DTOs (`TranscriptDTOs.cs`)

**Purpose:** Handle conversation transcript retrieval.

#### Core Classes:

**`GetTranscriptResponseDto`**
- Full conversation transcript

**`TranscriptMessageDto`**
- Individual message in transcript
- Includes sender type, content, files, timestamp

**Example Usage:**
```csharp
var transcript = await httpClient.GetAsync<GetTranscriptResponseDto>(
    $"/api/transcript?conversation_id={conversationId}"
);

foreach (var message in transcript.Transcript)
{
    Console.WriteLine($"[{message.SenderType}] {message.Content}");
    
    if (message.Files != null)
    {
        foreach (var file in message.Files)
        {
            Console.WriteLine($"  Attachment: {file.Filename}");
        }
    }
}
```

---

### 7. File DTOs (`FileDTOs.cs`)

**Purpose:** Handle file upload and storage operations.

#### Core Classes:

**`FileToTextRequestDto`**
- File conversion request options

**`FileToTextResponseDto`**
- Extracted text and storage info

**`GetPresignedUrlRequestDto`**
- Request presigned URL for file access

**`GetPresignedUrlResponseDto`**
- Presigned URL and expiration

**Example Usage:**
```csharp
// Convert file to text
var fileRequest = new FileToTextRequestDto
{
    IncludeMetadata = true,
    Storage = true
};

var response = await fileService.ConvertFileToTextAsync(
    fileStream,
    "document.pdf",
    fileRequest
);

Console.WriteLine($"Extracted: {response.Text}");
Console.WriteLine($"File key: {response.Storage?.FileKey}");
```

---

### 8. Response DTOs (`ResponseDTOs.cs`)

**Purpose:** Generic API response wrappers.

#### Core Classes:

**`ApiResponseDto<T>`**
- Generic wrapper for typed responses
- Includes status, message, data

**`SuccessResponseDto`**
- Simple success confirmation

**`ErrorResponseDto`**
- Standardized error format

**Example Usage:**
```csharp
// Generic response
var response = await httpClient.PostAsync<CreateConversationRequestDto, 
    ApiResponseDto<ConversationInfoDto>>(url, request);

if (response.Status == "success" && response.Data != null)
{
    var conversationId = response.Data.ConversationId;
}

// Error handling
catch (HttpRequestException ex)
{
    var error = JsonSerializer.Deserialize<ErrorResponseDto>(ex.Message);
    Console.WriteLine($"Error: {error.Message} (Code: {error.ErrorCode})");
}
```

---

## Best Practices

### ✅ Do's

1. **Use DTOs for all HTTP/WebSocket communication**
   ```csharp
   // Good
   var dto = new SendMessageRequestDto { ... };
   await httpClient.PostAsync(url, dto);
   
   // Bad - don't use anonymous objects
   await httpClient.PostAsync(url, new { type = "text", ... });
   ```

2. **Leverage JSON property names for API compatibility**
   ```csharp
   [JsonPropertyName("conversation_id")] // API uses snake_case
   public string ConversationId { get; set; } // C# uses PascalCase
   ```

3. **Use nullable types for optional fields**
   ```csharp
   public string? OptionalField { get; set; } // Can be null
   public string RequiredField { get; set; } = string.Empty; // Never null
   ```

4. **Document all properties with XML comments**
   ```csharp
   /// <summary>
   /// Gets or sets the conversation ID.
   /// </summary>
   [JsonPropertyName("conversation_id")]
   public string ConversationId { get; set; } = string.Empty;
   ```

### ❌ Don'ts

1. **Don't add business logic to DTOs**
   ```csharp
   // Bad - DTOs should be data-only
   public class MessageDto
   {
       public void SendToServer() { } // Don't do this!
   }
   ```

2. **Don't reuse DTOs across unrelated operations**
   ```csharp
   // Bad - create specific DTOs
   public class GenericRequestDto { } // Too vague
   
   // Good - explicit DTOs
   public class SendMessageRequestDto { }
   public class SetMetadataRequestDto { }
   ```

3. **Don't hardcode values in DTOs**
   ```csharp
   // Bad
   public string Type { get; set; } = "message_create"; // Hardcoded
   
   // Good - let caller set it or use constants
   public string Type { get; set; } = string.Empty;
   ```

---

## DTO Mapping Examples

### From TypeScript to .NET

```typescript
// TypeScript
interface SendMessageRequest {
  type: string;
  client_msg_id: string;
  conversation_id: string;
  content: object;
}
```

```csharp
// .NET DTO
public class SendMessageRequestDto
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;
    
    [JsonPropertyName("client_msg_id")]
    public string ClientMessageId { get; set; } = string.Empty;
    
    [JsonPropertyName("conversation_id")]
    public string ConversationId { get; set; } = string.Empty;
    
    [JsonPropertyName("content")]
    public object Content { get; set; } = new { };
}
```

---

## Summary

**Created DTOs:**
- ✅ 8 DTO files
- ✅ 40+ DTO classes
- ✅ Full coverage of TypeScript SDK APIs
- ✅ Microsoft .NET standards compliance
- ✅ System.Text.Json serialization
- ✅ Comprehensive XML documentation
- ✅ Nullable reference types
- ✅ JSON property name mapping

**Benefits:**
- 🎯 Type safety
- 🎯 IntelliSense support
- 🎯 Clear API contracts
- 🎯 Easy serialization/deserialization
- 🎯 Maintainability
- 🎯 Consistency with TypeScript SDK

---

**Created:** December 17, 2025  
**Status:** Complete - Ready for use in service implementations
