using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Vienna.Configuration;
using Vienna.DTOs;
using Vienna.Interfaces;
using Vienna.Utilities;

namespace Vienna.Services;

/// <summary>
/// The main entry point for interacting with the Captivate Chat API. Manages conversations through 
/// HTTP (for sending) and WebSocket (for receiving real-time events). This class provides methods 
/// for creating conversations, managing user conversations, and handling real-time messaging.
/// </summary>
/// <remarks>
/// The CaptivateChatApi class is designed to work with the Captivate Chat platform, providing 
/// a seamless integration for real-time chat functionality. It maintains WebSocket connections 
/// for receiving events and uses HTTP for sending messages and managing resources.
/// </remarks>
/// <example>
/// Basic usage:
/// <code>
/// // Create and connect to the API
/// var apiKey = "your-api-key-here";
/// var api = await CaptivateChatApi.CreateAsync(apiKey, EnvironmentMode.Production);
/// 
/// // Create a new conversation
/// var userInfo = new Dictionary&lt;string, object&gt;
/// {
///     { "name", "John Doe" },
///     { "email", "john@example.com" }
/// };
/// 
/// var conversation = await api.CreateConversationAsync(
///     userId: "user-123",
///     userBasicInfo: userInfo
/// );
/// 
/// // Subscribe to message events
/// conversation.MessageReceived += (sender, args) =&gt;
/// {
///     Console.WriteLine($"Bot: {args.Text}");
/// };
/// 
/// // Send a message
/// await conversation.SendMessageAsync("Hello!");
/// 
/// // Cleanup
/// await api.DisconnectAsync();
/// </code>
/// </example>
public class CaptivateChatApi
{
    private static bool s_debugMode = false;
    private readonly string _apiKey;
    private readonly EnvironmentMode _mode;
    private readonly IWebSocketClient _webSocket;
    private readonly IHttpClientService _httpClient;
    private readonly IConnectionManager _connectionManager;
    private readonly ILogger _logger;
    private readonly Dictionary<string, Conversation> _conversations;
    private string? _socketId;

    /// <summary>
    /// Gets the API key.
    /// </summary>
    public string ApiKey => _apiKey;

    /// <summary>
    /// Gets the environment mode.
    /// </summary>
    public EnvironmentMode Mode => _mode;

    /// <summary>
    /// Enables or disables debug logging for all CaptivateChatApi instances. When enabled, 
    /// detailed request/response information is logged to help with troubleshooting.
    /// </summary>
    /// <param name="enabled">True to enable debug mode, false to disable it.</param>
    /// <remarks>
    /// This is a static setting that affects all instances of CaptivateChatApi.
    /// Use this during development to see detailed logs of WebSocket and HTTP communications.
    /// </remarks>
    /// <example>
    /// <code>
    /// // Enable debug logging
    /// CaptivateChatApi.SetDebugMode(true);
    /// 
    /// var api = await CaptivateChatApi.CreateAsync(apiKey, EnvironmentMode.Development);
    /// 
    /// // You'll now see detailed logs of all API communications
    /// await api.CreateConversationAsync("user-123");
    /// 
    /// // Disable debug logging when done
    /// CaptivateChatApi.SetDebugMode(false);
    /// </code>
    /// </example>
    public static void SetDebugMode(bool enabled)
    {
        s_debugMode = enabled;
    }

    /// <summary>
    /// Gets the current debug mode state for all CaptivateChatApi instances.
    /// </summary>
    /// <returns>True if debug mode is enabled, false otherwise.</returns>
    /// <example>
    /// <code>
    /// if (CaptivateChatApi.GetDebugMode())
    /// {
    ///     Console.WriteLine("Debug mode is currently enabled");
    /// }
    /// </code>
    /// </example>
    public static bool GetDebugMode()
    {
        return s_debugMode;
    }

    /// <summary>
    /// Gets the read-only list of conversations.
    /// </summary>
    public IReadOnlyList<Conversation> GetConversations() => _conversations.Values.ToList();

    /// <summary>
    /// Initializes a new instance of the CaptivateChatAPI class.
    /// </summary>
    public CaptivateChatApi(string apiKey, EnvironmentMode mode = EnvironmentMode.Production)
    {
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new ArgumentNullException(nameof(apiKey), "API key cannot be null, empty, or whitespace");

        _apiKey = apiKey;
        _mode = mode;
        _logger = new CaptivateLogger();
        _httpClient = new HttpClientService(_logger);

        var url = EndpointConfiguration.GetWebSocketUrl(_mode, _apiKey);
        _webSocket = new WebSocketClient(url, _logger);

        _connectionManager = new ConnectionManager(
            _webSocket,
            new CaptivateChatOptions { MaxReconnectAttempts = 5 },
            _logger
        );
        _conversations = new Dictionary<string, Conversation>();

        // Subscribe to WebSocket events
        _webSocket.MessageReceived += OnWebSocketMessage;

        _logger.LogInformation("CaptivateChatAPI initialized for {0} mode", _mode);
    }

    /// <summary>
    /// Factory method to create and automatically connect a CaptivateChatApi instance.
    /// This is the recommended way to initialize the API as it ensures the WebSocket 
    /// connection is established before returning.
    /// </summary>
    /// <param name="apiKey">Your Captivate Chat API key.</param>
    /// <param name="mode">The environment mode (Production or Development). Defaults to Production.</param>
    /// <param name="cancellationToken">Optional cancellation token to cancel the connection attempt.</param>
    /// <returns>A connected CaptivateChatApi instance ready for use.</returns>
    /// <exception cref="ArgumentNullException">Thrown when apiKey is null, empty, or whitespace.</exception>
    /// <exception cref="TimeoutException">Thrown when the WebSocket connection times out (10 seconds).</exception>
    /// <exception cref="InvalidOperationException">Thrown when the WebSocket connection fails.</exception>
    /// <remarks>
    /// This method creates a new instance and waits for the socket_connected event before returning.
    /// If you need more control over the connection timing, use the constructor and call ConnectAsync manually.
    /// </remarks>
    /// <example>
    /// <code>
    /// // Basic usage with Production mode
    /// var api = await CaptivateChatApi.CreateAsync("your-api-key-here");
    /// 
    /// // Development mode with cancellation support
    /// using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
    /// try
    /// {
    ///     var devApi = await CaptivateChatApi.CreateAsync(
    ///         "your-api-key-here",
    ///         EnvironmentMode.Development,
    ///         cts.Token
    ///     );
    ///     
    ///     Console.WriteLine("Successfully connected to Captivate Chat API");
    /// }
    /// catch (TimeoutException)
    /// {
    ///     Console.WriteLine("Connection timed out");
    /// }
    /// catch (OperationCanceledException)
    /// {
    ///     Console.WriteLine("Connection was cancelled");
    /// }
    /// </code>
    /// </example>
    public static async Task<CaptivateChatApi> CreateAsync(
        string apiKey,
        EnvironmentMode mode = EnvironmentMode.Production,
        CancellationToken cancellationToken = default)
    {
        var api = new CaptivateChatApi(apiKey, mode);
        await api.ConnectAsync(cancellationToken);
        return api;
    }

    /// <summary>
    /// Connects to the Captivate Chat WebSocket server and waits for the socket_connected event.
    /// </summary>
    /// <param name="cancellationToken">Optional cancellation token to cancel the connection attempt.</param>
    /// <returns>A task that completes when the WebSocket is connected and ready.</returns>
    /// <exception cref="TimeoutException">Thrown when connection takes longer than 10 seconds.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the WebSocket connection fails.</exception>
    /// <remarks>
    /// This method is called automatically by CreateAsync. Only call this manually if you constructed 
    /// the instance using the constructor instead of the factory method.
    /// </remarks>
    /// <example>
    /// <code>
    /// // Manual connection (if not using CreateAsync)
    /// var api = new CaptivateChatApi("your-api-key-here", EnvironmentMode.Production);
    /// await api.ConnectAsync();
    /// 
    /// // Check connection status
    /// if (api.IsSocketActive())
    /// {
    ///     Console.WriteLine("WebSocket is connected and ready");
    /// }
    /// </code>
    /// </example>
    public async Task ConnectAsync(CancellationToken cancellationToken = default)
    {
        var tcs = new TaskCompletionSource();
        var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));

        // Set up handler for socket_connected event
        EventHandler<string>? socketConnectedHandler = null;
        socketConnectedHandler = (sender, message) =>
        {
            try
            {
                var wsMessage = JsonSerializer.Deserialize<WebSocketMessageDto>(message);
                if (wsMessage?.Event?.EventType == "socket_connected")
                {
                    _webSocket.MessageReceived -= socketConnectedHandler;
                    timeout.Dispose(); // Dispose instead of Cancel to prevent callback from firing
                    tcs.TrySetResult();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Error processing socket_connected event", ex);
            }
        };

        _webSocket.MessageReceived += socketConnectedHandler;

        // Setup timeout
        timeout.Token.Register(() =>
        {
            _webSocket.MessageReceived -= socketConnectedHandler;
            tcs.TrySetException(new TimeoutException("Connection timeout: socket_connected not received"));
        });

        try
        {
            await _connectionManager.ConnectAsync(cancellationToken);
            _logger.LogInformation("WebSocket connected, waiting for socket_connected event...");

            // Wait for socket_connected event
            await tcs.Task;
            _logger.LogInformation("Connected to WebSocket with socket_id: {0}", _socketId ?? "null");
        }
        catch
        {
            _webSocket.MessageReceived -= socketConnectedHandler;
            timeout.Dispose();
            throw;
        }
        finally
        {
            timeout.Dispose();
        }
    }

    /// <summary>
    /// Reconnects to the WebSocket server.
    /// Matches TypeScript: api.reconnect()
    /// </summary>
    public async Task ReconnectAsync(CancellationToken cancellationToken = default)
    {
        await _connectionManager.ReconnectAsync(cancellationToken);
        _logger.LogInformation("Reconnected to WebSocket");
    }

    /// <summary>
    /// Disconnects from the WebSocket server.
    /// </summary>
    public async Task DisconnectAsync(CancellationToken cancellationToken = default)
    {
        await _webSocket.DisconnectAsync(cancellationToken);
        _logger.LogInformation("Disconnected from WebSocket");
    }

    /// <summary>
    /// Checks if the WebSocket is active.
    /// Matches TypeScript: api.isSocketActive()
    /// </summary>
    public bool IsSocketActive() => _webSocket.IsConnected;

    /// <summary>
    /// Gets the WebSocket client instance.
    /// </summary>
    public IWebSocketClient? GetWebSocket() => _webSocket;

    /// <summary>
    /// Gets the HTTP client instance.
    /// </summary>
    public IHttpClientService GetHttpClient() => _httpClient;

    /// <summary>
    /// Gets the logger instance.
    /// </summary>
    public ILogger GetLogger() => _logger;

    /// <summary>
    /// Gets the current socket ID.
    /// </summary>
    public string? GetSocketId() => _socketId;

    /// <summary>
    /// Sends a message via HTTP API with socket_id injection.
    /// Matches TypeScript: private async _send(message: object)
    /// </summary>
    private async Task<TResponse> SendAsync<TRequest, TResponse>(
        TRequest message,
        CancellationToken cancellationToken = default)
    {
        var baseUrl = EndpointConfiguration.GetMessageEndpoint(_mode);

        if (s_debugMode)
        {
            _logger.LogDebug($"[CaptivateChatAPI] Sending message: {JsonSerializer.Serialize(message)}");
        }

        var response = await _httpClient.PostAsync<TRequest, TResponse>(
            baseUrl,
            message,
            _apiKey,
            cancellationToken
        );

        if (s_debugMode)
        {
            _logger.LogDebug($"[CaptivateChatAPI] Message received from server via HTTP: {JsonSerializer.Serialize(response)}");
        }

        return response;
    }

    /// <summary>
    /// Creates a new conversation with a user and optionally starts it with either a bot message or waits for the user.
    /// This is the primary method for initiating chat conversations.
    /// </summary>
    /// <param name="userId">The unique identifier for the user. This can be any string that uniquely identifies the user in your system.</param>
    /// <param name="userBasicInfo">Optional dictionary containing user information (e.g., name, email, phone) that will be available in the conversation context.</param>
    /// <param name="metadata">Optional public metadata associated with the conversation. This is accessible to both your backend and the bot.</param>
    /// <param name="autoConversationStart">Determines who initiates the conversation. Use "bot-first" (default) to have the bot send the first message, or "user-first" to wait for the user.</param>
    /// <param name="privateMetadata">Optional private metadata that is only accessible to your backend, not visible to end users.</param>
    /// <param name="cancellationToken">Optional cancellation token to cancel the operation.</param>
    /// <returns>A Conversation instance that can be used to send messages and subscribe to events.</returns>
    /// <exception cref="ArgumentNullException">Thrown when userId is null or empty.</exception>
    /// <exception cref="TimeoutException">Thrown when the conversation creation times out (10 seconds).</exception>
    /// <exception cref="InvalidOperationException">Thrown when the conversation creation fails.</exception>
    /// <remarks>
    /// After creating a conversation, you should subscribe to events like MessageReceived, ActionReceived, 
    /// LiveChatEvent, and ConversationEnded to handle real-time updates.
    /// </remarks>
    /// <example>
    /// Simple conversation creation:
    /// <code>
    /// var api = await CaptivateChatApi.CreateAsync("your-api-key");
    /// 
    /// // Bot-first conversation (bot sends greeting first)
    /// var conversation = await api.CreateConversationAsync("user-123");
    /// 
    /// conversation.MessageReceived += (sender, args) =>
    /// {
    ///     Console.WriteLine($"Received: {args.Text}");
    /// };
    /// 
    /// await conversation.SendMessageAsync("Hello!");
    /// </code>
    /// 
    /// Advanced usage with metadata:
    /// <code>
    /// var api = await CaptivateChatApi.CreateAsync("your-api-key");
    /// 
    /// var userInfo = new Dictionary&lt;string, object&gt;
    /// {
    ///     { "name", "John Doe" },
    ///     { "email", "john@example.com" },
    ///     { "phone", "+1234567890" }
    /// };
    /// 
    /// var metadata = new Dictionary&lt;string, object&gt;
    /// {
    ///     { "source", "mobile_app" },
    ///     { "language", "en" },
    ///     { "priority", "high" }
    /// };
    /// 
    /// var privateMetadata = new Dictionary&lt;string, object&gt;
    /// {
    ///     { "internal_customer_id", "12345" },
    ///     { "account_tier", "premium" }
    /// };
    /// 
    /// // User-first conversation (waits for user to send first message)
    /// var conversation = await api.CreateConversationAsync(
    ///     userId: "user-123",
    ///     userBasicInfo: userInfo,
    ///     metadata: metadata,
    ///     autoConversationStart: "user-first",
    ///     privateMetadata: privateMetadata
    /// );
    /// 
    /// // Handle various events
    /// conversation.MessageReceived += (sender, args) =>
    /// {
    ///     Console.WriteLine($"Message from {args.Sender}: {args.Text}");
    /// };
    /// 
    /// conversation.ActionReceived += (sender, args) =>
    /// {
    ///     Console.WriteLine($"Action: {args.ActionType}");
    /// };
    /// 
    /// conversation.LiveChatEvent += (sender, args) =>
    /// {
    ///     Console.WriteLine($"Live chat event: {args.EventType}");
    /// };
    /// 
    /// conversation.ConversationEnded += (sender, args) =>
    /// {
    ///     Console.WriteLine("Conversation has ended");
    /// };
    /// </code>
    /// </example>
    public async Task<Conversation> CreateConversationAsync(
        string userId,
        Dictionary<string, object>? userBasicInfo = null,
        Dictionary<string, object>? metadata = null,
        string autoConversationStart = "bot-first",
        Dictionary<string, object>? privateMetadata = null,
        CancellationToken cancellationToken = default)
    {
        // Merge privateMetadata into metadata under the 'private' key if provided
        var fullMetadata = metadata != null ? new Dictionary<string, object>(metadata) : new Dictionary<string, object>();
        if (privateMetadata != null && privateMetadata.Count > 0)
        {
            fullMetadata["private"] = privateMetadata;
        }

        var request = new ConversationStartRequestDto
        {
            UserId = userId,
            UserBasicInfo = userBasicInfo ?? [],
            Metadata = fullMetadata
        };

        var eventMessage = new EventMessageDto
        {
            Action = "sendMessage",
            Event = new EventDto
            {
                EventType = "conversation_start",
                EventPayload = request,
                SocketId = _socketId
            }
        };

        var tcs = new TaskCompletionSource<Conversation>();
        var timeoutCts = new CancellationTokenSource(TimeSpan.FromSeconds(10));

        // Set up handler for conversation_start_success event BEFORE sending HTTP request
        EventHandler<string>? handler = null;
        handler = (sender, message) =>
        {
            try
            {
                if (s_debugMode)
                {
                    _logger.LogDebug($"[CaptivateChatAPI] Message received: {message}");
                }

                var wsMessage = JsonSerializer.Deserialize<WebSocketMessageDto>(message);
                if (wsMessage?.Event?.EventType == "conversation_start_success")
                {
                    var payload = JsonSerializer.Serialize(wsMessage.Event.EventPayload);
                    var response = JsonSerializer.Deserialize<ConversationStartSuccessDto>(payload);

                    if (!string.IsNullOrEmpty(response?.ConversationId))
                    {
                        _webSocket.MessageReceived -= handler;
                        timeoutCts.Dispose(); // Dispose instead of Cancel to prevent callback from firing

                        var conversation = new Conversation(
                            response.ConversationId,
                            _webSocket,
                            fullMetadata.Count > 0 ? fullMetadata : null,
                            _apiKey,
                            _mode,
                            _socketId,
                            _httpClient,
                            _logger
                        );

                        _conversations[response.ConversationId] = conversation;

                        // Handle autoConversationStart
                        if (autoConversationStart == "bot-first")
                        {
                            // Send empty message to trigger bot response
                            _ = Task.Run(async () =>
                            {
                                try
                                {
                                    await conversation.SendMessageAsync(new TextMessageContentDto { Type = "text", Text = "" }, cancellationToken);
                                    tcs.SetResult(conversation);
                                }
                                catch (Exception ex)
                                {
                                    tcs.TrySetException(ex);
                                }
                            }, cancellationToken);
                        }
                        else
                        {
                            tcs.SetResult(conversation);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _webSocket.MessageReceived -= handler;
                timeoutCts.Dispose();
                tcs.TrySetException(ex);
            }
        };

        _webSocket.MessageReceived += handler;

        // Setup timeout
        timeoutCts.Token.Register(() =>
        {
            _webSocket.MessageReceived -= handler;
            tcs.TrySetException(new TimeoutException("Timeout: No conversation_start_success received from WebSocket"));
        });

        // Send HTTP request AFTER setting up the listener
        try
        {
            await SendAsync<EventMessageDto, object>(eventMessage, cancellationToken);
        }
        catch (Exception ex)
        {
            _webSocket.MessageReceived -= handler;
            timeoutCts.Dispose();
            throw new InvalidOperationException($"Failed to create conversation: {ex.Message}", ex);
        }

        try
        {
            return await tcs.Task;
        }
        finally
        {
            timeoutCts.Dispose();
        }
    }

    /// <summary>
    /// Retrieves all conversations for a specific user. This is a simplified overload that 
    /// returns all conversations without filtering or pagination.
    /// </summary>
    /// <param name="userId">The unique identifier of the user whose conversations to retrieve.</param>
    /// <param name="cancellationToken">Optional cancellation token to cancel the operation.</param>
    /// <returns>A tuple containing the list of conversations and pagination information (if applicable).</returns>
    /// <exception cref="ArgumentNullException">Thrown when userId is null or empty.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the API request fails.</exception>
    /// <example>
    /// <code>
    /// var api = await CaptivateChatApi.CreateAsync("your-api-key");
    /// 
    /// // Get all conversations for a user
    /// var (conversations, pagination) = await api.GetUserConversationsAsync("user-123");
    /// 
    /// foreach (var conv in conversations)
    /// {
    ///     Console.WriteLine($"Conversation: {conv.ConversationId}");
    ///     Console.WriteLine($"Created: {conv.CreatedAt}");
    ///     Console.WriteLine($"Status: {conv.Status}");
    /// }
    /// </code>
    /// </example>
    public async Task<(List<ConversationInfoDto> Conversations, PaginationResponseDto? Pagination)> GetUserConversationsAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        return await GetUserConversationsAsync(new GetUserConversationsRequestDto { UserId = userId }, cancellationToken);
    }

    /// <summary>
    /// Retrieves user conversations with advanced filtering, search, and pagination capabilities.
    /// Accepts an options object for flexible querying.
    /// </summary>
    /// <param name="options">An object containing query parameters (userId is required). Can include filter, search, pagination, and apiKeys.</param>
    /// <param name="cancellationToken">Optional cancellation token to cancel the operation.</param>
    /// <returns>A tuple containing the filtered list of conversations and pagination information.</returns>
    /// <exception cref="ArgumentException">Thrown when the options object is invalid or missing required fields.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the API request fails.</exception>
    /// <remarks>
    /// This overload accepts anonymous objects for convenience. It will be serialized and deserialized 
    /// internally to a strongly-typed DTO.
    /// </remarks>
    /// <example>
    /// <code>
    /// var api = await CaptivateChatApi.CreateAsync("your-api-key");
    /// 
    /// // Get conversations with filtering and pagination
    /// var (conversations, pagination) = await api.GetUserConversationsAsync(new
    /// {
    ///     userId = "user-123",
    ///     filter = new Dictionary&lt;string, object&gt;
    ///     {
    ///         { "status", "active" },
    ///         { "priority", "high" }
    ///     },
    ///     search = new Dictionary&lt;string, object&gt;
    ///     {
    ///         { "text", "urgent" }
    ///     },
    ///     pagination = new
    ///     {
    ///         limit = 20,
    ///         offset = 0
    ///     }
    /// });
    /// 
    /// Console.WriteLine($"Found {conversations.Count} conversations");
    /// Console.WriteLine($"Total: {pagination?.Total}, HasMore: {pagination?.HasMore}");
    /// </code>
    /// </example>
    public async Task<(List<ConversationInfoDto> Conversations, PaginationResponseDto? Pagination)> GetUserConversationsAsync(
        object options,
        CancellationToken cancellationToken = default)
    {
        // Serialize and deserialize to convert anonymous object to DTO
        var json = JsonSerializer.Serialize(options);
        var request = JsonSerializer.Deserialize<GetUserConversationsRequestDto>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? throw new ArgumentException("Invalid options object", nameof(options));

        return await GetUserConversationsAsync(request, cancellationToken);
    }

    /// <summary>
    /// Gets user conversations with filtering, search, and pagination support.
    /// Sends via HTTP event message like TypeScript, not GET request.
    /// Matches TypeScript: api.getUserConversations(request)
    /// </summary>
    public async Task<(List<ConversationInfoDto> Conversations, PaginationResponseDto? Pagination)> GetUserConversationsAsync(
        GetUserConversationsRequestDto request,
        CancellationToken cancellationToken = default)
    {
        // Determine if we should use v2 API (like TypeScript logic)
        var useV2 = (request.Filter != null && request.Filter.Count > 0) ||
                    (request.Search != null && request.Search.Count > 0) ||
                    (request.Pagination != null) ||
                    (request.ApiKeys != null && request.ApiKeys.Count > 0);

        object eventPayload;
        string eventType;

        if (useV2)
        {
            eventType = "get_user_conversations_v2";
            var payloadDict = new Dictionary<string, object>
            {
                ["userId"] = request.UserId ?? string.Empty
            };

            if (request.Filter != null && request.Filter.Count > 0)
            {
                payloadDict["filter"] = request.Filter;
            }

            if (request.Search != null && request.Search.Count > 0)
            {
                payloadDict["search"] = request.Search;
            }

            if (request.Pagination != null)
            {
                payloadDict["pagination"] = request.Pagination;
            }

            if (request.ApiKeys != null && request.ApiKeys.Count > 0)
            {
                payloadDict["apiKeys"] = request.ApiKeys;
            }

            eventPayload = payloadDict;
        }
        else
        {
            eventType = "get_user_conversations";
            eventPayload = new { userId = request.UserId };
        }

        var eventMessage = new EventMessageDto
        {
            Action = "sendMessage",
            Event = new EventDto
            {
                EventType = eventType,
                EventPayload = eventPayload,
                SocketId = _socketId
            }
        };

        // Send via HTTP and get response
        var httpResponse = await SendAsync<EventMessageDto, object>(eventMessage, cancellationToken);

        // Support both direct JSON responses and event-wrapped responses (like TypeScript)
        var responseJson = JsonSerializer.Serialize(httpResponse);
        var responseDict = JsonSerializer.Deserialize<Dictionary<string, object>>(responseJson);

        object? payload = null;
        if (responseDict?.ContainsKey("event") == true)
        {
            var eventJson = JsonSerializer.Serialize(responseDict["event"]);
            var eventData = JsonSerializer.Deserialize<Dictionary<string, object>>(eventJson);
            if (eventData?.ContainsKey("event_payload") == true)
            {
                payload = eventData["event_payload"];
            }
        }
        else
        {
            payload = httpResponse;
        }

        var payloadJson = JsonSerializer.Serialize(payload);
        var response = JsonSerializer.Deserialize<GetUserConversationsResponseDto>(payloadJson);

        var conversations = response?.Conversations ?? new List<ConversationInfoDto>();

        // Create Conversation instances for each conversation
        var conversationList = new List<ConversationInfoDto>();
        foreach (var conv in conversations)
        {
            conversationList.Add(conv);
        }

        return (conversationList, response?.Pagination);
    }

    /// <summary>
    /// Deletes all conversations for a user with options (matches TypeScript signature).
    /// Matches TypeScript: api.deleteUserConversations(userId, { softDelete })
    /// </summary>
    public async Task DeleteUserConversationsAsync(
        string userId,
        object options,
        CancellationToken cancellationToken = default)
    {
        var softDelete = true; // Default value

        // Try to extract softDelete from options
        if (options != null)
        {
            var json = JsonSerializer.Serialize(options);
            var opts = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (opts != null && opts.TryGetValue("softDelete", out var softDeleteValue))
            {
                softDelete = softDeleteValue.GetBoolean();
            }
        }

        await DeleteUserConversationsAsync(userId, new List<string>(), !softDelete, cancellationToken);
    }

    /// <summary>
    /// Deletes user conversations (soft or hard delete).
    /// Matches TypeScript: api.deleteUserConversations(userId, conversationIds, hardDelete)
    /// </summary>
    public async Task<SuccessResponseDto> DeleteUserConversationsAsync(
        string userId,
        List<string> conversationIds,
        bool hardDelete = false,
        CancellationToken cancellationToken = default)
    {
        var url = EndpointConfiguration.GetConversationsEndpoint(_mode);

        var request = new DeleteUserConversationsRequestDto
        {
            UserId = userId,
            ConversationIds = conversationIds,
            HardDelete = hardDelete
        };

        return await _httpClient.DeleteAsync<DeleteUserConversationsRequestDto, SuccessResponseDto>(
            url,
            request,
            _apiKey,
            cancellationToken
        );
    }

    /// <summary>
    /// Gets a conversation by ID from the local cache, or creates a new one if not found.
    /// Matches TypeScript: api.getConversation(conversationId)
    /// </summary>
    public Conversation? GetConversation(string conversationId)
    {
        if (_conversations.TryGetValue(conversationId, out var conversation))
        {
            // TODO: Add conversation.RestartListeners() when Conversation class is refactored
            return conversation;
        }

        // If conversation is not found, check if socket is initialized
        if (_webSocket != null && _webSocket.IsConnected)
        {
            // If socket is initialized, create the conversation
            conversation = new Conversation(
                conversationId,
                _webSocket,
                null,
                _apiKey,
                _mode,
                _socketId,
                _httpClient,
                _logger
            );
            _conversations[conversationId] = conversation;
            // TODO: Add conversation.RestartListeners() when Conversation class is refactored
            return conversation;
        }

        // Handle the case where socket is not initialized
        _logger.LogError("WebSocket connection not established");
        throw new InvalidOperationException("WebSocket connection not established");
    }

    private void OnWebSocketMessage(object? sender, string message)
    {
        Console.WriteLine($"[DEBUG] RAW WebSocket message: {message}");

        try
        {
            var wsMessage = JsonSerializer.Deserialize<WebSocketMessageDto>(message);
            if (wsMessage?.Event == null)
            {
                Console.WriteLine($"[DEBUG] Message has no event: {message}");
                return;
            }

            Console.WriteLine($"[DEBUG] Event type: {wsMessage.Event.EventType}");

            // Extract socket_id from socket_connected event
            if (wsMessage.Event.EventType == "socket_connected")
            {
                Console.WriteLine("[DEBUG] Received socket_connected event");
                Console.WriteLine($"[DEBUG] Event payload: {JsonSerializer.Serialize(wsMessage.Event.EventPayload)}");

                var payload = JsonSerializer.Serialize(wsMessage.Event.EventPayload);
                var socketData = JsonSerializer.Deserialize<Dictionary<string, object>>(payload);

                Console.WriteLine($"[DEBUG] Socket data: {JsonSerializer.Serialize(socketData)}");

                if (socketData?.TryGetValue("socket_id", out var socketIdObj) == true)
                {
                    _socketId = socketIdObj?.ToString();
                    _logger.LogInformation("Socket ID received: {0}", _socketId ?? "null");
                }
                else
                {
                    var keys = socketData != null ? string.Join(", ", socketData.Keys) : "null";
                    Console.WriteLine($"[DEBUG] socket_id not found in payload. Keys: {keys}");
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError("Error processing WebSocket message", ex);
        }
    }
}
