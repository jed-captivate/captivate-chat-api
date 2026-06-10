# Integration Tests Setup

This directory contains integration tests that connect to the actual Captivate Chat API.

## Prerequisites

- Valid Captivate Chat API key(s)
- Access to the Captivate Chat server (Production or Development)

## Configuration

### Step 1: Create Configuration File

Copy the example configuration file:

```bash
cd tests/Vienna.Tests
cp appsettings.IntegrationTests.example.json appsettings.IntegrationTests.json
```

### Step 2: Add Your API Keys

Edit `appsettings.IntegrationTests.json` and add your actual API keys:

```json
{
  "CaptivateChatApi": {
    "ApiKey": "your-actual-api-key-here",
    "SecondApiKey": "second-api-key-for-manager-tests",
    "Mode": "Development"
  },
  "TestConfiguration": {
    "RunIntegrationTests": true,
    "ConnectionTimeout": 10000,
    "TestUserId": "integration-test-user"
  }
}
```

**⚠️ IMPORTANT**: The `appsettings.IntegrationTests.json` file is gitignored. Never commit your actual API keys!

## Running Integration Tests

### Run All Tests (Unit + Integration)

```bash
dotnet test
```

### Run Only Integration Tests

```bash
dotnet test --filter "FullyQualifiedName~Integration"
```

### Run Only Unit Tests (Skip Integration)

```bash
dotnet test --filter "FullyQualifiedName!~Integration"
```

## Test Behavior

- If `appsettings.IntegrationTests.json` is not configured, integration tests will be **skipped automatically**
- Unit tests will always run
- Integration tests require a valid API key and server connectivity

## Alternative: Environment Variables

You can also configure API keys using environment variables:

```bash
export CaptivateChatApi__ApiKey="your-api-key"
export CaptivateChatApi__SecondApiKey="your-second-key"
export CaptivateChatApi__Mode="Development"
export TestConfiguration__RunIntegrationTests="true"

dotnet test
```

## Security Best Practices

✅ **DO**:
- Use `appsettings.IntegrationTests.json` for local testing
- Use environment variables in CI/CD pipelines
- Use separate API keys for testing (not production keys)

❌ **DON'T**:
- Commit `appsettings.IntegrationTests.json` to git
- Use production API keys in automated tests
- Share API keys in pull requests or issues

## Current Integration Tests

### CaptivateChatApiIntegrationTests
- `ConnectAsync_WithValidApiKey_ShouldConnect` - Tests WebSocket connection
- `CreateAsync_WithValidApiKey_ShouldConnectAutomatically` - Tests factory method
- `CreateConversation_WithValidParameters_ShouldSucceed` - Tests conversation creation
- `SendMessage_ToConversation_ShouldReceiveResponse` - Tests message sending and receiving
- `GetUserConversations_ShouldReturnConversationsList` - Tests conversation retrieval

More integration tests coming soon!
