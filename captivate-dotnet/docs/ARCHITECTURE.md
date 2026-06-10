# Captivate Chat SDK - .NET Architecture

## SOLID & DRY Principles Implementation

This .NET SDK is a complete refactoring of the TypeScript SDK with proper adherence to SOLID principles and DRY (Don't Repeat Yourself) methodology.

---

## Naming Conventions (.NET Standard)

### ✅ **Class Naming Strategy**

| TypeScript | .NET | Rationale |
|------------|------|-----------|
| `CaptivateChatAPI` | `CaptivateChatAPI` | **Preserved** - Main public API class keeps original name |
| `CaptivateChatManager` | `CaptivateChatManager` | **Preserved** - Manager class keeps original name |
| `CaptivateChatFileManager` | `CaptivateChatFileManager` | **Preserved** - File manager keeps original name |
| `Conversation` | `Conversation` | **Preserved** - Conversation class keeps original name |
| `captivateLogger` | `CaptivateLogger` | PascalCase for classes (C# convention) |
| `withSocketGuard` | Implemented via `IConnectionManager` | Different pattern in C# |

**Design Decision:** Public class names match TypeScript exactly for API consistency. SOLID principles are applied to internal architecture (interfaces, services, etc.).

### 📋 **General .NET Conventions Applied**

- **Classes**: PascalCase (`CaptivateChatAPI`)
- **Interfaces**: IPascalCase (`IHttpClientService`, `ILogger`)
- **Methods**: PascalCase (`ConnectAsync`, `SendMessageAsync`)
- **Private fields**: `_camelCase` with underscore
- **Properties**: PascalCase with `{ get; set; }`
- **Async methods**: Suffix with `Async`
- **Event handlers**: `EventName` + `EventArgs`

---

## SOLID Principles Applied

### 1️⃣ **Single Responsibility Principle (SRP)**

Each class has ONE reason to change:

```csharp
// ❌ Before (TypeScript - violates SRP)
class CaptivateChatAPI {
    connect() { }           // WebSocket management
    _send() { }             // HTTP requests
    getUserConversations() { } // Data fetching
    reconnect() { }         // Connection recovery
}

// ✅ After (.NET - follows SRP)
interface IWebSocketClient { }      // Only WebSocket operations
interface IHttpClientService { }    // Only HTTP operations
interface IConnectionManager { }    // Only connection lifecycle
class CaptivateChatAPI { }       // Orchestrates services
```

**Classes and Their Single Responsibilities:**

- `CaptivateChatAPI` - Main API orchestration (same name as TypeScript)
- `CaptivateChatManager` - Multi-tenant management (same name as TypeScript)
- `CaptivateChatFileManager` - File operations (same name as TypeScript)
- `Conversation` - Conversation handling (same name as TypeScript)
- `ConnectionManager` - Connection lifecycle and reconnection (internal)
- `HttpClientService` - HTTP communication (internal)
- `WebSocketClient` - WebSocket communication (internal)
- `CaptivateLogger` - Logging operations (internal)
- `EndpointConfiguration` - URL management/DRY (internal)

---

### 2️⃣ **Open/Closed Principle (OCP)**

Classes are open for extension, closed for modification:

```csharp
// ✅ Extensible through interfaces
public interface ILogger
{
    void LogDebug(string message);
    void LogError(string message, Exception? ex);
}

// Default implementation
public class CaptivateLogger : ILogger { }

// Users can provide custom loggers
public class CustomLogger : ILogger { }

// Client accepts any ILogger implementation
var client = new CaptivateChatAPI(options, customLogger);
```

---

### 3️⃣ **Liskov Substitution Principle (LSP)**

Derived classes can replace base classes without breaking functionality:

```csharp
// Any ILogger implementation works
ILogger logger1 = new CaptivateLogger();
ILogger logger2 = new ConsoleLogger();
ILogger logger3 = new FileLogger();

// All can be used interchangeably
var client = new CaptivateChatAPI(options, logger1);
```

---

### 4️⃣ **Interface Segregation Principle (ISP)**

Clients shouldn't depend on interfaces they don't use:

```csharp
// ❌ Fat interface (TypeScript)
interface ICaptivateChatAPI {
    connect(): Promise<void>;
    sendMessage(): Promise<void>;
    uploadFile(): Promise<void>;
    getUserConversations(): Promise<void>;
}

// ✅ Segregated interfaces (.NET)
interface IWebSocketClient { /* only WebSocket methods */ }
interface IHttpClientService { /* only HTTP methods */ }
interface IFileService { /* only file methods */ }
```

**Segregated Interfaces:**

- `IWebSocketClient` - WebSocket operations only
- `IHttpClientService` - HTTP operations only
- `IFileService` - File operations abstraction (used internally)
- `IConnectionManager` - Connection management only
- `ILogger` - Logging operations only

---

### 5️⃣ **Dependency Inversion Principle (DIP)**

Depend on abstractions, not concretions:

```csharp
// ✅ High-level class depends on abstractions
public class CaptivateChatAPI
{
    private readonly IWebSocketClient _webSocket;
    private readonly IHttpClientService _httpClient;
    private readonly IConnectionManager _connectionManager;
    private readonly ILogger _logger;

    public CaptivateChatAPI(
        CaptivateChatOptions options,
        ILogger? logger = null,
        IWebSocketClient? webSocket = null,
        IHttpClientService? httpClient = null)
    {
        // Dependency injection - testable and flexible
        _logger = logger ?? new CaptivateLogger();
        _webSocket = webSocket ?? new WebSocketClient(options, _logger);
        _httpClient = httpClient ?? new HttpClientService(_logger);
        _connectionManager = new ConnectionManager(_webSocket, options, _logger);
    }
}
```

**Benefits:**
- Easy unit testing (mock interfaces)
- Loose coupling
- Flexibility to swap implementations

---

## DRY Principle Applied

### ❌ **Before (TypeScript - Code Duplication)**

```typescript
// URL construction repeated everywhere
const url = this.mode === 'prod'
    ? 'https://channel.prod.captivat.io'
    : 'https://channel.dev.captivat.io';

// Duplicated in multiple files:
// - CaptivateChatAPI.ts (3 places)
// - Conversation.ts (2 places)
// - CaptivateChatFileManager.ts (2 places)
```

### ✅ **After (.NET - Centralized Configuration)**

```csharp
// Single source of truth
public static class EndpointConfiguration
{
    public static string GetWebSocketUrl(EnvironmentMode mode, string apiKey) { }
    public static string GetHttpBaseUrl(EnvironmentMode mode) { }
    public static string GetMessageEndpoint(EnvironmentMode mode) { }
}

// Used everywhere consistently
var url = EndpointConfiguration.GetMessageEndpoint(options.Mode);
```

### Other DRY Improvements

1. **Centralized Options**: `CaptivateChatOptions` class
2. **Reusable HTTP Service**: `HttpClientService` used by all classes
3. **Single Logger**: `CaptivateLogger` used throughout
4. **Event Args**: Reusable event argument classes

---

## Architecture Diagram

```
┌─────────────────────────────────────────────────────────┐
│                  CaptivateChatAPI                       │
│                  (Main API - SAME NAME AS TS)          │
└───────────┬─────────────────────────────────────────────┘
            │ Depends on (DIP)
            │
    ┌───────┴────────┬──────────┬─────────┬──────────┐
    │                │          │         │          │
┌───▼───┐    ┌──────▼─────┐ ┌──▼──┐  ┌──▼──┐  ┌────▼─────┐
│ILogger│    │IWebSocket  │ │IHTTP│  │IFile│  │IConnection│
│       │    │Client      │ │Client│ │Service│ │Manager   │
└───────┘    └────────────┘ └─────┘  └─────┘  └──────────┘
               (SRP - Single Responsibility per Interface)

┌─────────────────────────────────────────────────────────┐
│            Shared Configuration (DRY)                   │
│  - EndpointConfiguration                                │
│  - CaptivateChatOptions                                 │
└─────────────────────────────────────────────────────────┘
```

---

## Benefits of This Architecture

### 🎯 **Testability**
```csharp
// Easy to mock dependencies
var mockLogger = new Mock<ILogger>();
var mockWebSocket = new Mock<IWebSocketClient>();
var client = new CaptivateChatAPI(options, mockLogger.Object, mockWebSocket.Object);
```

### 🔧 **Maintainability**
- Each class has clear, focused responsibility
- Changes to HTTP logic only affect `HttpClientService`
- Changes to WebSocket logic only affect `WebSocketClient`

### 🔌 **Extensibility**
- Add custom logger without modifying SDK
- Replace HTTP implementation without breaking clients
- Add new features by implementing interfaces

### 📦 **Reusability**
- `HttpClientService` can be used by any class
- `EndpointConfiguration` provides URLs to all services
- Event args can be reused across different events

### 🧪 **Dependency Injection Ready**
```csharp
// Works with Microsoft.Extensions.DependencyInjection
services.AddSingleton<ILogger, CaptivateLogger>();
services.AddScoped<IHttpClientService, HttpClientService>();
services.AddScoped<CaptivateChatAPI>();
```

---

## Comparison: TypeScript vs .NET

| Aspect | TypeScript SDK | .NET SDK (Refactored) |
|--------|----------------|----------------------|
| **SRP** | ❌ Classes do multiple things | ✅ Each class has one responsibility |
| **DRY** | ❌ URL logic duplicated | ✅ Centralized in `EndpointConfiguration` |
| **DIP** | ❌ Direct coupling to implementations | ✅ Depends on interfaces |
| **ISP** | ❌ No interfaces defined | ✅ Focused, segregated interfaces |
| **OCP** | ⚠️ Limited extensibility | ✅ Open for extension via interfaces |
| **Testability** | ⚠️ Harder to mock | ✅ Easy to mock with interfaces |
| **Naming** | ⚠️ JavaScript conventions | ✅ .NET conventions |

---

## Next Steps

1. ✅ Interfaces and configuration classes created
2. ✅ Utility classes (Logger, HttpClient) implemented
3. ⏳ Implement core classes with dependency injection
4. ⏳ Add unit tests with mocked dependencies
5. ⏳ Create usage examples and documentation

This architecture ensures the .NET SDK is production-ready, maintainable, and follows industry best practices.
