# Tests

This directory contains all test projects for the Captivate Chat SDK.

## Test Projects

### Vienna.Tests
Comprehensive test suite for the Vienna SDK using the published NuGet package (version 1.1.0).

**Test Coverage:**
- ✅ **105 Unit Tests** - Mock-based testing for all services
- ✅ **8 Integration Tests** - Real WebSocket connections to production endpoints
- ✅ **Total: 113 Tests** - All passing

**Test Categories:**
- **Services/** - Unit tests for all core services
  - CaptivateChatAPI tests
  - Conversation tests  
  - CaptivateChatFileManager tests
  - CaptivateChatManager tests
  
- **Integration/** - End-to-end integration tests
  - Real API endpoint tests
  - WebSocket connection tests
  - Conversation lifecycle tests

**Test Stack:**
- xUnit test framework
- Moq for mocking
- FluentAssertions for readable assertions
- coverlet for code coverage

### BehaviorTest
Simple behavior testing and validation project.

## Running Tests

```bash
# Run all tests
dotnet test

# Run tests with coverage
dotnet test --collect:"XPlat Code Coverage"

# Run specific test project
dotnet test tests/Vienna.Tests/Vienna.Tests.csproj

# Run with detailed output
dotnet test --logger "console;verbosity=detailed"
```

## Test Status

✅ **All 113 tests passing**  
✅ **Integration tests verified with production endpoints**  
✅ **Using Vienna 1.1.0 from NuGet.org**
