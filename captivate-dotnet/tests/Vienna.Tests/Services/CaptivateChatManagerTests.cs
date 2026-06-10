using Vienna.Configuration;
using Vienna.DTOs;
using Vienna.Interfaces;
using Vienna.Services;
using FluentAssertions;
using Moq;

namespace Vienna.Tests.Services;

public class CaptivateChatManagerTests
{
    private const string TestApiKey1 = "test-api-key-1";
    private const string TestApiKey2 = "test-api-key-2";
    private const string TestApiKey3 = "test-api-key-3";

    [Fact]
    public void GetApiInstance_WithValidApiKey_ShouldReturnInstance()
    {
        // Arrange
        var apiKeys = new List<string> { TestApiKey1, TestApiKey2 };
        var manager = new CaptivateChatManager(apiKeys, EnvironmentMode.Production);

        // Act
        var api = manager.GetApiInstance(TestApiKey1);

        // Assert
        api.Should().NotBeNull();
        api!.ApiKey.Should().Be(TestApiKey1);
    }

    [Fact]
    public void GetApiInstance_WithInvalidApiKey_ShouldReturnNull()
    {
        // Arrange
        var apiKeys = new List<string> { TestApiKey1 };
        var manager = new CaptivateChatManager(apiKeys, EnvironmentMode.Production);

        // Act
        var api = manager.GetApiInstance("non-existent-key");

        // Assert
        api.Should().BeNull();
    }

    [Fact]
    public void GetAllApiInstances_ShouldReturnAllInstances()
    {
        // Arrange
        var apiKeys = new List<string> { TestApiKey1, TestApiKey2, TestApiKey3 };
        var manager = new CaptivateChatManager(apiKeys, EnvironmentMode.Production);

        // Act
        var instances = manager.GetAllApiInstances().ToList();

        // Assert
        instances.Should().HaveCount(3);
        instances.Select(i => i.ApiKey).Should().Contain(new[] { TestApiKey1, TestApiKey2, TestApiKey3 });
    }

    [Fact]
    public void GetAllApiKeys_ShouldReturnAllKeys()
    {
        // Arrange
        var apiKeys = new List<string> { TestApiKey1, TestApiKey2 };
        var manager = new CaptivateChatManager(apiKeys, EnvironmentMode.Production);

        // Act
        var keys = manager.GetAllApiKeys().ToList();

        // Assert
        keys.Should().HaveCount(2);
        keys.Should().Contain(new[] { TestApiKey1, TestApiKey2 });
    }

    [Fact]
    public void HasApiKey_WithExistingKey_ShouldReturnTrue()
    {
        // Arrange
        var apiKeys = new List<string> { TestApiKey1, TestApiKey2 };
        var manager = new CaptivateChatManager(apiKeys, EnvironmentMode.Production);

        // Act
        var hasKey = manager.HasApiKey(TestApiKey1);

        // Assert
        hasKey.Should().BeTrue();
    }

    [Fact]
    public void HasApiKey_WithNonExistingKey_ShouldReturnFalse()
    {
        // Arrange
        var apiKeys = new List<string> { TestApiKey1 };
        var manager = new CaptivateChatManager(apiKeys, EnvironmentMode.Production);

        // Act
        var hasKey = manager.HasApiKey("non-existent-key");

        // Assert
        hasKey.Should().BeFalse();
    }

    [Fact]
    public async Task DisconnectAllAsync_ShouldDisconnectAllInstances()
    {
        // Arrange
        var apiKeys = new List<string> { TestApiKey1, TestApiKey2 };
        var manager = new CaptivateChatManager(apiKeys, EnvironmentMode.Production);

        // Act
        Func<Task> act = async () => await manager.DisconnectAllAsync();

        // Assert
        await act.Should().NotThrowAsync();
    }

    [Fact]
    public async Task GetUserConversationsAsync_WithNoApiKeys_ShouldThrowException()
    {
        // Arrange
        var apiKeys = new List<string>(); // Empty list
        var manager = new CaptivateChatManager(apiKeys, EnvironmentMode.Production);
        var userId = "user-123";

        // Act
        Func<Task> act = async () => await manager.GetUserConversationsAsync(userId);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("No API keys available to query");
    }

    [Fact]
    public async Task GetUserConversationsAsync_WithNonExistentApiKey_ShouldThrowException()
    {
        // Arrange
        var apiKeys = new List<string> { TestApiKey1 };
        var manager = new CaptivateChatManager(apiKeys, EnvironmentMode.Production);
        var userId = "user-123";
        var invalidKeys = new List<string> { "non-existent-key" };

        // Act
        Func<Task> act = async () =>
            await manager.GetUserConversationsAsync(userId, apiKeys: invalidKeys);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*API key not found in manager*");
    }

    [Fact]
    public void Constructor_WithMultipleKeys_ShouldTestConstructor()
    {
        // Arrange & Act
        var apiKeys = new List<string> { TestApiKey1, TestApiKey2 };
        var manager = new CaptivateChatManager(apiKeys, EnvironmentMode.Production);

        // Assert
        manager.Should().NotBeNull();
        manager.GetAllApiInstances().Should().HaveCount(2);
    }

    [Fact]
    public void MultipleManagers_ShouldBeIndependent()
    {
        // Arrange
        var keys1 = new List<string> { TestApiKey1 };
        var keys2 = new List<string> { TestApiKey2 };

        // Act
        var manager1 = new CaptivateChatManager(keys1, EnvironmentMode.Production);
        var manager2 = new CaptivateChatManager(keys2, EnvironmentMode.Production);

        // Assert
        manager1.GetAllApiKeys().Should().HaveCount(1);
        manager2.GetAllApiKeys().Should().HaveCount(1);
        manager1.GetAllApiKeys().Should().Contain(TestApiKey1);
        manager2.GetAllApiKeys().Should().Contain(TestApiKey2);
        manager1.HasApiKey(TestApiKey2).Should().BeFalse();
        manager2.HasApiKey(TestApiKey1).Should().BeFalse();
    }

    [Fact]
    public async Task GetAllApiInstances_WithNoInstances_ShouldReturnEmpty()
    {
        // Arrange
        var manager = await CaptivateChatManager.CreateAsync(new List<string>());

        // Act
        var instances = manager.GetAllApiInstances().ToList();

        // Assert
        instances.Should().BeEmpty();
    }

    [Fact]
    public async Task GetAllApiKeys_WithNoKeys_ShouldReturnEmpty()
    {
        // Arrange
        var manager = await CaptivateChatManager.CreateAsync(new List<string>());

        // Act
        var keys = manager.GetAllApiKeys().ToList();

        // Assert
        keys.Should().BeEmpty();
    }
}
