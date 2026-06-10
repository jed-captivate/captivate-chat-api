using Vienna.Services;
using FluentAssertions;
using Xunit;

namespace Vienna.Tests.Integration;

/// <summary>
/// Integration tests for CaptivateChatApi.
/// These tests require valid API keys configured in appsettings.IntegrationTests.json
/// </summary>
public class CaptivateChatApiIntegrationTests : IntegrationTestBase
{
    [Fact]
    public async Task ConnectAsync_WithValidApiKey_ShouldConnect()
    {
        // Arrange
        SkipIfNotConfigured();
        var api = new CaptivateChatApi(ApiKey, Mode);

        try
        {
            // Act
            await api.ConnectAsync();

            // Assert
            api.IsSocketActive().Should().BeTrue();
        }
        finally
        {
            // Cleanup
            await api.DisconnectAsync();
        }
    }

    [Fact]
    public async Task CreateAsync_WithValidApiKey_ShouldConnectAutomatically()
    {
        // Arrange
        SkipIfNotConfigured();

        try
        {
            // Act
            var api = await CaptivateChatApi.CreateAsync(ApiKey, Mode);

            // Assert
            api.Should().NotBeNull();
            api.IsSocketActive().Should().BeTrue();
            api.ApiKey.Should().Be(ApiKey);

            // Cleanup
            await api.DisconnectAsync();
        }
        catch (Exception ex)
        {
            // Provide helpful error message
            throw new Exception($"Integration test failed. Ensure your API key is valid and the server is accessible. Error: {ex.Message}", ex);
        }
    }

    [Fact]
    public async Task CreateConversation_WithValidParameters_ShouldSucceed()
    {
        // Arrange
        SkipIfNotConfigured();
        CaptivateChatApi.SetDebugMode(true); // Enable debug logging
        var api = await CaptivateChatApi.CreateAsync(ApiKey, Mode);

        try
        {
            // Act
            var conversation = await api.CreateConversationAsync(Config.TestUserId);

            // Assert
            conversation.Should().NotBeNull();
            conversation.GetConversationId().Should().NotBeNullOrEmpty();
        }
        finally
        {
            // Cleanup
            CaptivateChatApi.SetDebugMode(false);
            await api.DisconnectAsync();
        }
    }

    [Fact]
    public async Task SendMessage_ToConversation_ShouldReceiveResponse()
    {
        // Arrange
        SkipIfNotConfigured();
        var api = await CaptivateChatApi.CreateAsync(ApiKey, Mode);

        try
        {
            var conversation = await api.CreateConversationAsync(Config.TestUserId);
            var messageReceived = false;
            var tcs = new TaskCompletionSource<bool>();

            conversation.MessageReceived += (sender, e) =>
            {
                messageReceived = true;
                tcs.TrySetResult(true);
            };

            // Act
            await conversation.SendMessageAsync("Hello from integration test!");

            // Wait for response with timeout
            var completedTask = await Task.WhenAny(tcs.Task, Task.Delay(Config.ConnectionTimeout));

            // Assert
            if (completedTask == tcs.Task)
            {
                messageReceived.Should().BeTrue();
            }
            else
            {
                Assert.Fail("Timeout waiting for message response");
            }
        }
        finally
        {
            // Cleanup
            await api.DisconnectAsync();
        }
    }

    [Fact]
    public async Task GetUserConversations_ShouldReturnConversationsList()
    {
        // Arrange
        SkipIfNotConfigured();
        var api = await CaptivateChatApi.CreateAsync(ApiKey, Mode);

        try
        {
            // Create a conversation first
            await api.CreateConversationAsync(Config.TestUserId);

            // Act
            var result = await api.GetUserConversationsAsync(Config.TestUserId);

            // Assert
            result.Should().NotBeNull();
            result.Conversations.Should().NotBeNull();
            result.Conversations.Should().NotBeEmpty();
        }
        finally
        {
            // Cleanup
            await api.DisconnectAsync();
        }
    }
}
