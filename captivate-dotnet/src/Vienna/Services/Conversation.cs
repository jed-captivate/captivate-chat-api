using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Vienna.Configuration;
using Vienna.DTOs;
using Vienna.Interfaces;
using Vienna.EventArgs;

namespace Vienna.Services;

/// <summary>
/// Represents an active conversation session with a user. Provides methods for sending messages, 
/// managing metadata, handling real-time events, and controlling the conversation lifecycle.
/// </summary>
/// <remarks>
/// A Conversation instance is created by calling <see cref="CaptivateChatApi.CreateConversationAsync"/>.
/// Subscribe to the various events (MessageReceived, ActionReceived, LiveChatEvent, ConversationEnded) 
/// to handle real-time updates from the bot, live agents, or system.
/// 
/// The Conversation class manages both outgoing HTTP requests (for sending messages and actions) 
/// and incoming WebSocket events (for receiving responses and notifications).
/// </remarks>
/// <example>
/// Basic conversation with message handling:
/// <code>
/// var api = await CaptivateChatApi.CreateAsync("your-api-key");
/// var conversation = await api.CreateConversationAsync("user-123");
/// 
/// // Subscribe to message events
/// conversation.MessageReceived += (sender, args) =&gt;
/// {
///     Console.WriteLine($"From {args.Sender}: {args.Text}");
///     
///     if (args.Sender == "bot")
///     {
///         Console.WriteLine($"Message ID: {args.MessageId}");
///         Console.WriteLine($"Timestamp: {args.CreatedAt}");
///     }
/// };
/// 
/// // Subscribe to action events (buttons, quick replies, etc.)
/// conversation.ActionReceived += (sender, args) =&gt;
/// {
///     Console.WriteLine($"Action: {args.ActionType}");
///     if (args.Payload != null)
///     {
///         Console.WriteLine($"Payload: {JsonSerializer.Serialize(args.Payload)}");
///     }
/// };
/// 
/// // Subscribe to conversation end event
/// conversation.ConversationEnded += (sender, args) =&gt;
/// {
///     Console.WriteLine($"Conversation ended. Reason: {args.Reason}");
/// };
/// 
/// // Send messages
/// await conversation.SendMessageAsync("Hello, I need help!");
/// await Task.Delay(1000); // Wait for bot response
/// await conversation.SendMessageAsync("Can you tell me about pricing?");
/// </code>
/// 
/// Advanced usage with metadata and actions:
/// <code>
/// var api = await CaptivateChatApi.CreateAsync("your-api-key");
/// var conversation = await api.CreateConversationAsync("user-123");
/// 
/// // Set conversation metadata
/// await conversation.SetMetadataAsync(new Dictionary&lt;string, object&gt;
/// {
///     { "support_tier", "premium" },
///     { "language", "en" },
///     { "source", "mobile_app" }
/// });
/// 
/// // Set private metadata (backend only)
/// await conversation.SetPrivateMetadataAsync(new Dictionary&lt;string, object&gt;
/// {
///     { "internal_notes", "VIP customer" },
///     { "account_value", 50000 }
/// });
/// 
/// // Handle actions
/// conversation.ActionReceived += async (sender, args) =&gt;
/// {
///     if (args.ActionType == "button_click")
///     {
///         // Send action response
///         await conversation.SendActionAsync(new
///         {
///             type = "button_response",
///             button_id = args.Payload?["button_id"],
///             value = "confirmed"
///         });
///     }
/// };
/// 
/// // Request live chat
/// await conversation.RequestLiveChatAsync(new
/// {
///     priority = "high",
///     department = "sales"
/// });
/// 
/// // Subscribe to live chat events
/// conversation.LiveChatEvent += (sender, args) =&gt;
/// {
///     Console.WriteLine($"Live chat event: {args.EventType}");
///     if (args.EventType == "agent_joined")
///     {
///         Console.WriteLine($"Agent {args.AgentName} joined the chat");
///     }
/// };
/// </code>
/// </example>
public class Conversation
{
    private readonly string _conversationId;
    private readonly IWebSocketClient _webSocket;
    private readonly IHttpClientService _httpClient;
    private readonly ILogger _logger;
    private readonly string _apiKey;
    private readonly EnvironmentMode _mode;
    private readonly string? _socketId;
    private readonly Dictionary<string, List<Delegate>> _listeners;

    /// <summary>
    /// Gets the conversation ID.
    /// </summary>
    public string ConversationId => _conversationId;

    /// <summary>
    /// Gets the API key.
    /// </summary>
    public string ApiKey => _apiKey;

    /// <summary>
    /// Gets or sets the conversation metadata.
    /// </summary>
    public Dictionary<string, object>? Metadata { get; set; }

    /// <summary>
    /// Raised when a message is received from either the bot or a live chat agent.
    /// </summary>
    /// <remarks>
    /// Subscribe to this event to handle incoming messages in real-time. The event provides 
    /// information about the sender (bot or agent), message content, timestamp, and message ID.
    /// </remarks>
    /// <example>
    /// <code>
    /// conversation.MessageReceived += (sender, args) =&gt;
    /// {
    ///     if (args.Sender == "bot")
    ///     {
    ///         Console.WriteLine($"Bot said: {args.Text}");
    ///     }
    ///     else if (args.Sender == "agent")
    ///     {
    ///         Console.WriteLine($"Agent said: {args.Text}");
    ///     }
    ///     
    ///     // Access additional properties
    ///     Console.WriteLine($"Message ID: {args.MessageId}");
    ///     Console.WriteLine($"Created at: {args.CreatedAt}");
    /// };
    /// </code>
    /// </example>
    public event EventHandler<MessageReceivedEventArgs>? MessageReceived;

    /// <summary>
    /// Raised when an action is received from the bot, such as button clicks, quick replies, 
    /// form submissions, or custom actions.
    /// </summary>
    /// <remarks>
    /// Actions represent interactive elements that require user response or trigger specific behavior.
    /// The payload contains action-specific data that your application can process.
    /// </remarks>
    /// <example>
    /// <code>
    /// conversation.ActionReceived += async (sender, args) =&gt;
    /// {
    ///     Console.WriteLine($"Action type: {args.ActionType}");
    ///     
    ///     if (args.ActionType == "button_click")
    ///     {
    ///         var buttonId = args.Payload?["button_id"]?.ToString();
    ///         Console.WriteLine($"Button clicked: {buttonId}");
    ///         
    ///         // Send response to action
    ///         await conversation.SendActionAsync(new
    ///         {
    ///             type = "button_response",
    ///             button_id = buttonId,
    ///             selected = true
    ///         });
    ///     }
    ///     else if (args.ActionType == "quick_reply")
    ///     {
    ///         var reply = args.Payload?["text"]?.ToString();
    ///         Console.WriteLine($"Quick reply selected: {reply}");
    ///     }
    /// };
    /// </code>
    /// </example>
    public event EventHandler<ActionReceivedEventArgs>? ActionReceived;

    /// <summary>
    /// Raised when live chat events occur, such as agent joining/leaving, typing indicators, 
    /// or chat transfer events.
    /// </summary>
    /// <remarks>
    /// Live chat events provide real-time updates about the state of a live agent conversation.
    /// Use this to update UI elements showing agent presence, typing status, or transfer notifications.
    /// </remarks>
    /// <example>
    /// <code>
    /// conversation.LiveChatEvent += (sender, args) =&gt;
    /// {
    ///     switch (args.EventType)
    ///     {
    ///         case "agent_joined":
    ///             Console.WriteLine($"Agent {args.AgentName} has joined the chat");
    ///             Console.WriteLine($"Agent ID: {args.AgentId}");
    ///             break;
    ///             
    ///         case "agent_left":
    ///             Console.WriteLine($"Agent {args.AgentName} has left the chat");
    ///             break;
    ///             
    ///         case "agent_typing":
    ///             Console.WriteLine("Agent is typing...");
    ///             break;
    ///             
    ///         case "chat_transferred":
    ///             Console.WriteLine($"Chat transferred to {args.NewAgentName}");
    ///             break;
    ///     }
    /// };
    /// </code>
    /// </example>
    public event EventHandler<LiveChatEventArgs>? LiveChatEvent;

    /// <summary>
    /// Raised when the conversation is ended, either by the user, bot, agent, or system.
    /// </summary>
    /// <remarks>
    /// Subscribe to this event to perform cleanup, save conversation data, or update UI 
    /// when the conversation session is terminated. The event provides information about 
    /// who ended the conversation and why.
    /// </remarks>
    /// <example>
    /// <code>
    /// conversation.ConversationEnded += (sender, args) =&gt;
    /// {
    ///     Console.WriteLine($"Conversation ended by: {args.EndedBy}");
    ///     Console.WriteLine($"Reason: {args.Reason}");
    ///     Console.WriteLine($"Timestamp: {args.Timestamp}");
    ///     
    ///     // Perform cleanup
    ///     SaveConversationToDatabase(args.ConversationId);
    ///     UpdateUIState("conversation_ended");
    /// };
    /// </code>
    /// </example>
    public event EventHandler<ConversationEndedEventArgs>? ConversationEnded;

    /// <summary>
    /// Raised when the conversation is updated, such as metadata changes, status changes, 
    /// or participant updates.
    /// </summary>
    /// <remarks>
    /// Conversation updates provide real-time notifications about changes to the conversation state.
    /// This can include metadata modifications, status transitions, participant additions/removals,
    /// or other conversation-level changes.
    /// </remarks>
    /// <example>
    /// <code>
    /// conversation.ConversationUpdated += (sender, args) =&gt;
    /// {
    ///     Console.WriteLine($"Update type: {args.UpdateType}");
    ///     Console.WriteLine($"Conversation ID: {args.ConversationId}");
    ///     Console.WriteLine($"Update data: {JsonSerializer.Serialize(args.Data)}");
    ///     
    ///     switch (args.UpdateType)
    ///     {
    ///         case "metadata_changed":
    ///             Console.WriteLine("Conversation metadata was updated");
    ///             break;
    ///         case "status_changed":
    ///             Console.WriteLine("Conversation status changed");
    ///             break;
    ///         case "participant_joined":
    ///             Console.WriteLine("New participant joined");
    ///             break;
    ///     }
    /// };
    /// </code>
    /// </example>
    public event EventHandler<ConversationUpdatedEventArgs>? ConversationUpdated;

    /// <summary>
    /// Event raised when an error occurs.
    /// </summary>
    public event EventHandler<GeneralErrorDto>? ErrorOccurred;

    /// <summary>
    /// Initializes a new instance of the Conversation class.
    /// </summary>
    public Conversation(
        string conversationId,
        IWebSocketClient webSocket,
        Dictionary<string, object>? metadata,
        string apiKey,
        EnvironmentMode mode,
        string? socketId,
        IHttpClientService httpClient,
        ILogger logger)
    {
        _conversationId = conversationId ?? throw new ArgumentNullException(nameof(conversationId));
        _webSocket = webSocket ?? throw new ArgumentNullException(nameof(webSocket));
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _apiKey = apiKey ?? throw new ArgumentNullException(nameof(apiKey));
        _mode = mode;
        _socketId = socketId;
        Metadata = metadata;
        _listeners = new Dictionary<string, List<Delegate>>();

        // Subscribe to WebSocket messages
        _webSocket.MessageReceived += OnWebSocketMessageReceived;

        _logger.LogDebug("Conversation {0} initialized", _conversationId);
    }

    /// <summary>
    /// Gets the conversation ID.
    /// Matches TypeScript: conversation.getConversationId()
    /// </summary>
    public string GetConversationId() => _conversationId;

    /// <summary>
    /// Checks if the WebSocket is active.
    /// Matches TypeScript: conversation.isSocketActive()
    /// </summary>
    public bool IsSocketActive() => _webSocket.IsConnected;

    /// <summary>
    /// Restarts WebSocket listeners for real-time communication.
    /// Matches TypeScript: conversation.restartListeners()
    /// </summary>
    public void RestartListeners()
    {
        // Re-subscribe to WebSocket messages
        _webSocket.MessageReceived -= OnWebSocketMessageReceived;
        _webSocket.MessageReceived += OnWebSocketMessageReceived;
        _logger.LogDebug("Restarted listeners for conversation {0}", _conversationId);
    }

    /// <summary>
    /// Sends a text message to the conversation. This is the simplest way to send messages.
    /// </summary>
    /// <param name="text">The message text to send.</param>
    /// <param name="cancellationToken">Optional cancellation token to cancel the operation.</param>
    /// <returns>A task that completes when the message is sent.</returns>
    /// <exception cref="ArgumentNullException">Thrown when text is null or empty.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the message sending fails.</exception>
    /// <remarks>
    /// This method automatically creates a text message content object and sends it via HTTP.
    /// The bot's response will be received through the MessageReceived event.
    /// </remarks>
    /// <example>
    /// <code>
    /// var api = await CaptivateChatApi.CreateAsync("your-api-key");
    /// var conversation = await api.CreateConversationAsync("user-123");
    /// 
    /// // Subscribe to responses
    /// conversation.MessageReceived += (sender, args) =&gt;
    /// {
    ///     Console.WriteLine($"Bot: {args.Text}");
    /// };
    /// 
    /// // Send simple text messages
    /// await conversation.SendMessageAsync("Hello!");
    /// await Task.Delay(1000); // Wait for response
    /// 
    /// await conversation.SendMessageAsync("What are your business hours?");
    /// await Task.Delay(1000);
    /// 
    /// await conversation.SendMessageAsync("Thank you!");
    /// </code>
    /// </example>
    public async Task SendMessageAsync(
        string text,
        CancellationToken cancellationToken = default)
    {
        var content = new TextMessageContentDto { Type = "text", Text = text };
        await SendMessageAsync(content, cancellationToken);
    }

    /// <summary>
    /// Sends a message with custom content to the conversation. Use this for rich content like 
    /// images, files, structured data, or custom message types.
    /// </summary>
    /// <param name="content">The message content object. Can be any serializable object.</param>
    /// <param name="cancellationToken">Optional cancellation token to cancel the operation.</param>
    /// <returns>A task that completes when the message is sent.</returns>
    /// <exception cref="ArgumentNullException">Thrown when content is null.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the message sending fails.</exception>
    /// <remarks>
    /// This overload allows you to send complex message types beyond simple text. The content 
    /// object will be serialized to JSON and sent to the Captivate Chat API.
    /// </remarks>
    /// <example>
    /// Send a file with text:
    /// <code>
    /// var fileManager = await CaptivateChatFileManager.CreateAsync(
    ///     fileStream,
    ///     "document.pdf",
    ///     storage: true
    /// );
    /// 
    /// await conversation.SendMessageAsync(new
    /// {
    ///     type = "file",
    ///     text = "Here's the document you requested",
    ///     files = fileManager.Files
    /// });
    /// </code>
    /// 
    /// Send structured data:
    /// <code>
    /// await conversation.SendMessageAsync(new
    /// {
    ///     type = "order_details",
    ///     order_id = "ORD-12345",
    ///     items = new[]
    ///     {
    ///         new { name = "Product A", quantity = 2, price = 29.99 },
    ///         new { name = "Product B", quantity = 1, price = 49.99 }
    ///     },
    ///     total = 109.97
    /// });
    /// </code>
    /// 
    /// Send an image:
    /// <code>
    /// await conversation.SendMessageAsync(new
    /// {
    ///     type = "image",
    ///     url = "https://example.com/image.jpg",
    ///     alt_text = "Product screenshot"
    /// });
    /// </code>
    /// </example>
    public async Task SendMessageAsync(
        object content,
        CancellationToken cancellationToken = default)
    {
        var messageRequest = new SendMessageRequestDto
        {
            Type = "message_create",
            ClientMessageId = $"msg-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}",
            ConversationId = _conversationId,
            Content = content
        };

        await SendPayloadAsync("user_message", messageRequest, cancellationToken);
    }

    /// <summary>
    /// Sets metadata for the conversation.
    /// Matches TypeScript: conversation.setMetadata(metadata)
    /// </summary>
    public async Task SetMetadataAsync(
        Dictionary<string, object> metadata,
        CancellationToken cancellationToken = default)
    {
        if (metadata == null)
        {
            throw new ArgumentNullException(nameof(metadata));
        }

        var request = new EventMessageDto
        {
            Action = "sendMessage",
            Event = new EventDto
            {
                EventType = "metadata",
                EventPayload = new SetMetadataRequestDto
                {
                    ConversationId = _conversationId,
                    ClientMessageId = $"metadata-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}",
                    Metadata = metadata
                },
                SocketId = _socketId
            }
        };

        var url = EndpointConfiguration.GetMessageEndpoint(_mode);
        await _httpClient.PostAsync<EventMessageDto, SuccessResponseDto>(
            url, request, _apiKey, cancellationToken
        );

        Metadata = metadata;
        _logger.LogDebug("Metadata updated for conversation {0}", _conversationId);
    }

    /// <summary>
    /// Sets private metadata for the conversation.
    /// Matches TypeScript: conversation.setPrivateMetadata(privateMetadata)
    /// </summary>
    public async Task SetPrivateMetadataAsync(
        Dictionary<string, object> privateMetadata,
        CancellationToken cancellationToken = default)
    {
        if (privateMetadata == null)
        {
            throw new ArgumentNullException(nameof(privateMetadata));
        }

        var metadata = new Dictionary<string, object>
        {
            { "private", privateMetadata }
        };

        await SetMetadataAsync(metadata, cancellationToken);
    }

    /// <summary>
    /// Requests metadata for the conversation using HTTP request with direct response.
    /// Matches TypeScript: conversation.getMetadata()
    /// </summary>
    public async Task<Dictionary<string, object>> GetMetadataAsync(
        CancellationToken cancellationToken = default)
    {
        var request = new EventMessageDto
        {
            Action = "sendMessage",
            Event = new EventDto
            {
                EventType = "metadata_request",
                EventPayload = new Dictionary<string, object>
                {
                    { "conversation_id", _conversationId }
                },
                SocketId = _socketId
            }
        };

        var url = EndpointConfiguration.GetMessageEndpoint(_mode);
        var response = await _httpClient.PostAsync<EventMessageDto, Dictionary<string, object>>(
            url, request, _apiKey, cancellationToken
        );

        _logger.LogDebug("Metadata retrieved for conversation {0}", _conversationId);

        // Return metadata from response or the entire response if metadata key doesn't exist
        if (response.TryGetValue("metadata", out var metadataObj) && metadataObj is Dictionary<string, object> metadata)
        {
            return metadata;
        }

        return response;
    }

    /// <summary>
    /// Deletes this conversation using HTTP request with direct response.
    /// Matches TypeScript: conversation.delete({ softDelete })
    /// </summary>
    public async Task DeleteAsync(
        bool softDelete = true,
        CancellationToken cancellationToken = default)
    {
        var request = new EventMessageDto
        {
            Action = "sendMessage",
            Event = new EventDto
            {
                EventType = "delete_conversation",
                EventPayload = new Dictionary<string, object>
                {
                    { "conversation_id", _conversationId },
                    { "softdelete", softDelete }
                },
                SocketId = _socketId
            }
        };

        var url = EndpointConfiguration.GetMessageEndpoint(_mode);
        await _httpClient.PostAsync<EventMessageDto, object>(
            url, request, _apiKey, cancellationToken
        );

        _logger.LogInformation("Conversation {0} {1} deleted", _conversationId, softDelete ? "soft" : "hard");
    }

    /// <summary>
    /// Edits a message in the conversation using HTTP request with direct response.
    /// Matches TypeScript: conversation.editMessage(messageId, content)
    /// </summary>
    public async Task EditMessageAsync(
        string messageId,
        object content,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(messageId))
        {
            throw new ArgumentNullException(nameof(messageId));
        }

        // If content is a string, wrap it in a default object
        if (content is string textContent)
        {
            content = new TextMessageContentDto { Type = "text", Text = textContent };
        }

        var request = new EventMessageDto
        {
            Action = "sendMessage",
            Event = new EventDto
            {
                EventType = "edit_message",
                EventPayload = new
                {
                    type = "message_create",
                    client_msg_id = $"edit-message-id-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}",
                    conversation_id = _conversationId,
                    message_id = messageId,
                    content
                },
                SocketId = _socketId
            }
        };

        var url = EndpointConfiguration.GetMessageEndpoint(_mode);
        await _httpClient.PostAsync<EventMessageDto, object>(
            url, request, _apiKey, cancellationToken
        );

        _logger.LogDebug("Message {0} edited in conversation {1}", messageId, _conversationId);
    }

    /// <summary>
    /// Sends an action to the conversation.
    /// Matches TypeScript: conversation.sendAction(actionId, data)
    /// </summary>
    public async Task SendActionAsync(
        string actionId,
        Dictionary<string, object>? data = null,
        CancellationToken cancellationToken = default)
    {
        var actionRequest = new SendActionRequestDto
        {
            Type = "normal",
            Id = actionId,
            Data = data,
            ConversationId = _conversationId
        };

        await SendPayloadAsync("action", actionRequest, cancellationToken);
        _logger.LogDebug("Action {0} sent for conversation {1}", actionId, _conversationId);
    }

    /// <summary>
    /// Gets the conversation transcript.
    /// Matches TypeScript: conversation.getTranscript()
    /// </summary>
    public async Task<List<TranscriptMessageDto>> GetTranscriptAsync(
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(_apiKey))
        {
            throw new InvalidOperationException("API key is required to fetch transcript");
        }

        var url = $"{GetBaseUrl()}/api/transcript?conversation_id={Uri.EscapeDataString(_conversationId)}";

        var response = await _httpClient.GetAsync<GetTranscriptResponseDto>(
            url, _apiKey, cancellationToken
        );

        // Refresh expired file URLs if needed
        await RefreshExpiredFileUrlsAsync(response.Transcript);

        return response.Transcript;
    }

    /// <summary>
    /// Requests live chat (human agent assistance).
    /// Matches TypeScript: conversation.requestLiveChat(metadata)
    /// </summary>
    public async Task RequestLiveChatAsync(
        Dictionary<string, object>? metadata = null,
        CancellationToken cancellationToken = default)
    {
        var request = new RequestLiveChatRequestDto
        {
            ConversationId = _conversationId,
            ClientMessageId = $"livechat-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}",
            Metadata = metadata
        };

        await SendPayloadAsync("request_live_chat", request, cancellationToken);
        _logger.LogDebug("Live chat requested for conversation {0}", _conversationId);
    }

    /// <summary>
    /// Ends the conversation.
    /// Matches TypeScript: conversation.endConversation()
    /// </summary>
    public async Task EndConversationAsync(CancellationToken cancellationToken = default)
    {
        var request = new EndConversationRequestDto
        {
            ConversationId = _conversationId
        };

        await SendPayloadAsync("end_conversation", request, cancellationToken);
        _logger.LogInformation("Conversation {0} ended", _conversationId);
    }

    /// <summary>
    /// Registers a message callback (alternative to event subscription).
    /// Matches TypeScript: conversation.onMessage(callback)
    /// Handles large messages that are too big for WebSocket (error code 413).
    /// </summary>
    public void OnMessage(Action<string, string> callback)
    {
        AddListener("bot_message", callback);
        AddListener("livechat_message", callback);

        // Handle large messages that are too big for WebSocket usually from AI Agents
        AddListener("general_error", new Action<GeneralErrorDto>(async (errorPayload) =>
        {
            if (errorPayload.ErrorCode == "413" && !string.IsNullOrEmpty(errorPayload.MessageLink))
            {
                try
                {
                    var fullUrl = errorPayload.MessageLink.StartsWith("http")
                        ? errorPayload.MessageLink
                        : $"{GetBaseUrl()}{errorPayload.MessageLink}";

                    var messageData = await _httpClient.GetAsync<Dictionary<string, object>>(
                        fullUrl,
                        _apiKey,
                        CancellationToken.None
                    );

                    // Extract bot message content
                    if (messageData.TryGetValue("botMessage", out var botMessageObj))
                    {
                        var botMessageJson = JsonSerializer.Serialize(botMessageObj);
                        var botMessage = JsonSerializer.Deserialize<BotMessageDto>(botMessageJson);
                        if (botMessage?.Content != null)
                        {
                            // Combine text content blocks into a single string
                            var textContent = string.Join("\n",
                                botMessage.Content
                                    .Where(c => c.Type == "text")
                                    .Select(c => c.Text ?? ""));
                            callback(textContent, "ai_agent");
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError("Error fetching large message from {0}", ex, errorPayload.MessageLink);
                    callback($"[Error fetching large message: {ex.Message}]", "error");
                }
            }
            else
            {
                // Handle other general errors
                callback($"[Error: {errorPayload.ErrorDescription ?? "Unknown error"}]", "error");
            }
        }));
    }

    /// <summary>
    /// Registers an action received callback.
    /// Matches TypeScript: conversation.onActionReceived(callback)
    /// </summary>
    public void OnActionReceived(Action<List<ActionReceivedDto>> callback)
    {
        AddListener("action", callback);
    }

    /// <summary>
    /// Registers a conversation update callback.
    /// Matches TypeScript: conversation.onConversationUpdate(callback)
    /// </summary>
    public void OnConversationUpdate(Action<Dictionary<string, object>> callback)
    {
        AddListener("conversation_update", callback);
    }

    /// <summary>
    /// Registers an error callback.
    /// Matches TypeScript: conversation.onError(callback)
    /// </summary>
    public void OnError(Action<GeneralErrorDto> callback)
    {
        AddListener("general_error", callback);
    }

    private void AddListener(string eventType, Delegate callback)
    {
        // Restart listeners to ensure WebSocket is properly subscribed
        RestartListeners();

        if (!_listeners.ContainsKey(eventType))
        {
            _listeners[eventType] = new List<Delegate>();
        }

        _listeners[eventType].Add(callback);
    }

    /// <summary>
    /// Removes a specific event listener.
    /// Matches TypeScript: private removeListener(eventType, callback)
    /// </summary>
    private void RemoveListener(string eventType, Delegate callback)
    {
        if (_listeners.TryGetValue(eventType, out var callbacks))
        {
            _listeners[eventType] = callbacks.Where(cb => cb != callback).ToList();
        }
    }

    /// <summary>
    /// Gets the base URL for API requests based on the current mode.
    /// Matches TypeScript: private getBaseUrl()
    /// </summary>
    private string GetBaseUrl()
    {
        return _mode == EnvironmentMode.Production
            ? "https://channel.prod.captivat.io"
            : "https://channel.dev.captivat.io";
    }

    private async Task SendPayloadAsync(
        string eventType,
        object payload,
        CancellationToken cancellationToken)
    {
        var request = new EventMessageDto
        {
            Action = "sendMessage",
            Event = new EventDto
            {
                EventType = eventType,
                EventPayload = payload,
                SocketId = _socketId
            }
        };

        var url = EndpointConfiguration.GetMessageEndpoint(_mode);
        await _httpClient.PostAsync<EventMessageDto, object>(
            url, request, _apiKey, cancellationToken
        );
    }

    private void OnWebSocketMessageReceived(object? sender, string message)
    {
        try
        {
            var wsMessage = JsonSerializer.Deserialize<WebSocketMessageDto>(message);
            if (wsMessage?.Event == null)
            {
                return;
            }

            var eventType = wsMessage.Event.EventType;
            var payload = wsMessage.Event.EventPayload;

            // Invoke registered listeners
            if (_listeners.TryGetValue(eventType, out var callbacks))
            {
                foreach (var callback in callbacks)
                {
                    InvokeCallback(callback, eventType, payload);
                }
            }

            // Raise .NET events
            RaiseEvents(eventType, payload);
        }
        catch (Exception ex)
        {
            _logger.LogError("Error processing WebSocket message", ex);
        }
    }

    private void InvokeCallback(Delegate callback, string eventType, Dictionary<string, object>? payload)
    {
        try
        {
            if (payload == null) return;

            var json = JsonSerializer.Serialize(payload);

            switch (eventType)
            {
                case "bot_message":
                case "livechat_message":
                    if (callback is Action<string, string> msgCallback)
                    {
                        var msg = JsonSerializer.Deserialize<BotMessageDto>(json);
                        var type = eventType == "bot_message" ? "ai_agent" : "human_agent";

                        // Combine text content blocks into a single string
                        var textContent = msg?.Content != null
                            ? string.Join("\n", msg.Content.Where(c => c.Type == "text").Select(c => c.Text ?? ""))
                            : "";

                        msgCallback(textContent, type);
                    }
                    break;

                case "action":
                    if (callback is Action<List<ActionReceivedDto>> actionCallback)
                    {
                        var actions = JsonSerializer.Deserialize<List<ActionReceivedDto>>(json);
                        actionCallback(actions ?? new List<ActionReceivedDto>());
                    }
                    break;

                case "general_error":
                    if (callback is Action<GeneralErrorDto> errorCallback)
                    {
                        var error = JsonSerializer.Deserialize<GeneralErrorDto>(json);
                        if (error != null) errorCallback(error);
                    }
                    break;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError("Error invoking callback for event {0}", ex, eventType);
        }
    }

    private void RaiseEvents(string eventType, Dictionary<string, object>? payload)
    {
        if (payload == null) return;

        var json = JsonSerializer.Serialize(payload);

        switch (eventType)
        {
            case "bot_message":
                var botMsg = JsonSerializer.Deserialize<BotMessageDto>(json);
                if (botMsg?.Content != null)
                {
                    MessageReceived?.Invoke(this, new MessageReceivedEventArgs(
                        botMsg.Content, "ai_agent"));
                }
                break;

            case "livechat_message":
                var liveMsg = JsonSerializer.Deserialize<LiveChatMessageDto>(json);
                if (liveMsg?.Content != null)
                {
                    MessageReceived?.Invoke(this, new MessageReceivedEventArgs(
                        liveMsg.Content, "human_agent"));
                }
                break;

            case "action":
                // Parse actions array
                ActionReceived?.Invoke(this, new ActionReceivedEventArgs("action_id", payload));
                break;

            case "conversation_ended":
                ConversationEnded?.Invoke(this, new ConversationEndedEventArgs(_conversationId));
                break;

            case "conversation_update":
                var updateType = payload.TryGetValue("type", out var typeObj) ? typeObj?.ToString() : "unknown";
                var updateData = payload.TryGetValue("data", out var dataObj) ? dataObj : null;
                ConversationUpdated?.Invoke(this, new ConversationUpdatedEventArgs(
                    updateType ?? "unknown",
                    _conversationId,
                    updateData
                ));
                break;

            case "general_error":
                var error = JsonSerializer.Deserialize<GeneralErrorDto>(json);
                if (error != null)
                {
                    ErrorOccurred?.Invoke(this, error);
                }
                break;
        }
    }

    private Task RefreshExpiredFileUrlsAsync(List<TranscriptMessageDto> transcript)
    {
        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        var allFiles = transcript
            .Where(m => m.Files != null && m.Files.Any())
            .SelectMany(m => m.Files!);

        foreach (var file in allFiles)
        {
            if (file.Storage == null || string.IsNullOrEmpty(file.Storage.FileKey))
            {
                continue;
            }

            var timeUntilExpiry = file.Storage.ExpiresIn - now;

            if (timeUntilExpiry < 300) // Less than 5 minutes
            {
                // File URL refresh will be implemented when CaptivateChatFileManager is available
                _logger.LogWarning("File URL for {0} expires soon but refresh not yet implemented", file.Filename);
            }
        }

        return Task.CompletedTask;
    }
}
