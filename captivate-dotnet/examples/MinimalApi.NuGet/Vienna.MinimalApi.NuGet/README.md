# Vienna.MinimalApi.NuGet

A minimal ASP.NET Core Web API demonstrating how to use the **Vienna NuGet package** in a web application.

## Purpose

This example shows how to integrate the Vienna SDK into an ASP.NET Core Minimal API:

| Aspect | Vienna.MinimalApi | Vienna.MinimalApi.NuGet |
|--------|-------------------|-------------------------|
| **Package Source** | Local Project Reference | Published NuGet Package |
| **Purpose** | Development Example | Real-world Integration Demo |
| **When to Use** | SDK Development | After Publishing to NuGet |

## Features

✅ **REST API Endpoints** for Vienna operations  
✅ **Swagger/OpenAPI** documentation  
✅ **CORS** enabled for frontend integration  
✅ **Health Check** endpoint  
✅ **Real-time messaging** through Vienna SDK  

## API Endpoints

### GET `/`
Get API information and available endpoints

### GET `/health`
Health check endpoint

### GET `/api/connect`
Test connection to Vienna API
```bash
curl http://localhost:5000/api/connect
```

Response:
```json
{
  "connected": true,
  "socketId": "WZ2n0dVkLPECJMg=",
  "mode": "Production"
}
```

### POST `/api/conversation`
Create a new conversation
```bash
curl -X POST http://localhost:5000/api/conversation \
  -H "Content-Type: application/json" \
  -d '{"userId": "user-123"}'
```

Response:
```json
{
  "success": true,
  "conversationId": "user-123_abc-def-ghi",
  "userId": "user-123"
}
```

### POST `/api/message`
Send a message to a conversation
```bash
curl -X POST http://localhost:5000/api/message \
  -H "Content-Type: application/json" \
  -d '{"userId": "user-123", "message": "Hello!"}'
```

Response:
```json
{
  "success": true,
  "conversationId": "user-123_abc-def-ghi",
  "message": "Hello!",
  "timestamp": "2025-12-29T12:00:00Z"
}
```

## Configuration

Edit `appsettings.json`:

```json
{
  "Vienna": {
    "ApiKey": "your-api-key-here"
  }
}
```

Or set via environment variable:
```bash
export Vienna__ApiKey="your-api-key-here"
```

## Running the API

```bash
cd examples/MinimalApi.NuGet/Vienna.MinimalApi.NuGet
dotnet run
```

Then open:
- Swagger UI: `http://localhost:5000/swagger`
- API Info: `http://localhost:5000`

## Testing with curl

```bash
# Health check
curl http://localhost:5000/health

# Connect test
curl http://localhost:5000/api/connect

# Create conversation
curl -X POST http://localhost:5000/api/conversation \
  -H "Content-Type: application/json" \
  -d '{"userId": "test-user-456"}'

# Send message
curl -X POST http://localhost:5000/api/message \
  -H "Content-Type: application/json" \
  -d '{"userId": "test-user-456", "message": "Hello from MinimalAPI!"}'
```

## Package Used

- **Vienna**: 1.0.0 (from NuGet.org)
- **Swashbuckle.AspNetCore**: For Swagger UI
- **Microsoft.AspNetCore.OpenApi**: For OpenAPI support

## Requirements

- .NET 9.0 SDK
- Valid Captivate Chat API key

## Notes

- This is a minimal example for demonstration purposes
- In production, implement proper connection management
- Consider using dependency injection for Vienna API instances
- Add error handling, logging, and monitoring
- Implement authentication and authorization as needed

## Learn More

- [Vienna NuGet Package](https://www.nuget.org/packages/Vienna/)
- [ASP.NET Core Minimal APIs](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis)
- [Captivate Chat Documentation](https://github.com/captivatechat/captivate-chat-api)
