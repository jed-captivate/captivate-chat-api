# Captivate Chat SDK for .NET

Official .NET SDK for the Captivate Chat API. Provides real-time WebSocket communication, HTTP messaging, file management, and multi-tenant support.

## Features

✅ **TypeScript SDK Parity** - Matches the TypeScript SDK API surface  
✅ **SOLID Architecture** - Built with dependency injection and interfaces  
✅ **Async/Await** - Full async support throughout  
✅ **Event-Driven** - .NET event patterns for real-time updates  
✅ **File Management** - Automatic text extraction and secure storage  
✅ **Multi-Tenant** - Support for managing multiple API keys  
✅ **Modern .NET** - Built on .NET 10.0 LTS with nullable reference types  
✅ **Zero Dependencies** - No external runtime dependencies required  

## Installation

```bash
dotnet add package Vienna
```

## Quick Start

```csharp
using Vienna.Services;
using Vienna.Configuration;

// Create and connect
var api = await CaptivateChatAPI.CreateAsync(
    apiKey: "your-api-key",
    mode: EnvironmentMode.Production
);

// Create a conversation
var conversation = await api.CreateConversationAsync(
    userId: "user-123",
    metadata: new Dictionary<string, object> { ["name"] = "John" }
);

// Listen for messages
conversation.MessageReceived += (sender, e) => {
    Console.WriteLine($"Received: {e.Message.Text}");
};

// Send a message
await conversation.SendMessageAsync("Hello!");
```

## Project Structure

```
captivate-dotnet/
├── src/                        # Source code
│   ├── Vienna/       # Main SDK library
│   └── Vienna.Examples/  # Usage examples
├── tests/                      # Test projects (planned)
│   └── Vienna.Tests/
├── docs/                       # Documentation
│   ├── ARCHITECTURE.md
│   ├── IMPLEMENTATION_GUIDE.md
│   └── ...
├── Directory.Build.props       # Common MSBuild properties
├── Directory.Packages.props    # Centralized package versions (CPM)
├── .editorconfig              # Code style (Microsoft standards)
└── Vienna.slnx      # Solution file
```

## Building

```bash
# Restore packages
dotnet restore

# Build
dotnet build

# Run examples
dotnet run --project src/Vienna.Examples

# Run tests (when available)
dotnet test

# Pack NuGet package
dotnet pack src/Vienna -c Release
```

## Architecture

The SDK follows SOLID principles with:

- **Dependency Injection** - All services use interfaces
- **Single Responsibility** - Each class has one clear purpose
- **Open/Closed** - Extensible through interfaces
- **Liskov Substitution** - Interfaces are properly abstracted
- **Dependency Inversion** - Depends on abstractions, not concretions

### Core Components

- **CaptivateChatAPI** - Main API class with WebSocket connection
- **Conversation** - Event-driven messaging and conversation management
- **CaptivateChatFileManager** - File upload and text extraction
- **CaptivateChatManager** - Multi-API-key management

### Utilities

- **WebSocketClient** - WebSocket communication (implements IWebSocketClient)
- **HttpClientService** - HTTP operations (implements IHttpClientService)
- **ConnectionManager** - Auto-reconnection with exponential backoff
- **CaptivateLogger** - Logging abstraction (implements ILogger)

## Code Quality

- ✅ **EditorConfig** - Microsoft .NET Runtime standards
- ✅ **SonarAnalyzer** - Static code analysis
- ✅ **Central Package Management** - Centralized dependency versions
- ✅ **Nullable Reference Types** - Null safety enabled
- ✅ **XML Documentation** - IntelliSense support

## Examples

See [src/Vienna.Examples](src/Vienna.Examples/) for comprehensive examples:

- **CaptivateChatAPIExample** - WebSocket connection and conversation management
- **ConversationExample** - Event-driven messaging patterns
- **CaptivateChatFileManagerExample** - File uploads and text extraction
- **CaptivateChatManagerExample** - Managing multiple API keys

## Documentation

- [Architecture](docs/ARCHITECTURE.md) - SOLID principles and design patterns
- [Implementation Guide](docs/IMPLEMENTATION_GUIDE.md) - Step-by-step implementation
- [Package Management](docs/PACKAGE_MANAGEMENT.md) - Central Package Management (CPM)
- [Naming Alignment](docs/NAMING_ALIGNMENT.md) - TypeScript SDK alignment

## License

MIT License - Copyright © Captivate Chat 2025

## Contributing

This SDK maintains parity with the TypeScript SDK. When contributing, ensure:

1. All public APIs match the TypeScript SDK
2. Follow Microsoft coding standards (.editorconfig)
3. Add XML documentation for public APIs
4. Include unit tests with mocked dependencies
5. Use dependency injection patterns

## Support

For issues and questions:
- GitHub: [captivatechat/captivate-chat-api](https://github.com/captivatechat/captivate-chat-api)
- Documentation: See [docs/](docs/) folder
