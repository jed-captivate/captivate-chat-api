using Vienna.Configuration;
using Vienna.Services;
using Vienna.DTOs;
using System.Text.Json;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddOpenApi(); // Add .NET 9 OpenAPI for Scalar
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
// Enable both Swagger and Scalar in all environments for demo purposes
app.UseSwagger();
app.UseSwaggerUI();

// Add Scalar API documentation
app.MapOpenApi();
app.MapScalarApiReference();

app.UseCors();

// Global dictionary to store API instances (in production, use proper DI)
var apiInstances = new Dictionary<string, CaptivateChatApi>();
var managerInstances = new Dictionary<string, CaptivateChatManager>();

// ===== HEALTH CHECK =====
app.MapGet("/", () => new
{
    service = "Captivate Chat API Demo",
    version = "1.0.0",
    status = "running",
    documentation = new
    {
        swagger = "/swagger",
        scalar = "/scalar/v1"
    },
    endpoints = new[]
    {
        "POST /api/connect - Connect to Captivate Chat",
        "POST /api/conversation/create - Create a new conversation",
        "POST /api/conversation/{conversationId}/message - Send a message",
        "GET /api/conversation/{conversationId}/transcript - Get conversation transcript",
        "GET /api/user/{userId}/conversations - Get user conversations",
        "POST /api/manager/connect - Connect with multiple API keys",
        "GET /api/manager/{userId}/conversations - Get conversations across multiple keys"
    }
})
.WithName("HealthCheck");


// ===== CONNECT TO CAPTIVATE CHAT =====
app.MapPost("/api/connect", async (ConnectRequest request) =>
{
    try
    {
        var mode = request.Mode?.ToLower() == "dev"
            ? EnvironmentMode.Development
            : EnvironmentMode.Production;

        // Enable debug mode if requested
        if (request.Debug)
        {
            CaptivateChatApi.SetDebugMode(true);
        }

        var api = await CaptivateChatApi.CreateAsync(request.ApiKey, mode);

        // Store the instance with a unique ID
        var instanceId = Guid.NewGuid().ToString();
        apiInstances[instanceId] = api;

        return Results.Ok(new
        {
            success = true,
            instanceId,
            socketId = api.GetSocketId(),
            mode = mode.ToString(),
            message = "Connected successfully to Captivate Chat"
        });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { success = false, error = ex.Message });
    }
})
.WithName("Connect");


// ===== CREATE CONVERSATION =====
app.MapPost("/api/conversation/create", async (CreateConversationRequest request) =>
{
    try
    {
        if (!apiInstances.TryGetValue(request.InstanceId, out var api))
        {
            return Results.NotFound(new { success = false, error = "API instance not found. Please connect first." });
        }

        var conversation = await api.CreateConversationAsync(
            request.UserId,
            request.UserBasicInfo ?? new Dictionary<string, object>(),
            request.Metadata ?? new Dictionary<string, object>(),
            request.AutoConversationStart ?? "bot-first",
            request.PrivateMetadata ?? new Dictionary<string, object>()
        );

        return Results.Ok(new
        {
            success = true,
            conversationId = conversation.GetConversationId(),
            message = "Conversation created successfully"
        });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { success = false, error = ex.Message });
    }
})
.WithName("CreateConversation");


// ===== SEND MESSAGE =====
app.MapPost("/api/conversation/{conversationId}/message", async (string conversationId, SendMessageRequest request) =>
{
    try
    {
        if (!apiInstances.TryGetValue(request.InstanceId, out var api))
        {
            return Results.NotFound(new { success = false, error = "API instance not found" });
        }

        var conversation = api.GetConversation(conversationId);
        if (conversation == null)
        {
            return Results.NotFound(new { success = false, error = "Conversation not found" });
        }

        await conversation.SendMessageAsync(request.Message);

        return Results.Ok(new
        {
            success = true,
            message = "Message sent successfully"
        });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { success = false, error = ex.Message });
    }
})
.WithName("SendMessage");


// ===== GET TRANSCRIPT =====
app.MapGet("/api/conversation/{conversationId}/transcript", async (string conversationId, string instanceId) =>
{
    try
    {
        if (!apiInstances.TryGetValue(instanceId, out var api))
        {
            return Results.NotFound(new { success = false, error = "API instance not found" });
        }

        var conversation = api.GetConversation(conversationId);
        if (conversation == null)
        {
            return Results.NotFound(new { success = false, error = "Conversation not found" });
        }

        var transcript = await conversation.GetTranscriptAsync();

        return Results.Ok(new
        {
            success = true,
            conversationId,
            transcript
        });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { success = false, error = ex.Message });
    }
})
.WithName("GetTranscript");


// ===== GET USER CONVERSATIONS =====
app.MapGet("/api/user/{userId}/conversations", async (string userId, string instanceId, int? page, int? limit) =>
{
    try
    {
        if (!apiInstances.TryGetValue(instanceId, out var api))
        {
            return Results.NotFound(new { success = false, error = "API instance not found" });
        }

        var pagination = new PaginationRequestDto
        {
            Page = page ?? 1,
            Limit = limit ?? 10
        };

        var result = await api.GetUserConversationsAsync(new GetUserConversationsRequestDto
        {
            UserId = userId,
            Pagination = pagination
        });

        return Results.Ok(new
        {
            success = true,
            conversations = result.Conversations.Select(c => new
            {
                conversationId = c.ConversationId,
                metadata = c.Metadata,
                apiKey = c.ApiKey
            }),
            pagination = result.Pagination
        });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { success = false, error = ex.Message });
    }
})
.WithName("GetUserConversations");


// ===== MANAGER: CONNECT WITH MULTIPLE KEYS =====
app.MapPost("/api/manager/connect", async (ManagerConnectRequest request) =>
{
    try
    {
        var mode = request.Mode?.ToLower() == "dev"
            ? EnvironmentMode.Development
            : EnvironmentMode.Production;

        var manager = await CaptivateChatManager.CreateAsync(request.ApiKeys, mode);

        var managerId = Guid.NewGuid().ToString();
        managerInstances[managerId] = manager;

        return Results.Ok(new
        {
            success = true,
            managerId,
            apiKeyCount = request.ApiKeys.Count,
            mode = mode.ToString(),
            message = "Manager connected successfully with multiple API keys"
        });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { success = false, error = ex.Message });
    }
})
.WithName("ManagerConnect");


// ===== MANAGER: GET USER CONVERSATIONS ACROSS MULTIPLE KEYS =====
app.MapGet("/api/manager/{userId}/conversations", async (string userId, string managerId, int? page, int? limit) =>
{
    try
    {
        if (!managerInstances.TryGetValue(managerId, out var manager))
        {
            return Results.NotFound(new { success = false, error = "Manager instance not found" });
        }

        var pagination = new PaginationRequestDto
        {
            Page = page ?? 1,
            Limit = limit ?? 10
        };

        var result = await manager.GetUserConversationsAsync(
            userId,
            apiKeys: null,  // Use all connected API keys
            filter: null,
            search: null,
            pagination: pagination
        );

        return Results.Ok(new
        {
            success = true,
            conversations = result.Conversations.Select(c => new
            {
                conversationId = c.ConversationId,
                apiKey = c.ApiKey,
                metadata = c.Metadata
            }),
            pagination = result.Pagination
        });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { success = false, error = ex.Message });
    }
})
.WithName("GetManagerUserConversations");


// ===== FILE UPLOAD =====
app.MapPost("/api/file/upload", async (IFormFile file) =>
{
    try
    {
        using var stream = new MemoryStream();
        await file.CopyToAsync(stream);
        stream.Position = 0;

        var fileManager = await CaptivateChatFileManager.CreateAsync(
            stream,
            file.FileName,
            file.ContentType
        );

        return Results.Ok(new
        {
            success = true,
            filename = fileManager.GetFilename(),
            fileType = fileManager.GetFileType(),
            textContent = fileManager.GetTextContent(),
            storage = fileManager.GetFirstFile()?.Storage
        });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { success = false, error = ex.Message });
    }
})
.WithName("UploadFile");


// ===== METADATA OPERATIONS =====
app.MapPost("/api/conversation/{conversationId}/metadata", async (string conversationId, SetMetadataRequest request) =>
{
    try
    {
        if (!apiInstances.TryGetValue(request.InstanceId, out var api))
        {
            return Results.NotFound(new { success = false, error = "API instance not found" });
        }

        var conversation = api.GetConversation(conversationId);
        if (conversation == null)
        {
            return Results.NotFound(new { success = false, error = "Conversation not found" });
        }

        await conversation.SetMetadataAsync(request.Metadata);

        return Results.Ok(new
        {
            success = true,
            message = "Metadata set successfully"
        });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { success = false, error = ex.Message });
    }
})
.WithName("SetMetadata");


app.MapGet("/api/conversation/{conversationId}/metadata", async (string conversationId, string instanceId) =>
{
    try
    {
        if (!apiInstances.TryGetValue(instanceId, out var api))
        {
            return Results.NotFound(new { success = false, error = "API instance not found" });
        }

        var conversation = api.GetConversation(conversationId);
        if (conversation == null)
        {
            return Results.NotFound(new { success = false, error = "Conversation not found" });
        }

        var metadata = await conversation.GetMetadataAsync();

        return Results.Ok(new
        {
            success = true,
            metadata
        });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { success = false, error = ex.Message });
    }
})
.WithName("GetMetadata");


await app.RunAsync();// ===== REQUEST MODELS =====
record ConnectRequest(string ApiKey, string? Mode = "prod", bool Debug = false);
record CreateConversationRequest(
    string InstanceId,
    string UserId,
    Dictionary<string, object>? UserBasicInfo = null,
    Dictionary<string, object>? Metadata = null,
    string? AutoConversationStart = "bot-first",
    Dictionary<string, object>? PrivateMetadata = null
);
record SendMessageRequest(string InstanceId, string Message);
record SetMetadataRequest(string InstanceId, Dictionary<string, object> Metadata);
record ManagerConnectRequest(List<string> ApiKeys, string? Mode = "prod");
