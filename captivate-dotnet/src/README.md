# Source

This directory contains all source code projects for the Captivate Chat SDK.

## Projects

### Vienna
The main SDK library providing .NET support for the Captivate Chat API.

**Key Components:**
- **Services/** - Main API classes (CaptivateChatAPI, Conversation, FileManager, Manager)
- **Utilities/** - Helper classes (WebSocketClient, HttpClientService, ConnectionManager, Loggers)
- **DTOs/** - Data Transfer Objects for API communication
- **Interfaces/** - Abstractions for dependency injection
- **EventArgs/** - Event argument classes for .NET events
- **Configuration/** - Configuration classes and endpoint management
- **Models/** - Domain models

**NuGet Package:**
- Package ID: `Vienna`
- Built with SOLID principles
- Full async/await support
- TypeScript SDK parity

### Vienna.Examples
Console application demonstrating SDK usage with practical examples.

**Example Files:**
- `CaptivateChatAPIExample.cs` - WebSocket connection and conversation management
- `ConversationExample.cs` - Event-driven messaging
- `CaptivateChatFileManagerExample.cs` - File upload and text extraction
- `CaptivateChatManagerExample.cs` - Managing multiple API keys

## Building

```bash
# Build all projects
dotnet build

# Build specific project
dotnet build src/Vienna/Vienna.csproj

# Build in Release mode
dotnet build -c Release

# Pack NuGet package
dotnet pack src/Vienna/Vienna.csproj -c Release
```

## Project Structure

```
src/
├── Vienna/           # Main SDK library
│   ├── Configuration/          # Configuration classes
│   ├── DTOs/                   # Data Transfer Objects
│   ├── EventArgs/              # Event argument classes
│   ├── Interfaces/             # Dependency injection interfaces
│   ├── Models/                 # Domain models
│   ├── Services/               # Main API classes
│   └── Utilities/              # Helper utilities
└── Vienna.Examples/  # Usage examples
    ├── CaptivateChatAPIExample.cs
    ├── ConversationExample.cs
    ├── CaptivateChatFileManagerExample.cs
    └── CaptivateChatManagerExample.cs
```
