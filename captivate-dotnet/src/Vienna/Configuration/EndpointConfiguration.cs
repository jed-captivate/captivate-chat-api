namespace Vienna.Configuration;

/// <summary>
/// Centralizes all Captivate Chat API endpoint URLs and provides environment-specific routing.
/// </summary>
/// <remarks>
/// This static class follows the DRY (Don't Repeat Yourself) principle by centralizing all 
/// endpoint configuration. It automatically routes requests to the appropriate servers based 
/// on the EnvironmentMode (Production or Development).
/// 
/// You typically don't need to use this class directly - the SDK handles endpoint routing 
/// automatically based on the EnvironmentMode you specify when creating API instances.
/// </remarks>
/// <example>
/// The SDK uses this internally:
/// <code>
/// // When you create an API instance
/// var api = await CaptivateChatApi.CreateAsync("your-api-key", EnvironmentMode.Production);
/// 
/// // The SDK automatically uses EndpointConfiguration to get the correct URLs
/// // Production WebSocket: wss://channel.wss.captivatechat.ai/dev?apiKey=...
/// // Production HTTP: https://channel.prod.captivat.io
/// 
/// // If you need direct access (rare):
/// var wsUrl = EndpointConfiguration.GetWebSocketUrl(EnvironmentMode.Production, "your-api-key");
/// var httpUrl = EndpointConfiguration.GetHttpBaseUrl(EnvironmentMode.Production);
/// Console.WriteLine($"Connecting to: {wsUrl}");
/// Console.WriteLine($"HTTP endpoint: {httpUrl}");
/// </code>
/// </example>
public static class EndpointConfiguration
{
    private const string ProdWebSocketBase = "wss://channel.wss.captivatechat.ai/dev";
    private const string DevWebSocketBase = "wss://channel-dev.wss.captivatechat.ai/dev";
    private const string ProdHttpBase = "https://channel.prod.captivat.io";
    private const string DevHttpBase = "https://channel.dev.captivat.io";
    private const string FileToTextUrl = "https://file-to-text.prod.captivat.io/api/file-to-text";
    private const string PresignedUrlApi = "https://file-to-text.prod.captivat.io/api/presigned-url";

    /// <summary>
    /// Gets the WebSocket URL for the specified mode and API key.
    /// </summary>
    public static string GetWebSocketUrl(EnvironmentMode mode, string apiKey)
    {
        var baseUrl = mode == EnvironmentMode.Production ? ProdWebSocketBase : DevWebSocketBase;
        return $"{baseUrl}?apiKey={apiKey}";
    }

    /// <summary>
    /// Gets the HTTP base URL for the specified mode.
    /// </summary>
    public static string GetHttpBaseUrl(EnvironmentMode mode)
    {
        return mode == EnvironmentMode.Production ? ProdHttpBase : DevHttpBase;
    }

    /// <summary>
    /// Gets the message endpoint URL for the specified mode.
    /// </summary>
    public static string GetMessageEndpoint(EnvironmentMode mode)
    {
        return $"{GetHttpBaseUrl(mode)}/api/custom-channel/sockets/message";
    }

    /// <summary>
    /// Gets the user conversations endpoint URL for the specified mode.
    /// </summary>
    public static string GetUserConversationsEndpoint(EnvironmentMode mode)
    {
        return $"{GetHttpBaseUrl(mode)}/api/custom-channel/conversations/user";
    }

    /// <summary>
    /// Gets the conversations endpoint URL for the specified mode.
    /// </summary>
    public static string GetConversationsEndpoint(EnvironmentMode mode)
    {
        return $"{GetHttpBaseUrl(mode)}/api/custom-channel/conversations";
    }

    /// <summary>
    /// Gets the file-to-text API endpoint.
    /// </summary>
    public static string FileToTextEndpoint => FileToTextUrl;

    /// <summary>
    /// Gets the presigned URL API endpoint.
    /// </summary>
    public static string PresignedUrlEndpoint => PresignedUrlApi;
}
