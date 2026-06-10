using Vienna.Services;
using Vienna.Configuration;

namespace Vienna.Examples;

/// <summary>
/// Examples for Conversation - Event-driven messaging and conversation management.
/// </summary>
public static class ConversationExample
{
    public static async Task RunAsync()
    {
        Console.WriteLine("=== Conversation Examples ===\n");

        const string apiKey = "your-api-key-here";
        const string userId = "test-user-123";

        try
        {
            // Setup
            var api = await CaptivateChatApi.CreateAsync(apiKey, EnvironmentMode.Development);
            var conversation = await api.CreateConversationAsync(userId);
            Console.WriteLine($"Conversation ID: {conversation.ConversationId}\n");

            // Example 1: Subscribe to events
            Console.WriteLine("Example 1: Setting up event handlers");
            conversation.MessageReceived += (sender, e) =>
            {
                Console.WriteLine($"  📩 [{e.MessageType}] {e.Content}");
            };

            conversation.ActionReceived += (sender, e) =>
            {
                Console.WriteLine($"  🎯 Action: {e.ActionId}");
            };

            conversation.LiveChatEvent += (sender, e) =>
            {
                Console.WriteLine($"  👤 Live chat: {e.EventType}");
            };

            conversation.ConversationEnded += (sender, e) =>
            {
                Console.WriteLine($"  🛑 Conversation ended: {e.ConversationId}");
            };

            conversation.ErrorOccurred += (sender, error) =>
            {
                Console.WriteLine($"  ❌ Error: {error.Message}");
            };
            Console.WriteLine("✓ Event handlers configured\n");

            // Example 2: Send text message
            Console.WriteLine("Example 2: Sending text message");
            await conversation.SendMessageAsync("Hello! I need some help.");
            Console.WriteLine("✓ Message sent\n");

            await Task.Delay(2000);

            // Example 3: Send custom content
            Console.WriteLine("Example 3: Sending custom content");
            await conversation.SendMessageAsync(new
            {
                type = "card",
                title = "Customer Info",
                fields = new[]
                {
                    new { label = "Name", value = "John Doe" },
                    new { label = "Account", value = "ACC-123" }
                }
            });
            Console.WriteLine("✓ Custom content sent\n");

            await Task.Delay(2000);

            // Example 4: Set metadata
            Console.WriteLine("Example 4: Setting metadata");
            await conversation.SetMetadataAsync(new Dictionary<string, object>
            {
                { "priority", "high" },
                { "department", "support" }
            });
            Console.WriteLine("✓ Metadata set\n");

            // Example 5: Set private metadata
            Console.WriteLine("Example 5: Setting private metadata");
            await conversation.SetPrivateMetadataAsync(new Dictionary<string, object>
            {
                { "internalNote", "VIP customer" },
                { "accountValue", 50000 }
            });
            Console.WriteLine("✓ Private metadata set\n");

            // Example 6: Send action
            Console.WriteLine("Example 6: Sending action");
            await conversation.SendActionAsync(
                actionId: "button_click",
                data: new Dictionary<string, object>
                {
                    { "buttonId", "contact_support" },
                    { "timestamp", DateTime.UtcNow }
                }
            );
            Console.WriteLine("✓ Action sent\n");

            await Task.Delay(2000);

            // Example 7: Request live chat
            Console.WriteLine("Example 7: Requesting live chat");
            await conversation.RequestLiveChatAsync(new Dictionary<string, object>
            {
                { "reason", "Complex inquiry" },
                { "priority", "high" }
            });
            Console.WriteLine("✓ Live chat requested\n");

            await Task.Delay(2000);

            // Example 8: Get transcript
            Console.WriteLine("Example 8: Getting transcript");
            var transcript = await conversation.GetTranscriptAsync();
            Console.WriteLine($"✓ Transcript has {transcript.Count} messages");
            foreach (var msg in transcript)
            {
                Console.WriteLine($"  [{msg.Timestamp}] {msg.Role}: {msg.Content}");
            }
            Console.WriteLine();

            // Example 9: Check socket status
            Console.WriteLine("Example 9: Checking socket status");
            Console.WriteLine($"Socket Active: {conversation.IsSocketActive()}");
            Console.WriteLine($"Conversation ID: {conversation.GetConversationId()}\n");

            // Example 10: End conversation
            Console.WriteLine("Example 10: Ending conversation");
            await conversation.EndConversationAsync();
            Console.WriteLine("✓ Conversation ended\n");

            // Cleanup
            await api.DisconnectAsync();
            Console.WriteLine("=== All Conversation examples completed! ===");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n❌ Error: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
        }
    }
}
