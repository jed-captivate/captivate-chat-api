using Vienna.Services;
using Vienna.Configuration;

namespace Vienna.Examples;

/// <summary>
/// Examples for CaptivateChatAPI - Main API class for WebSocket connection and conversation management.
/// </summary>
public static class CaptivateChatApiExample
{
    public static async Task RunAsync()
    {
        Console.WriteLine("=== CaptivateChatAPI Examples ===\n");

        const string apiKey = "your-api-key-here";
        const string userId = "test-user-123";

        try
        {
            // Example 1: Create and connect
            Console.WriteLine("Example 1: Creating and connecting CaptivateChatAPI");
            var api = await CaptivateChatApi.CreateAsync(apiKey, EnvironmentMode.Development);
            Console.WriteLine($"✓ Connected. WebSocket Active: {api.IsSocketActive()}\n");

            // Example 2: Create conversation
            Console.WriteLine("Example 2: Creating a conversation");
            var conversation = await api.CreateConversationAsync(
                userId: userId,
                metadata: new Dictionary<string, object>
                {
                    { "userName", "Test User" },
                    { "source", "sdk-example" }
                }
            );
            Console.WriteLine($"✓ Conversation created: {conversation.ConversationId}\n");

            // Example 3: Get existing conversation
            Console.WriteLine("Example 3: Getting existing conversation");
            var existingConv = api.GetConversation(conversation.ConversationId);
            Console.WriteLine($"✓ Retrieved conversation: {existingConv?.GetConversationId()}\n");

            // Example 4: Get user conversations (v1)
            Console.WriteLine("Example 4: Getting user conversations (simple)");
            var (conversations, _) = await api.GetUserConversationsAsync(userId);
            Console.WriteLine($"✓ Found {conversations.Count} conversations\n");

            // Example 5: Get user conversations with pagination (v2)
            Console.WriteLine("Example 5: Getting user conversations with pagination");
            var (conversations2, pagination2) = await api.GetUserConversationsAsync(new
            {
                userId = userId,
                pagination = new { page = 1, limit = 10 }
            });
            Console.WriteLine($"✓ Found {conversations2.Count} conversations");
            if (pagination2 != null)
            {
                Console.WriteLine($"  Page: {pagination2.Page}/{pagination2.TotalPages}");
                Console.WriteLine($"  Total: {pagination2.Total}");
            }
            Console.WriteLine();

            // Example 6: Get user conversations with filter and search (v2)
            Console.WriteLine("Example 6: Getting conversations with filter and search");
            var (conversations3, _) = await api.GetUserConversationsAsync(new
            {
                userId = userId,
                filter = new { status = "active" },
                search = new { query = "help", fields = new[] { "messages" } },
                pagination = new { page = 1, limit = 5 }
            });
            Console.WriteLine($"✓ Found {conversations3.Count} matching conversations\n");

            // Example 7: Delete user conversations (soft delete)
            Console.WriteLine("Example 7: Deleting user conversations (soft delete)");
            await api.DeleteUserConversationsAsync(userId, new { softDelete = true });
            Console.WriteLine("✓ Conversations soft deleted\n");

            // Example 8: Check connection status
            Console.WriteLine("Example 8: Checking connection status");
            Console.WriteLine($"Socket Active: {api.IsSocketActive()}");
            Console.WriteLine($"Socket ID: {api.GetSocketId()}\n");

            // Example 9: Disconnect
            Console.WriteLine("Example 9: Disconnecting");
            await api.DisconnectAsync();
            Console.WriteLine($"✓ Disconnected. Socket Active: {api.IsSocketActive()}\n");

            Console.WriteLine("=== All CaptivateChatAPI examples completed! ===");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n❌ Error: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
        }
    }
}
