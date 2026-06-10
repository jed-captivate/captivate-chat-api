# Vienna SDK QuickStart

This is a minimal example demonstrating how to use the **Vienna** NuGet package in your .NET applications.

> **Note**: This project uses the published NuGet package from [nuget.org/packages/Vienna](https://www.nuget.org/packages/Vienna/), not a local project reference.

## Installation

```bash
dotnet add package Vienna
```

## Quick Start

### 1. Set Your API Key

```bash
export CAPTIVATE_API_KEY='your-api-key-here'
```

### 2. Run the Demo

```bash
cd examples/QuickStart/Vienna.QuickStart
dotnet run
```

## What's Included

This QuickStart demonstrates three main scenarios:

### Example 1: Basic API Connection
```csharp
var api = await CaptivateChatApi.CreateAsync(
    apiKey,
    EnvironmentMode.Development
);

Console.WriteLine($"Connected! Socket ID: {api.GetSocketId()}");
await api.DisconnectAsync();
```

### Example 2: Conversation Management
```csharp
var conversation = await api.CreateConversationAsync("user-123");

conversation.MessageReceived += (sender, e) =>
{
    Console.WriteLine($"New message ({e.MessageType}): {e.Content}");
};

await conversation.SendMessageAsync("Hello!");
```

### Example 3: Multi-Tenant Support
```csharp
var manager = await CaptivateChatManager.CreateAsync(
    new List<string> { apiKey1, apiKey2 },
    EnvironmentMode.Development
);

var (conversations, pagination) = await manager.GetUserConversationsAsync("user-123");
```

## Environment Variables

- `CAPTIVATE_API_KEY` - Your primary API key
- `CAPTIVATE_API_KEY_TENANT1` - (Optional) First tenant API key for multi-tenant example
- `CAPTIVATE_API_KEY_TENANT2` - (Optional) Second tenant API key for multi-tenant example

## Next Steps

- Check out the [full examples](../Vienna.Examples/) for more advanced usage
- Read the [Vienna SDK documentation](../../README.md)
- Explore the [API reference](../../src/Vienna/)

## Features Demonstrated

✅ Installing and using Vienna from NuGet  
✅ Creating and connecting to the Captivate Chat API  
✅ Managing conversations  
✅ Handling real-time messages  
✅ Multi-tenant support with CaptivateChatManager  

## Requirements

- .NET 9.0 SDK or later
- Captivate Chat API key (get one at [captivate.io](https://captivate.io))

## Project Structure

```
Vienna.QuickStart/
├── Program.cs              # Main demo application
├── Vienna.QuickStart.csproj # Project file (uses Vienna NuGet package)
└── README.md              # This file
```

## Troubleshooting

**Q: Getting "403 Forbidden" or connection errors?**  
A: Make sure your API key is valid and the `CAPTIVATE_API_KEY` environment variable is set correctly.

**Q: Multi-tenant example is skipped?**  
A: Set `CAPTIVATE_API_KEY_TENANT1` and `CAPTIVATE_API_KEY_TENANT2` environment variables with valid API keys.

## Learn More

- [Vienna NuGet Package](https://www.nuget.org/packages/Vienna/)
- [GitHub Repository](https://github.com/captivatechat/captivate-chat-api)
- [Full Documentation](../../docs/)
