using System.Text.Json;
using Vienna.DTOs;
using Xunit;
using Xunit.Abstractions;

namespace Vienna.Tests.Debug;

public class JsonSerializationDebugTests
{
    private readonly ITestOutputHelper _output;

    public JsonSerializationDebugTests(ITestOutputHelper output)
    {
        _output = output;
    }

    [Fact]
    public void DebugJsonSerialization()
    {
        // Create the same structure as CaptivateChatApi.CreateConversationAsync
        var request = new CreateConversationRequestDto
        {
            UserId = "integration-test-user",
            UserBasicInfo = new Dictionary<string, object>(),
            Metadata = new Dictionary<string, object>()
        };

        var eventMessage = new EventMessageDto
        {
            Action = "sendMessage",
            Event = new EventDto
            {
                EventType = "conversation_start",
                EventPayload = request,
                SocketId = "V-I3BesFrPECEZg="
            }
        };

        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true  // For readability
        };

        var json = JsonSerializer.Serialize(eventMessage, jsonOptions);

        _output.WriteLine("=== JSON being sent to server ===");
        _output.WriteLine(json);
        _output.WriteLine("=== End of JSON ===");
    }
}
