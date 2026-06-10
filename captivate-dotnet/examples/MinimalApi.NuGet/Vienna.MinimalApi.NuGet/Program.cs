using Vienna.Services;
using Vienna.Configuration;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseHttpsRedirection();

// Vienna API endpoints
var apiKey = builder.Configuration["Vienna:ApiKey"] ?? throw new InvalidOperationException("Vienna:ApiKey not configured");

app.MapGet("/", () => new
{
    name = "Vienna MinimalAPI Demo (NuGet)",
    version = "1.0.0",
    description = "Minimal API using Vienna NuGet package",
    endpoints = new[]
    {
        "GET /api/connect - Connect to Vienna API",
        "POST /api/conversation - Create a conversation",
        "POST /api/message - Send a message",
        "GET /health - Health check"
    }
})
.WithName("GetInfo")
.WithDescription("Get API information");

app.MapGet("/health", () => Results.Ok(new { status = "healthy", timestamp = DateTime.UtcNow }))
.WithName("HealthCheck");

app.MapGet("/api/connect", async () =>
{
    try
    {
        var api = await CaptivateChatApi.CreateAsync(apiKey, EnvironmentMode.Production);
        var result = new
        {
            connected = true,
            socketId = api.GetSocketId(),
            mode = api.Mode.ToString()
        };
        await api.DisconnectAsync();
        return Results.Ok(result);
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
})
.WithName("Connect")
.WithDescription("Test connection to Vienna API");

app.MapPost("/api/conversation", async (CreateConversationRequest request) =>
{
    try
    {
        var api = await CaptivateChatApi.CreateAsync(apiKey, EnvironmentMode.Production);
        var conversation = await api.CreateConversationAsync(request.UserId, request.UserBasicInfo, request.Metadata);

        var result = new
        {
            success = true,
            conversationId = conversation.ConversationId,
            userId = request.UserId
        };

        // Keep connection alive for websocket messages
        // In production, you'd manage this differently

        return Results.Ok(result);
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
})
.WithName("CreateConversation")
.WithDescription("Create a new conversation");

app.MapPost("/api/message", async (SendMessageRequest request) =>
{
    try
    {
        var api = await CaptivateChatApi.CreateAsync(apiKey, EnvironmentMode.Production);
        var conversation = await api.CreateConversationAsync(request.UserId);

        // Send the message
        await conversation.SendMessageAsync(request.Message);

        var result = new
        {
            success = true,
            conversationId = conversation.ConversationId,
            message = request.Message,
            timestamp = DateTime.UtcNow
        };

        await api.DisconnectAsync();
        return Results.Ok(result);
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
})
.WithName("SendMessage")
.WithDescription("Send a message to a conversation");

app.Run();

// Request models
record CreateConversationRequest(string UserId, Dictionary<string, object>? UserBasicInfo = null, Dictionary<string, object>? Metadata = null);
record SendMessageRequest(string UserId, string Message);

