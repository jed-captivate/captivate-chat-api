# Captivate Chat SDK - Minimal API Demo

A minimal ASP.NET Core Web API demonstrating the Captivate Chat SDK capabilities with dual API documentation.

## Features

- ✅ Connect to Captivate Chat (Production/Development modes)
- ✅ Create conversations
- ✅ Send messages
- ✅ Get conversation transcripts
- ✅ Manage metadata
- ✅ Multi-tenant support with CaptivateChatManager
- ✅ File upload and processing
- ✅ **Dual API Documentation** - Choose between Swagger UI or Scalar

## Prerequisites

- .NET 10.0 SDK (LTS)
- Valid Captivate Chat API key(s)

## Quick Start

### 1. Run the API

```bash
cd examples/MinimalApi
dotnet run
```

The API will start at `http://localhost:5000` (or `https://localhost:5001`)

### 2. Choose Your Documentation UI

**Swagger UI (Traditional)**
- Navigate to: `http://localhost:5000/swagger`
- Familiar interface, direct endpoint testing

**Scalar (Modern)**
- Navigate to: `http://localhost:5000/scalar/v1`
- Beautiful design, enhanced UX, dark mode support

### 3. Test the API

Use either documentation UI or the curl commands below.

## API Endpoints

### Health Check
```bash
curl http://localhost:5000/
```

### Connect to Captivate Chat
```bash
curl -X POST http://localhost:5000/api/connect \
  -H "Content-Type: application/json" \
  -d '{
    "apiKey": "YOUR_API_KEY",
    "mode": "dev",
    "debug": true
  }'
```

**Response:**
```json
{
  "success": true,
  "instanceId": "guid-here",
  "socketId": "socket-id",
  "mode": "Development",
  "message": "Connected successfully to Captivate Chat"
}
```

### Create a Conversation
```bash
curl -X POST http://localhost:5000/api/conversation/create \
  -H "Content-Type: application/json" \
  -d '{
    "instanceId": "YOUR_INSTANCE_ID",
    "userId": "user123",
    "userBasicInfo": {
      "name": "John Doe",
      "email": "john@example.com"
    },
    "metadata": {
      "source": "web",
      "campaign": "demo"
    },
    "autoConversationStart": "bot-first"
  }'
```

**Response:**
```json
{
  "success": true,
  "conversationId": "conv-id-here",
  "message": "Conversation created successfully"
}
```

### Send a Message
```bash
curl -X POST http://localhost:5000/api/conversation/{conversationId}/message \
  -H "Content-Type: application/json" \
  -d '{
    "instanceId": "YOUR_INSTANCE_ID",
    "message": "Hello, how can you help me?"
  }'
```

### Get Conversation Transcript
```bash
curl "http://localhost:5000/api/conversation/{conversationId}/transcript?instanceId=YOUR_INSTANCE_ID"
```

### Get User Conversations
```bash
curl "http://localhost:5000/api/user/{userId}/conversations?instanceId=YOUR_INSTANCE_ID&page=1&limit=10"
```

### Set Metadata
```bash
curl -X POST http://localhost:5000/api/conversation/{conversationId}/metadata \
  -H "Content-Type: application/json" \
  -d '{
    "instanceId": "YOUR_INSTANCE_ID",
    "metadata": {
      "status": "active",
      "priority": "high"
    }
  }'
```

### Get Metadata
```bash
curl "http://localhost:5000/api/conversation/{conversationId}/metadata?instanceId=YOUR_INSTANCE_ID"
```

## Multi-Tenant Features (CaptivateChatManager)

### Connect with Multiple API Keys
```bash
curl -X POST http://localhost:5000/api/manager/connect \
  -H "Content-Type: application/json" \
  -d '{
    "apiKeys": [
      "API_KEY_1",
      "API_KEY_2",
      "API_KEY_3"
    ],
    "mode": "prod"
  }'
```

**Response:**
```json
{
  "success": true,
  "managerId": "manager-guid",
  "apiKeyCount": 3,
  "mode": "Production",
  "message": "Manager connected successfully with multiple API keys"
}
```

### Get Conversations Across Multiple Keys
```bash
curl "http://localhost:5000/api/manager/{userId}/conversations?managerId=YOUR_MANAGER_ID&page=1&limit=20"
```

## File Upload

### Upload and Process a File
```bash
curl -X POST http://localhost:5000/api/file/upload \
  -F "file=@/path/to/document.pdf"
```

**Response:**
```json
{
  "success": true,
  "filename": "document.pdf",
  "fileType": "application/pdf",
  "textContent": "Extracted text from the PDF...",
  "storage": {
    "fileKey": "file-key",
    "presignedUrl": "https://...",
    "expiresIn": 1234567890,
    "fileSize": 12345,
    "processingTime": 123
  }
}
```

## Complete Test Flow

Here's a complete example workflow:

```bash
# 1. Connect
CONNECT_RESPONSE=$(curl -s -X POST http://localhost:5000/api/connect \
  -H "Content-Type: application/json" \
  -d '{"apiKey": "YOUR_API_KEY", "mode": "dev", "debug": true}')

INSTANCE_ID=$(echo $CONNECT_RESPONSE | jq -r '.instanceId')
echo "Instance ID: $INSTANCE_ID"

# 2. Create Conversation
CONV_RESPONSE=$(curl -s -X POST http://localhost:5000/api/conversation/create \
  -H "Content-Type: application/json" \
  -d "{
    \"instanceId\": \"$INSTANCE_ID\",
    \"userId\": \"user123\",
    \"userBasicInfo\": {\"name\": \"Test User\"},
    \"metadata\": {\"source\": \"api-test\"}
  }")

CONV_ID=$(echo $CONV_RESPONSE | jq -r '.conversationId')
echo "Conversation ID: $CONV_ID"

# 3. Send Message
curl -X POST "http://localhost:5000/api/conversation/$CONV_ID/message" \
  -H "Content-Type: application/json" \
  -d "{
    \"instanceId\": \"$INSTANCE_ID\",
    \"message\": \"Hello from the API!\"
  }"

# 4. Get Transcript
curl "http://localhost:5000/api/conversation/$CONV_ID/transcript?instanceId=$INSTANCE_ID"

# 5. Set Metadata
curl -X POST "http://localhost:5000/api/conversation/$CONV_ID/metadata" \
  -H "Content-Type: application/json" \
  -d "{
    \"instanceId\": \"$INSTANCE_ID\",
    \"metadata\": {\"status\": \"completed\"}
  }"

# 6. Get User Conversations
curl "http://localhost:5000/api/user/user123/conversations?instanceId=$INSTANCE_ID"
```

## Environment Variables

You can configure the API using environment variables:

```bash
export ASPNETCORE_ENVIRONMENT=Development
export ASPNETCORE_URLS=http://localhost:5000
dotnet run
```

## Testing with Postman

Import the following collection into Postman:

1. Create a new collection
2. Add environment variables:
   - `baseUrl`: `http://localhost:5000`
   - `apiKey`: Your Captivate Chat API key
   - `instanceId`: Set after connect
   - `conversationId`: Set after creating conversation

3. Use the endpoints documented above

## Development

### Project Structure
```
MinimalApi/
├── Program.cs              # Main API implementation
├── MinimalApi.csproj       # Project file
├── appsettings.json        # Configuration
├── appsettings.Development.json  # Dev configuration
└── README.md              # This file
```

### Key Features Demonstrated

1. **Singleton Pattern**: API instances are stored in memory dictionaries
2. **Async/Await**: All operations are asynchronous
3. **Error Handling**: Comprehensive try-catch blocks
4. **Swagger/OpenAPI**: Auto-generated API documentation
5. **CORS**: Enabled for cross-origin requests
6. **Debug Mode**: Optional SDK debug logging

## Production Considerations

⚠️ **Important**: This is a minimal demo. For production:

1. **Use Dependency Injection** for SDK instances
2. **Implement proper authentication/authorization**
3. **Add rate limiting**
4. **Use a persistent store** (Redis, database) instead of in-memory dictionaries
5. **Implement logging** (Serilog, NLog, etc.)
6. **Add health checks** for dependencies
7. **Use configuration providers** (Azure Key Vault, AWS Secrets Manager)
8. **Implement circuit breakers** for resilience
9. **Add monitoring** (Application Insights, Prometheus)

## Troubleshooting

### "API instance not found"
- Ensure you're using the `instanceId` returned from `/api/connect`
- The instance is stored in memory; restarting the API will clear all instances

### WebSocket connection issues
- Check your API key is valid
- Verify network connectivity to Captivate Chat servers
- Enable debug mode to see detailed logs

### File upload fails
- Check file size limits in your server configuration
- Verify the file format is supported by Captivate Chat

## License

See parent project LICENSE file.

## Support

For SDK issues: https://github.com/captivatechat/captivate-chat-api/issues
For API support: Contact Captivate Chat support
