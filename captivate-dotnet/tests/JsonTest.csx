using System.Text.Json;
using Vienna.DTOs;

// Test JSON serialization
var request = new CreateConversationRequestDto
{
    UserId = "test-user",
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
        SocketId = "test-socket-123"
    }
};

var jsonOptions = new JsonSerializerOptions
{
    PropertyNameCaseInsensitive = true,
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
};

var json = JsonSerializer.Serialize(eventMessage, jsonOptions);
Console.WriteLine("JSON being sent:");
Console.WriteLine(json);
