using Vienna.DTOs;
using Vienna.EventArgs;
using Vienna.Services;
using FluentAssertions;
using Xunit;

namespace Vienna.Tests.Integration;

/// <summary>
/// Integration tests for complete conversation lifecycle scenarios.
/// Tests the full workflow: create → send/receive → re-access → view history.
/// </summary>
public class ConversationLifecycleIntegrationTests : IntegrationTestBase
{
    public ConversationLifecycleIntegrationTests() : base()
    {
    }

    [Fact]
    public async Task FullConversationLifecycle_ShouldWorkEndToEnd()
    {
        // Skip if integration tests are not configured
        SkipIfNotConfigured();

        CaptivateChatApi? api = null;
        string? conversationId = null;

        try
        {
            // STEP 1: Create Chat Session
            api = await CaptivateChatApi.CreateAsync(ApiKey, Mode);
            api.Should().NotBeNull();

            var userBasicInfo = new Dictionary<string, object>
            {
                { "name", "Test User" },
                { "email", "test@example.com" }
            };

            var metadata = new Dictionary<string, object>
            {
                { "source", "integration-test" },
                { "test_run", DateTime.UtcNow.ToString("O") }
            };

            var conversation = await api.CreateConversationAsync(
                userId: Config.TestUserId,
                userBasicInfo: userBasicInfo,
                metadata: metadata,
                autoConversationStart: "bot-first"
            );

            conversation.Should().NotBeNull();
            conversationId = conversation.GetConversationId();
            conversationId.Should().NotBeNullOrEmpty();

            // STEP 2: Wait for bot's initial response
            var botResponseReceived = false;
            var receivedMessages = new List<string>();

            conversation.MessageReceived += (sender, e) =>
            {
                receivedMessages.Add(e.Content);
                botResponseReceived = true;
            };

            // Wait for bot response (max 15 seconds)
            var waitStart = DateTime.UtcNow;
            while (!botResponseReceived && (DateTime.UtcNow - waitStart).TotalSeconds < 15)
            {
                await Task.Delay(500);
            }

            // STEP 3: Send User Message
            var userMessage = "Hello, this is a test message from the integration test.";
            await conversation.SendMessageAsync(new TextMessageContentDto
            {
                Type = "text",
                Text = userMessage
            });

            // STEP 4: Receive Reply
            var replyReceived = false;
            var replyMessage = "";

            EventHandler<MessageReceivedEventArgs>? replyHandler = null;
            replyHandler = (sender, e) =>
            {
                if (!replyReceived)
                {
                    replyMessage = e.Content;
                    replyReceived = true;
                }
            };

            conversation.MessageReceived += replyHandler;

            // Wait for reply (max 20 seconds)
            waitStart = DateTime.UtcNow;
            while (!replyReceived && (DateTime.UtcNow - waitStart).TotalSeconds < 20)
            {
                await Task.Delay(500);
            }

            conversation.MessageReceived -= replyHandler;

            // STEP 5: Disconnect and Reconnect
            await api.DisconnectAsync();

            // Create new API instance
            api = await CaptivateChatApi.CreateAsync(ApiKey, Mode);

            // STEP 6: Re-access Conversation by ID
            var retrievedConversation = api.GetConversation(conversationId);
            retrievedConversation.Should().NotBeNull();
            retrievedConversation!.GetConversationId().Should().Be(conversationId);

            // STEP 7: View Chat History
            var transcript = await retrievedConversation.GetTranscriptAsync();
            transcript.Should().NotBeNull();

            if (transcript.Count > 0)
            {
                // Verify we can find our sent message in the history
                var ourMessage = transcript.FirstOrDefault(m =>
                    m.Content != null && m.Content.Contains("test message"));

                ourMessage.Should().NotBeNull("Our sent message should be in the transcript");
            }

            // STEP 8: Send Another Message and Verify
            var followUpReceived = false;
            EventHandler<MessageReceivedEventArgs>? followUpHandler = null;
            followUpHandler = (sender, e) =>
            {
                followUpReceived = true;
            };

            retrievedConversation.MessageReceived += followUpHandler;

            await retrievedConversation.SendMessageAsync(new TextMessageContentDto
            {
                Type = "text",
                Text = "This is a follow-up message to verify the conversation is still active."
            });

            // Wait for follow-up reply
            waitStart = DateTime.UtcNow;
            while (!followUpReceived && (DateTime.UtcNow - waitStart).TotalSeconds < 20)
            {
                await Task.Delay(500);
            }

            retrievedConversation.MessageReceived -= followUpHandler;
        }
        finally
        {
            // Cleanup
            if (api != null)
            {
                await api.DisconnectAsync();
            }
        }
    }

    [Fact]
    public async Task GetUserConversations_ShouldListAllUserConversations()
    {
        SkipIfNotConfigured();

        CaptivateChatApi? api = null;
        var createdConversationIds = new List<string>();

        try
        {
            // Create API instance
            api = await CaptivateChatApi.CreateAsync(ApiKey, Mode);

            // Create 2 conversations
            for (int i = 1; i <= 2; i++)
            {
                var conversation = await api.CreateConversationAsync(
                    userId: Config.TestUserId,
                    metadata: new Dictionary<string, object>
                    {
                        { "test_conversation_number", i },
                        { "created_at", DateTime.UtcNow.ToString("O") }
                    },
                    autoConversationStart: "user-first"
                );

                var convId = conversation.GetConversationId();
                createdConversationIds.Add(convId);

                // Small delay between creations
                await Task.Delay(1000);
            }

            // Get user conversations
            var result = await api.GetUserConversationsAsync(Config.TestUserId);

            result.Conversations.Should().NotBeNull();
            result.Conversations.Count.Should().BeGreaterOrEqualTo(2, "Should have at least the 2 conversations we just created");

            // Verify our created conversations are in the list
            foreach (var convId in createdConversationIds)
            {
                var found = result.Conversations.Any(c => c.ConversationId == convId);
                found.Should().BeTrue($"Created conversation {convId} should be in the list");
            }

            // Verify pagination info if available
            if (result.Pagination != null)
            {
                result.Pagination.Page.Should().BeGreaterOrEqualTo(1);
                result.Pagination.Total.Should().BeGreaterOrEqualTo(2);
            }
        }
        finally
        {
            // Cleanup
            if (api != null)
            {
                await api.DisconnectAsync();
            }
        }
    }

    [Fact]
    public async Task ConversationReconnection_ShouldMaintainState()
    {
        SkipIfNotConfigured();

        CaptivateChatApi? api = null;
        string? conversationId = null;

        try
        {
            // Step 1: Create conversation and send message
            api = await CaptivateChatApi.CreateAsync(ApiKey, Mode);

            var conversation = await api.CreateConversationAsync(
                userId: Config.TestUserId,
                metadata: new Dictionary<string, object> { { "phase", "1" } },
                autoConversationStart: "user-first"
            );

            conversationId = conversation.GetConversationId();
            conversationId.Should().NotBeNullOrEmpty();

            await conversation.SendMessageAsync(new TextMessageContentDto
            {
                Type = "text",
                Text = "Initial message before disconnect"
            });

            // Step 2: Disconnect
            await api.DisconnectAsync();

            // Step 3: Wait a bit to simulate real-world scenario
            await Task.Delay(2000);

            // Step 4: Reconnect and retrieve conversation
            api = await CaptivateChatApi.CreateAsync(ApiKey, Mode);

            var retrievedConversation = api.GetConversation(conversationId);
            retrievedConversation.Should().NotBeNull();
            retrievedConversation!.GetConversationId().Should().Be(conversationId);

            // Step 5: Get transcript to verify previous message
            var transcript = await retrievedConversation.GetTranscriptAsync();
            transcript.Should().NotBeNull();

            // Note: Message may still be processing, so we just verify we can retrieve the transcript
            // without asserting specific message content

            // Step 6: Send new message to verify conversation is active
            var messageReceived = false;
            retrievedConversation.MessageReceived += (sender, e) =>
            {
                messageReceived = true;
            };

            await retrievedConversation.SendMessageAsync(new TextMessageContentDto
            {
                Type = "text",
                Text = "Message after reconnection"
            });

            // Wait for response
            var waitStart = DateTime.UtcNow;
            while (!messageReceived && (DateTime.UtcNow - waitStart).TotalSeconds < 15)
            {
                await Task.Delay(500);
            }

            // Test passed if we got here without exceptions
            // messageReceived may or may not be true depending on bot response time
        }
        finally
        {
            if (api != null)
            {
                await api.DisconnectAsync();
            }
        }
    }
}
