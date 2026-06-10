using Vienna.Services;
using Vienna.Configuration;

namespace Vienna.QuickStart;

/// <summary>
/// QuickStart demo showing how to use the Vienna NuGet package.
/// This project demonstrates consuming Vienna from NuGet.org.
/// </summary>
class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("🚀 Vienna SDK QuickStart Demo");
        Console.WriteLine("================================\n");

        // Get API key from environment variable or use a test key
        var apiKey = Environment.GetEnvironmentVariable("CAPTIVATE_API_KEY")
            ?? "your-api-key-here";

        if (apiKey == "your-api-key-here")
        {
            Console.WriteLine("⚠️  Please set the CAPTIVATE_API_KEY environment variable");
            Console.WriteLine("   export CAPTIVATE_API_KEY='your-actual-api-key'");
            Console.WriteLine("\nContinuing with demo (will fail to connect)...\n");
        }

        try
        {
            // Example 1: Basic API Connection
            await BasicConnectionExample(apiKey);

            // Example 2: Creating a Conversation
            await ConversationExample(apiKey);

            // Example 3: Multi-tenant Manager
            // await MultiTenantExample(); // Requires multiple API keys

            Console.WriteLine("\n✅ QuickStart demo completed!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n❌ Error: {ex.Message}");
            if (ex.InnerException != null)
            {
                Console.WriteLine($"   Inner: {ex.InnerException.Message}");
            }
        }
    }

    /// <summary>
    /// Example 1: Basic API connection and initialization
    /// </summary>
    static async Task BasicConnectionExample(string apiKey)
    {
        Console.WriteLine("📡 Example 1: Basic API Connection");
        Console.WriteLine("-----------------------------------");

        // Create and connect to the API (use Production mode)
        var api = await CaptivateChatApi.CreateAsync(
            apiKey,
            EnvironmentMode.Production // Production mode is more stable
        );

        Console.WriteLine($"✅ Connected! Socket ID: {api.GetSocketId()}");
        Console.WriteLine($"   API Key: {api.ApiKey.Substring(0, 10)}...");
        Console.WriteLine($"   Mode: {api.Mode}");

        // Disconnect when done
        await api.DisconnectAsync();
        Console.WriteLine("✅ Disconnected\n");
    }

    /// <summary>
    /// Example 2: Working with Conversations
    /// </summary>
    static async Task ConversationExample(string apiKey)
    {
        Console.WriteLine("💬 Example 2: Conversation Management");
        Console.WriteLine("--------------------------------------");

        var api = await CaptivateChatApi.CreateAsync(apiKey, EnvironmentMode.Production);

        // Create a new conversation
        var conversation = await api.CreateConversationAsync("user-123");
        Console.WriteLine($"✅ Conversation created: {conversation.ConversationId}");

        // Subscribe to message events
        conversation.MessageReceived += (sender, e) =>
        {
            Console.WriteLine($"📨 New message ({e.MessageType}): {e.Content}");
        };

        // Send a message (automatically handled via WebSocket)
        await conversation.SendMessageAsync("Hello from Vienna SDK!");
        Console.WriteLine("✅ Message sent");

        // Wait a moment for potential responses
        await Task.Delay(2000);

        // Disconnect
        await api.DisconnectAsync();
        Console.WriteLine("✅ Conversation closed\n");
    }

    /// <summary>
    /// Example 3: Multi-tenant support with CaptivateChatManager
    /// </summary>
    static async Task MultiTenantExample()
    {
        Console.WriteLine("🏢 Example 3: Multi-Tenant Manager");
        Console.WriteLine("-----------------------------------");

        // Get multiple API keys for different tenants
        var apiKey1 = Environment.GetEnvironmentVariable("CAPTIVATE_API_KEY_TENANT1")
            ?? "tenant-1-api-key";
        var apiKey2 = Environment.GetEnvironmentVariable("CAPTIVATE_API_KEY_TENANT2")
            ?? "tenant-2-api-key";

        if (apiKey1 == "tenant-1-api-key" || apiKey2 == "tenant-2-api-key")
        {
            Console.WriteLine("ℹ️  Multi-tenant example skipped (no tenant keys configured)");
            Console.WriteLine("   Set CAPTIVATE_API_KEY_TENANT1 and CAPTIVATE_API_KEY_TENANT2");
            Console.WriteLine("   to try this example\n");
            return;
        }

        // Create manager with multiple API keys
        var manager = await CaptivateChatManager.CreateAsync(
            new List<string> { apiKey1, apiKey2 },
            EnvironmentMode.Development
        );

        Console.WriteLine($"✅ Manager created with 2 tenant API keys");

        // Get conversations for a specific user across all tenants
        var (conversations, pagination) = await manager.GetUserConversationsAsync("user-123");
        Console.WriteLine($"📊 Total conversations for user-123: {conversations.Count}");

        // Disconnect all
        await manager.DisconnectAllAsync();
        Console.WriteLine("✅ All tenants disconnected\n");
    }
}
