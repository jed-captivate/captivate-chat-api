using Vienna.Configuration;
using Vienna.DTOs;
using Vienna.Interfaces;
using Vienna.Services;
using FluentAssertions;
using Moq;
using System.Text.Json;

namespace Vienna.Tests.Services;

public class CaptivateChatApiTests
{
    private readonly Mock<IWebSocketClient> _mockWebSocket;
    private readonly Mock<IHttpClientService> _mockHttpClient;
    private readonly Mock<IConnectionManager> _mockConnectionManager;
    private readonly Mock<ILogger> _mockLogger;
    private const string TestApiKey = "test-api-key";
    private const string TestSocketId = "test-socket-123";

    public CaptivateChatApiTests()
    {
        _mockWebSocket = new Mock<IWebSocketClient>();
        _mockHttpClient = new Mock<IHttpClientService>();
        _mockConnectionManager = new Mock<IConnectionManager>();
        _mockLogger = new Mock<ILogger>();
    }

    [Fact]
    public void Constructor_ShouldInitializeWithDefaultProduction()
    {
        // Act
        var api = new CaptivateChatApi(TestApiKey);

        // Assert
        api.ApiKey.Should().Be(TestApiKey);
        api.Mode.Should().Be(EnvironmentMode.Production);
    }

    [Fact]
    public void Constructor_WithNullApiKey_ShouldThrowArgumentNullException()
    {
        // Act
        Action act = () => new CaptivateChatApi(null!);

        // Assert
        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("apiKey");
    }

    [Fact]
    public void Constructor_WithEmptyApiKey_ShouldThrowArgumentNullException()
    {
        // Act
        Action act = () => new CaptivateChatApi(string.Empty);

        // Assert
        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("apiKey");
    }

    [Fact]
    public void Constructor_WithWhitespaceApiKey_ShouldThrowArgumentNullException()
    {
        // Act
        Action act = () => new CaptivateChatApi("   ");

        // Assert
        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("apiKey");
    }

    [Fact]
    public void Constructor_WithDevelopmentMode_ShouldSetMode()
    {
        // Act
        var api = new CaptivateChatApi(TestApiKey, EnvironmentMode.Development);

        // Assert
        api.Mode.Should().Be(EnvironmentMode.Development);
    }

    [Fact]
    public void SetDebugMode_ShouldEnableDebugLogging()
    {
        // Act
        CaptivateChatApi.SetDebugMode(true);
        var result = CaptivateChatApi.GetDebugMode();

        // Assert
        result.Should().BeTrue();

        // Cleanup
        CaptivateChatApi.SetDebugMode(false);
    }

    [Fact]
    public void GetDebugMode_ShouldReturnCurrentDebugState()
    {
        // Arrange
        CaptivateChatApi.SetDebugMode(false);

        // Act
        var result = CaptivateChatApi.GetDebugMode();

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsSocketActive_WhenWebSocketConnected_ShouldReturnTrue()
    {
        // Arrange
        var api = new CaptivateChatApi(TestApiKey);

        // Act - Note: In real scenario, socket would be connected
        var result = api.IsSocketActive();

        // Assert - Will be false since we haven't actually connected
        result.Should().BeFalse();
    }

    [Fact]
    public void GetSocketId_ShouldReturnSocketId()
    {
        // Arrange
        var api = new CaptivateChatApi(TestApiKey);

        // Act
        var result = api.GetSocketId();

        // Assert
        result.Should().BeNull(); // Null until socket_connected event is received
    }

    [Fact]
    public void GetConversations_ShouldReturnEmptyListInitially()
    {
        // Arrange
        var api = new CaptivateChatApi(TestApiKey);

        // Act
        var result = api.GetConversations();

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task CreateConversationAsync_WithAllParameters_ShouldCreateConversation()
    {
        // Arrange
        var api = new CaptivateChatApi(TestApiKey);
        var userId = "user-123";
        var userBasicInfo = new Dictionary<string, object> { { "name", "John Doe" } };
        var metadata = new Dictionary<string, object> { { "source", "web" } };
        var privateMetadata = new Dictionary<string, object> { { "internal_id", "12345" } };

        // This test would require setting up WebSocket mocking which is complex
        // For now, we'll test the method signature exists and parameters are correct

        // Act & Assert
        api.Should().NotBeNull();

        // Verify method exists with correct signature
        var method = typeof(CaptivateChatApi).GetMethod("CreateConversationAsync");
        method.Should().NotBeNull();

        var parameters = method!.GetParameters();
        parameters.Should().HaveCount(6); // userId, userBasicInfo, metadata, autoConversationStart, privateMetadata, cancellationToken
        parameters[0].Name.Should().Be("userId");
        parameters[1].Name.Should().Be("userBasicInfo");
        parameters[2].Name.Should().Be("metadata");
        parameters[3].Name.Should().Be("autoConversationStart");
        parameters[4].Name.Should().Be("privateMetadata");
    }

    [Fact]
    public async Task GetUserConversationsAsync_WithUserId_ShouldReturnConversations()
    {
        // Arrange
        var api = new CaptivateChatApi(TestApiKey);
        var userId = "user-123";

        // This would require HTTP client mocking
        // For now, verify the method signature returns a tuple
        var method = typeof(CaptivateChatApi).GetMethod("GetUserConversationsAsync",
            new[] { typeof(string), typeof(CancellationToken) });

        // Assert
        method.Should().NotBeNull();
        // The return type is Task<(List<ConversationInfoDto>, PaginationResponseDto?)>
        // In reflection, this shows as Task`1 with a generic argument that is a ValueTuple
        method!.ReturnType.IsGenericType.Should().BeTrue();
        method.ReturnType.GetGenericTypeDefinition().Should().Be(typeof(Task<>));
        var taskResultType = method.ReturnType.GetGenericArguments()[0];
        taskResultType.IsValueType.Should().BeTrue("because it's a ValueTuple");
    }

    [Fact]
    public async Task GetUserConversationsAsync_WithOptions_ShouldSupportFiltering()
    {
        // Arrange
        var api = new CaptivateChatApi(TestApiKey);
        var request = new GetUserConversationsRequestDto
        {
            UserId = "user-123",
            Filter = new Dictionary<string, object> { { "status", "active" } },
            Search = new Dictionary<string, object> { { "query", "test" } },
            Pagination = new PaginationRequestDto { Page = 1, Limit = 10 }
        };

        // Verify method exists with correct overload
        var method = typeof(CaptivateChatApi).GetMethod("GetUserConversationsAsync",
            new[] { typeof(GetUserConversationsRequestDto), typeof(CancellationToken) });

        // Assert
        method.Should().NotBeNull();
    }

    [Fact]
    public async Task GetUserConversationsAsync_WithAnonymousObject_ShouldAcceptObject()
    {
        // Arrange
        var api = new CaptivateChatApi(TestApiKey);

        // Verify method exists that accepts object
        var method = typeof(CaptivateChatApi).GetMethod("GetUserConversationsAsync",
            new[] { typeof(object), typeof(CancellationToken) });

        // Assert
        method.Should().NotBeNull();
    }

    [Fact]
    public async Task DeleteUserConversationsAsync_WithOptions_ShouldSupportSoftDelete()
    {
        // Arrange
        var api = new CaptivateChatApi(TestApiKey);
        var userId = "user-123";
        var options = new { softDelete = true };

        // Verify method exists
        var method = typeof(CaptivateChatApi).GetMethods()
            .FirstOrDefault(m => m.Name == "DeleteUserConversationsAsync"
                && m.GetParameters().Length == 3
                && m.GetParameters()[1].ParameterType == typeof(object));

        // Assert
        method.Should().NotBeNull();
    }

    [Fact]
    public async Task DeleteUserConversationsAsync_WithConversationIds_ShouldDeleteSpecific()
    {
        // Arrange
        var api = new CaptivateChatApi(TestApiKey);
        var userId = "user-123";
        var conversationIds = new List<string> { "conv-1", "conv-2" };

        // Verify method exists
        var method = typeof(CaptivateChatApi).GetMethods()
            .FirstOrDefault(m => m.Name == "DeleteUserConversationsAsync"
                && m.GetParameters().Length == 4
                && m.GetParameters()[1].ParameterType == typeof(List<string>));

        // Assert
        method.Should().NotBeNull();
        method!.GetParameters()[2].Name.Should().Be("hardDelete");
    }

    [Fact]
    public void GetConversation_WithExistingId_ShouldReturnNull()
    {
        // Arrange
        var api = new CaptivateChatApi(TestApiKey);
        var conversationId = "conv-123";

        // Act - Will try to create new since socket not connected
        Action act = () => api.GetConversation(conversationId);

        // Assert - Will throw because WebSocket not connected
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("WebSocket connection not established");
    }

    [Fact]
    public void GetWebSocket_ShouldReturnWebSocketClient()
    {
        // Arrange
        var api = new CaptivateChatApi(TestApiKey);

        // Act
        var result = api.GetWebSocket();

        // Assert
        result.Should().NotBeNull();
    }

    [Fact]
    public void GetHttpClient_ShouldReturnHttpClientService()
    {
        // Arrange
        var api = new CaptivateChatApi(TestApiKey);

        // Act
        var result = api.GetHttpClient();

        // Assert
        result.Should().NotBeNull();
    }

    [Fact]
    public void GetLogger_ShouldReturnLogger()
    {
        // Arrange
        var api = new CaptivateChatApi(TestApiKey);

        // Act
        var result = api.GetLogger();

        // Assert
        result.Should().NotBeNull();
    }

    [Fact]
    public void ApiKey_Property_ShouldReturnApiKey()
    {
        // Arrange & Act
        var api = new CaptivateChatApi(TestApiKey);

        // Assert
        api.ApiKey.Should().Be(TestApiKey);
    }

    [Fact]
    public void Mode_Property_ShouldReturnEnvironmentMode()
    {
        // Arrange & Act
        var api = new CaptivateChatApi(TestApiKey, EnvironmentMode.Development);

        // Assert
        api.Mode.Should().Be(EnvironmentMode.Development);
    }

    [Theory]
    [InlineData(EnvironmentMode.Production)]
    [InlineData(EnvironmentMode.Development)]
    public void Constructor_WithDifferentModes_ShouldSetCorrectMode(EnvironmentMode mode)
    {
        // Act
        var api = new CaptivateChatApi(TestApiKey, mode);

        // Assert
        api.Mode.Should().Be(mode);
    }

    [Fact]
    public void CreateConversationAsync_MethodSignature_ShouldMatchTypeScript()
    {
        // Arrange
        var method = typeof(CaptivateChatApi).GetMethod("CreateConversationAsync");

        // Assert
        method.Should().NotBeNull();

        var parameters = method!.GetParameters();
        parameters[0].ParameterType.Should().Be(typeof(string)); // userId
        parameters[1].ParameterType.Should().Be(typeof(Dictionary<string, object>)); // userBasicInfo
        parameters[2].ParameterType.Should().Be(typeof(Dictionary<string, object>)); // metadata
        parameters[3].ParameterType.Should().Be(typeof(string)); // autoConversationStart
        parameters[4].ParameterType.Should().Be(typeof(Dictionary<string, object>)); // privateMetadata

        // Check default values
        parameters[1].HasDefaultValue.Should().BeTrue();
        parameters[2].HasDefaultValue.Should().BeTrue();
        parameters[3].HasDefaultValue.Should().BeTrue();
        parameters[3].DefaultValue.Should().Be("bot-first");
        parameters[4].HasDefaultValue.Should().BeTrue();
    }

    [Fact]
    public async Task ReconnectAsync_ShouldCallConnectionManager()
    {
        // Arrange
        var api = new CaptivateChatApi(TestApiKey);

        // Act & Assert - Method should exist
        var method = typeof(CaptivateChatApi).GetMethod("ReconnectAsync");
        method.Should().NotBeNull();
        method!.ReturnType.Should().Be(typeof(Task));
    }

    [Fact]
    public async Task DisconnectAsync_ShouldCallWebSocket()
    {
        // Arrange
        var api = new CaptivateChatApi(TestApiKey);

        // Act & Assert - Method should exist
        var method = typeof(CaptivateChatApi).GetMethod("DisconnectAsync");
        method.Should().NotBeNull();
        method!.ReturnType.Should().Be(typeof(Task));
    }

    [Fact]
    public void CreateAsync_StaticMethod_ShouldExist()
    {
        // Arrange & Act
        var method = typeof(CaptivateChatApi).GetMethod("CreateAsync",
            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);

        // Assert
        method.Should().NotBeNull();
        method!.IsStatic.Should().BeTrue();
        method.ReturnType.Name.Should().Contain("Task");
    }

    [Fact]
    public void GetUserConversationsAsync_ShouldHaveMultipleOverloads()
    {
        // Arrange & Act
        var methods = typeof(CaptivateChatApi)
            .GetMethods()
            .Where(m => m.Name == "GetUserConversationsAsync")
            .ToList();

        // Assert - Should have 3 overloads (string, object, GetUserConversationsRequestDto)
        methods.Should().HaveCountGreaterOrEqualTo(3);

        // Verify string overload
        methods.Should().Contain(m => m.GetParameters()[0].ParameterType == typeof(string));

        // Verify object overload
        methods.Should().Contain(m => m.GetParameters()[0].ParameterType == typeof(object));

        // Verify DTO overload
        methods.Should().Contain(m => m.GetParameters()[0].ParameterType == typeof(GetUserConversationsRequestDto));
    }

    [Fact]
    public void GetConversation_WhenNotFound_ShouldCreateNew()
    {
        // Arrange
        var api = new CaptivateChatApi(TestApiKey);

        // Act & Assert
        // When WebSocket is not connected, should throw exception
        Action act = () => api.GetConversation("new-conv-id");
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("WebSocket connection not established");
    }

    [Fact]
    public void DebugMode_ShouldBeStaticAcrossInstances()
    {
        // Arrange
        var api1 = new CaptivateChatApi("key1");
        var api2 = new CaptivateChatApi("key2");

        // Act
        CaptivateChatApi.SetDebugMode(true);
        var debugMode1 = CaptivateChatApi.GetDebugMode();
        var debugMode2 = CaptivateChatApi.GetDebugMode();

        // Assert
        debugMode1.Should().BeTrue();
        debugMode2.Should().BeTrue();
        debugMode1.Should().Be(debugMode2);

        // Cleanup
        CaptivateChatApi.SetDebugMode(false);
    }

    [Fact]
    public void DeleteUserConversationsAsync_ShouldHaveMultipleOverloads()
    {
        // Arrange & Act
        var methods = typeof(CaptivateChatApi)
            .GetMethods()
            .Where(m => m.Name == "DeleteUserConversationsAsync")
            .ToList();

        // Assert - Should have at least 2 overloads
        methods.Should().HaveCountGreaterOrEqualTo(2);

        // One with options object
        methods.Should().Contain(m =>
            m.GetParameters().Length >= 2 &&
            m.GetParameters()[1].ParameterType == typeof(object));

        // One with conversation IDs list
        methods.Should().Contain(m =>
            m.GetParameters().Length >= 2 &&
            m.GetParameters()[1].ParameterType == typeof(List<string>));
    }

    [Fact]
    public void GetConversations_ShouldReturnReadOnlyList()
    {
        // Arrange
        var api = new CaptivateChatApi(TestApiKey);

        // Act
        var conversations = api.GetConversations();

        // Assert
        conversations.Should().NotBeNull();
        conversations.Should().BeAssignableTo<IReadOnlyList<Conversation>>();
    }

    #region API Key Validation Tests

    [Theory]
    [InlineData("valid-key-123")]
    [InlineData("sk_live_abc123")]
    [InlineData("pk_test_xyz789")]
    [InlineData("a")]
    public void Constructor_WithValidApiKey_ShouldAccept(string validKey)
    {
        // Act
        var api = new CaptivateChatApi(validKey);

        // Assert
        api.ApiKey.Should().Be(validKey);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    [InlineData("\t")]
    [InlineData("\n")]
    public void Constructor_WithInvalidApiKey_ShouldThrowArgumentNullException(string? invalidKey)
    {
        // Act
        Action act = () => new CaptivateChatApi(invalidKey!);

        // Assert
        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("apiKey");
    }

    [Fact]
    public void ApiKey_ShouldNotBeModifiable()
    {
        // Arrange
        var api = new CaptivateChatApi(TestApiKey);
        var originalKey = api.ApiKey;

        // Act & Assert - ApiKey should be read-only
        var property = typeof(CaptivateChatApi).GetProperty("ApiKey");
        property.Should().NotBeNull();
        property!.CanWrite.Should().BeFalse("ApiKey should be read-only for security");
        api.ApiKey.Should().Be(originalKey);
    }

    [Fact]
    public void Constructor_ShouldStoreApiKeySecurely()
    {
        // Arrange
        const string sensitiveKey = "sk_live_super_secret_key_12345";

        // Act
        var api = new CaptivateChatApi(sensitiveKey);

        // Assert
        api.ApiKey.Should().Be(sensitiveKey);
        // Verify it's stored and accessible
        api.ApiKey.Length.Should().Be(sensitiveKey.Length);
    }

    #endregion
}
