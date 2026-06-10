using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vienna.Configuration;
using Vienna.DTOs;

namespace Vienna.Services;

/// <summary>
/// Manages multiple CaptivateChatApi instances for multi-tenant or multi-brand scenarios.
/// Provides unified access to conversations across different API keys and enables 
/// cross-tenant conversation queries.
/// </summary>
/// <remarks>
/// CaptivateChatManager is designed for applications that need to manage conversations 
/// across multiple tenants, brands, or API keys. It simplifies the management of multiple 
/// API instances and provides aggregated query capabilities.
/// 
/// Each API key represents a separate tenant or brand in the Captivate Chat system, 
/// allowing you to maintain isolated conversation spaces while managing them centrally.
/// </remarks>
/// <example>
/// Basic multi-tenant setup:
/// <code>
/// // Create a manager for multiple tenants/brands
/// var apiKeys = new List&lt;string&gt;
/// {
///     "brand-a-api-key",
///     "brand-b-api-key",
///     "brand-c-api-key"
/// };
/// 
/// var manager = await CaptivateChatManager.CreateAsync(apiKeys, EnvironmentMode.Production);
/// 
/// // Get all conversations for a user across all brands
/// var (conversations, pagination) = await manager.GetUserConversationsAsync("user-123");
/// 
/// Console.WriteLine($"Found {conversations.Count} conversations across all brands");
/// foreach (var conv in conversations)
/// {
///     Console.WriteLine($"  - {conv.ConversationId} (Brand: {conv.ApiKey})");
/// }
/// </code>
/// 
/// Advanced multi-tenant with filtering:
/// <code>
/// var apiKeys = new List&lt;string&gt; { "brand-a-key", "brand-b-key", "brand-c-key" };
/// var manager = await CaptivateChatManager.CreateAsync(apiKeys);
/// 
/// // Query conversations from specific brands only
/// var specificBrands = new List&lt;string&gt; { "brand-a-key", "brand-b-key" };
/// 
/// var (conversations, pagination) = await manager.GetUserConversationsAsync(
///     userId: "user-123",
///     apiKeys: specificBrands,
///     filter: new Dictionary&lt;string, object&gt;
///     {
///         { "status", "active" },
///         { "created_after", DateTime.UtcNow.AddDays(-7) }
///     },
///     search: new Dictionary&lt;string, object&gt;
///     {
///         { "text", "support" }
///     },
///     pagination: new PaginationRequestDto
///     {
///         Limit = 50,
///         Offset = 0
///     }
/// );
/// 
/// Console.WriteLine($"Found {conversations.Count} conversations in selected brands");
/// Console.WriteLine($"Total across all pages: {pagination?.Total}");
/// 
/// // Access individual API instances
/// var brandA = manager.GetApiInstance("brand-a-key");
/// if (brandA != null)
/// {
///     var conversation = await brandA.CreateConversationAsync("user-456");
///     await conversation.SendMessageAsync("Hello from Brand A!");
/// }
/// </code>
/// 
/// Multi-brand user support dashboard:
/// <code>
/// var manager = await CaptivateChatManager.CreateAsync(allBrandApiKeys);
/// 
/// // Dashboard: Show all active conversations across all brands
/// var (activeConversations, _) = await manager.GetUserConversationsAsync(
///     userId: currentUserId,
///     filter: new Dictionary&lt;string, object&gt;
///     {
///         { "status", "active" }
///     }
/// );
/// 
/// foreach (var conv in activeConversations)
/// {
///     Console.WriteLine($"Brand: {GetBrandName(conv.ApiKey)}");
///     Console.WriteLine($"Conversation: {conv.ConversationId}");
///     Console.WriteLine($"Started: {conv.CreatedAt}");
///     Console.WriteLine($"Last Activity: {conv.UpdatedAt}");
///     Console.WriteLine();
/// }
/// </code>
/// </example>
public class CaptivateChatManager
{
    private readonly Dictionary<string, CaptivateChatApi> _apiInstances;
    private readonly EnvironmentMode _mode;

    /// <summary>
    /// Initializes a new instance of the CaptivateChatManager class.
    /// </summary>
    /// <param name="apiKeys">Array of API keys to create instances for.</param>
    /// <param name="mode">The mode of operation ('Production' or 'Development').</param>
    internal CaptivateChatManager(List<string> apiKeys, EnvironmentMode mode)
    {
        _mode = mode;
        _apiInstances = new Dictionary<string, CaptivateChatApi>();

        foreach (var key in apiKeys)
        {
            _apiInstances[key] = new CaptivateChatApi(key, mode);
        }
    }

    /// <summary>
    /// Creates and connects all CaptivateChatApi instances for the specified API keys.
    /// This is the recommended way to initialize a CaptivateChatManager.
    /// </summary>
    /// <param name="apiKeys">List of API keys representing different tenants, brands, or environments.</param>
    /// <param name="mode">The environment mode (Production or Development). All API instances will use the same mode.</param>
    /// <param name="cancellationToken">Optional cancellation token to cancel the connection process.</param>
    /// <returns>A connected CaptivateChatManager instance with all API instances ready to use.</returns>
    /// <exception cref="ArgumentNullException">Thrown when apiKeys is null or empty.</exception>
    /// <exception cref="InvalidOperationException">Thrown when any API instance fails to connect.</exception>
    /// <remarks>
    /// This method creates all CaptivateChatApi instances using CreateAsync, which means they are 
    /// fully connected and ready to use when the manager is returned. All instances share the same 
    /// environment mode but maintain separate WebSocket connections and conversation state.
    /// </remarks>
    /// <example>
    /// <code>
    /// // Create manager for multiple brands
    /// var apiKeys = new List&lt;string&gt;
    /// {
    ///     "your-brand-a-api-key",
    ///     "your-brand-b-api-key",
    ///     "your-brand-c-api-key"
    /// };
    /// 
    /// try
    /// {
    ///     var manager = await CaptivateChatManager.CreateAsync(
    ///         apiKeys,
    ///         EnvironmentMode.Production
    ///     );
    ///     
    ///     Console.WriteLine($"Manager created with {apiKeys.Count} API instances");
    ///     
    ///     // All instances are connected and ready to use
    ///     var api = manager.GetApiInstance(apiKeys[0]);
    ///     Console.WriteLine($"API instance is connected: {api?.IsSocketActive()}");
    /// }
    /// catch (InvalidOperationException ex)
    /// {
    ///     Console.WriteLine($"Failed to create manager: {ex.Message}");
    /// }
    /// </code>
    /// </example>
    public static async Task<CaptivateChatManager> CreateAsync(
        List<string> apiKeys,
        EnvironmentMode mode = EnvironmentMode.Production,
        CancellationToken cancellationToken = default)
    {
        var manager = new CaptivateChatManager(new List<string>(), mode);

        // Create all API instances using the factory method
        foreach (var key in apiKeys)
        {
            var api = await CaptivateChatApi.CreateAsync(key, mode, cancellationToken);
            manager._apiInstances[key] = api;
        }

        return manager;
    }

    /// <summary>
    /// Connects all API instances.
    /// Matches TypeScript: manager.connectAll()
    /// </summary>
    public async Task ConnectAllAsync(CancellationToken cancellationToken = default)
    {
        var connectTasks = _apiInstances.Values.Select(api => api.ConnectAsync(cancellationToken));
        await Task.WhenAll(connectTasks);
    }

    /// <summary>
    /// Unified getUserConversations supporting multi-api-key queries.
    /// Matches TypeScript: manager.getUserConversations(options)
    /// </summary>
    /// <param name="userId">The user ID to fetch conversations for.</param>
    /// <param name="apiKeys">Optional list of API keys to query (defaults to all keys).</param>
    /// <param name="filter">Optional filter criteria.</param>
    /// <param name="search">Optional search criteria.</param>
    /// <param name="pagination">Optional pagination parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A tuple containing the list of conversations and pagination info.</returns>
    public async Task<(List<Conversation> Conversations, PaginationResponseDto? Pagination)> GetUserConversationsAsync(
        string userId,
        List<string>? apiKeys = null,
        Dictionary<string, object>? filter = null,
        Dictionary<string, object>? search = null,
        PaginationRequestDto? pagination = null,
        CancellationToken cancellationToken = default)
    {
        // Use all API keys if none specified
        var keysToQuery = apiKeys ?? _apiInstances.Keys.ToList();

        if (keysToQuery.Count == 0)
        {
            throw new InvalidOperationException("No API keys available to query");
        }

        // Use the first API instance to make the merged request
        var firstKey = keysToQuery[0];
        if (!_apiInstances.ContainsKey(firstKey))
        {
            throw new InvalidOperationException($"API key not found in manager: {firstKey}");
        }

        var api = _apiInstances[firstKey];

        // Create the request with multi-key support
        var request = new GetUserConversationsRequestDto
        {
            UserId = userId,
            ApiKeys = keysToQuery,
            Filter = filter,
            Search = search,
            Pagination = pagination
        };

        // Call the unified API
        var result = await api.GetUserConversationsAsync(
            request,
            cancellationToken
        );

        // Build Conversation objects with correct sockets
        var conversations = new List<Conversation>();
        foreach (var convDto in result.Conversations)
        {
            var apiKey = convDto.ApiKey ?? firstKey;

            if (!_apiInstances.TryGetValue(apiKey, out var apiInstance))
            {
                throw new InvalidOperationException($"No CaptivateChatAPI instance for apiKey: {apiKey}");
            }

            var webSocket = apiInstance.GetWebSocket();
            if (webSocket == null)
            {
                throw new InvalidOperationException($"WebSocket not initialized for apiKey: {apiKey}");
            }

            // Create Conversation with the correct socket
            var conversation = new Conversation(
                convDto.ConversationId ?? string.Empty,
                webSocket,
                convDto.Metadata,
                apiKey,
                _mode,
                apiInstance.GetSocketId(),
                apiInstance.GetHttpClient(),
                apiInstance.GetLogger()
            );

            conversations.Add(conversation);
        }

        return (conversations, result.Pagination);
    }

    /// <summary>
    /// Gets the API instance for a given API key.
    /// Matches TypeScript: manager.getApiInstance(apiKey)
    /// </summary>
    /// <param name="apiKey">The API key.</param>
    /// <returns>The CaptivateChatAPI instance, or null if not found.</returns>
    public CaptivateChatApi? GetApiInstance(string apiKey)
    {
        return _apiInstances.TryGetValue(apiKey, out var api) ? api : null;
    }

    /// <summary>
    /// Gets all API instances managed by this manager.
    /// </summary>
    /// <returns>A collection of all CaptivateChatAPI instances.</returns>
    public IEnumerable<CaptivateChatApi> GetAllApiInstances()
    {
        return _apiInstances.Values;
    }

    /// <summary>
    /// Gets all API keys managed by this manager.
    /// </summary>
    /// <returns>A collection of all API keys.</returns>
    public IEnumerable<string> GetAllApiKeys()
    {
        return _apiInstances.Keys;
    }

    /// <summary>
    /// Checks if an API key is managed by this manager.
    /// </summary>
    /// <param name="apiKey">The API key to check.</param>
    /// <returns>True if the API key is managed, false otherwise.</returns>
    public bool HasApiKey(string apiKey)
    {
        return _apiInstances.ContainsKey(apiKey);
    }

    /// <summary>
    /// Disconnects all API instances.
    /// </summary>
    public async Task DisconnectAllAsync(CancellationToken cancellationToken = default)
    {
        var disconnectTasks = _apiInstances.Values.Select(api => api.DisconnectAsync(cancellationToken));
        await Task.WhenAll(disconnectTasks);
    }
}
