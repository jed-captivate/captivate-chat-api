using Vienna.Services;
using Vienna.Configuration;
using Vienna.DTOs;

namespace Vienna.Examples;

/// <summary>
/// Examples for CaptivateChatManager - Managing multiple API keys.
/// </summary>
public static class CaptivateChatManagerExample
{
    public static async Task RunAsync()
    {
        Console.WriteLine("=== CaptivateChatManager Examples ===\n");

        // IMPORTANT: Replace with your actual API keys
        var apiKeys = new List<string>
        {
            "api-key-1",
            "api-key-2",
            "api-key-3"
        };

        try
        {
            // Example 1: Create manager with multiple API keys
            Console.WriteLine("Example 1: Creating manager with multiple API keys");
            var manager = await CaptivateChatManager.CreateAsync(
                apiKeys,
                EnvironmentMode.Development
            );
            Console.WriteLine($"✓ Manager created with {apiKeys.Count} API keys\n");

            // Example 2: Connect all API instances
            Console.WriteLine("Example 2: Connecting all instances");
            await manager.ConnectAllAsync();
            Console.WriteLine("✓ All instances connected\n");

            // Example 3: Get user conversations across all API keys
            Console.WriteLine("Example 3: Getting user conversations across all API keys");
            var (conversations, pagination) = await manager.GetUserConversationsAsync(
                userId: "test-user-123",
                pagination: new PaginationRequestDto
                {
                    Page = 1,
                    Limit = 20
                }
            );
            Console.WriteLine($"✓ Found {conversations.Count} conversations");
            if (pagination != null)
            {
                Console.WriteLine($"  Total: {pagination.Total}");
                Console.WriteLine($"  Pages: {pagination.Page}/{pagination.TotalPages}");
            }
            Console.WriteLine();

            // Example 4: Filter by specific API keys
            Console.WriteLine("Example 4: Getting conversations from specific API keys");
            var specificKeys = new List<string> { apiKeys[0], apiKeys[1] };
            var (filteredConvs, _) = await manager.GetUserConversationsAsync(
                userId: "test-user-123",
                apiKeys: specificKeys
            );
            Console.WriteLine($"✓ Found {filteredConvs.Count} conversations from selected API keys\n");

            // Example 5: Get conversations with filter and search
            Console.WriteLine("Example 5: Getting conversations with filter and search");
            var (searchedConvs, searchPagination) = await manager.GetUserConversationsAsync(
                userId: "test-user-123",
                filter: new Dictionary<string, object>
                {
                    { "status", "active" }
                },
                search: new Dictionary<string, object>
                {
                    { "query", "help" },
                    { "fields", new[] { "messages" } }
                },
                pagination: new PaginationRequestDto { Page = 1, Limit = 10 }
            );
            Console.WriteLine($"✓ Found {searchedConvs.Count} matching conversations");
            if (searchPagination != null)
            {
                Console.WriteLine($"  Has Next: {searchPagination.HasNext}");
                Console.WriteLine($"  Has Previous: {searchPagination.HasPrevious}");
            }
            Console.WriteLine();

            // Example 6: Access individual API instance
            Console.WriteLine("Example 6: Accessing individual API instance");
            var firstApi = manager.GetApiInstance(apiKeys[0]);
            if (firstApi != null)
            {
                Console.WriteLine($"✓ Got API instance for: {apiKeys[0]}");
                Console.WriteLine($"  WebSocket Active: {firstApi.IsSocketActive()}");
                Console.WriteLine($"  Socket ID: {firstApi.GetSocketId()}\n");
            }

            // Example 7: Create conversation on specific API key
            if (firstApi != null)
            {
                Console.WriteLine("Example 7: Creating conversation on specific API key");
                var conversation = await firstApi.CreateConversationAsync(
                    userId: "test-user-123",
                    metadata: new Dictionary<string, object>
                    {
                        { "source", "manager-example" }
                    }
                );
                Console.WriteLine($"✓ Conversation created: {conversation.ConversationId}\n");
            }

            // Example 8: Get all API instances
            Console.WriteLine("Example 8: Listing all API instances");
            var allApis = manager.GetAllApiInstances().ToList();
            Console.WriteLine($"Total instances: {allApis.Count}");
            foreach (var key in manager.GetAllApiKeys())
            {
                var hasKey = manager.HasApiKey(key);
                Console.WriteLine($"  - {key[..20]}... : {(hasKey ? "✓" : "✗")}");
            }
            Console.WriteLine();

            // Example 9: Check if API key exists
            Console.WriteLine("Example 9: Checking if API key exists");
            var keyExists = manager.HasApiKey(apiKeys[0]);
            Console.WriteLine($"Has key '{apiKeys[0][..20]}...': {keyExists}\n");

            // Example 10: Disconnect all
            Console.WriteLine("Example 10: Disconnecting all instances");
            await manager.DisconnectAllAsync();
            Console.WriteLine("✓ All instances disconnected\n");

            Console.WriteLine("=== All CaptivateChatManager examples completed! ===");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n❌ Error: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
        }
    }
}
