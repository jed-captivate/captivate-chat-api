using Vienna.Services;
using Vienna.DTOs;
using Vienna.Configuration;

Console.WriteLine("=== Testing C# SDK Alignment ===\n");

const string ApiKey = "EZXMGC1-XZ949BB-GRR5QZQ-T4YYHSD";
const EnvironmentMode Mode = EnvironmentMode.Production;

try
{
    // Step 1: Connect
    Console.WriteLine("STEP 1: Connecting...");
    var api = await CaptivateChatApi.CreateAsync(ApiKey, Mode);
    Console.WriteLine($"✓ Connected with socket_id: {api.GetSocketId()}");
    Console.WriteLine();

    // Step 2: Create conversation (bot-first)
    Console.WriteLine("STEP 2: Creating conversation with bot-first...");
    var userId = $"test-user-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}";
    var userInfo = new Dictionary<string, object> { { "name", "Test User" } };
    var metadata = new Dictionary<string, object> { { "test", true } };

    var conversation = await api.CreateConversationAsync(
        userId,
        userInfo,
        metadata,
        "bot-first"
    );

    Console.WriteLine($"✓ Conversation created: {conversation.GetConversationId()}");
    Console.WriteLine();

    // Step 3: Send a user message
    Console.WriteLine("STEP 3: Sending user message...");
    await conversation.SendMessageAsync(new TextMessageContentDto
    {
        Type = "text",
        Text = "Hello from alignment test!"
    });
    Console.WriteLine("✓ Message sent");
    Console.WriteLine();

    // Wait for response
    Console.WriteLine("STEP 4: Waiting 3 seconds for response...");
    await Task.Delay(3000);

    // Step 5: Get Transcript
    Console.WriteLine("STEP 5: Getting transcript...");
    var transcript = await conversation.GetTranscriptAsync();
    Console.WriteLine($"✓ Retrieved {transcript.Count} messages");

    foreach (var msg in transcript)
    {
        Console.WriteLine($"  - {msg.SenderType}: {(msg.Content.Length > 50 ? msg.Content.Substring(0, 50) + "..." : msg.Content)}");
    }
    Console.WriteLine();

    // Step 6: Test GetUserConversations
    Console.WriteLine("STEP 6: Getting user conversations...");
    var (conversations, pagination) = await api.GetUserConversationsAsync(userId);
    Console.WriteLine($"✓ Found {conversations.Count} conversations");
    Console.WriteLine();

    Console.WriteLine("=== All Tests Passed! ===");

    await api.DisconnectAsync();
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
    Console.WriteLine(ex.StackTrace);
    Environment.Exit(1);
}
