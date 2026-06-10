namespace Vienna.Configuration;

/// <summary>
/// Configuration options for Captivate Chat client.
/// </summary>
public class CaptivateChatOptions
{
    /// <summary>
    /// Gets or sets the API key for authentication.
    /// </summary>
    public string ApiKey { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the environment mode (Production or Development).
    /// </summary>
    public EnvironmentMode Mode { get; set; } = EnvironmentMode.Production;

    /// <summary>
    /// Gets or sets the maximum number of reconnection attempts.
    /// </summary>
    public int MaxReconnectAttempts { get; set; } = 5;

    /// <summary>
    /// Gets or sets the delay between reconnection attempts in milliseconds.
    /// </summary>
    public int ReconnectDelayMs { get; set; } = 3000;

    /// <summary>
    /// Gets or sets whether debug logging is enabled.
    /// </summary>
    public bool EnableDebugLogging { get; set; } = false;

    /// <summary>
    /// Gets or sets the connection timeout in milliseconds.
    /// </summary>
    public int ConnectionTimeoutMs { get; set; } = 10000;
}

/// <summary>
/// Specifies the environment mode for connecting to the Captivate Chat API.
/// </summary>
/// <remarks>
/// The environment mode determines which Captivate Chat servers the SDK connects to:
/// - Production: Live production servers for real customer interactions
/// - Development: Development/testing servers for integration and testing
/// 
/// Always use Production mode for live applications. Use Development mode only during 
/// development and testing phases.
/// </remarks>
/// <example>
/// <code>
/// // Production mode (default and recommended for live apps)
/// var prodApi = await CaptivateChatApi.CreateAsync("your-api-key", EnvironmentMode.Production);
/// 
/// // Development mode (for testing)
/// var devApi = await CaptivateChatApi.CreateAsync("your-dev-api-key", EnvironmentMode.Development);
/// 
/// // Check current mode
/// Console.WriteLine($"Connected to: {prodApi.Mode}");
/// </code>
/// </example>
public enum EnvironmentMode
{
    /// <summary>
    /// Production environment. Use this for live customer-facing applications.
    /// Connects to: wss://captivat.io and https://api.captivat.io
    /// </summary>
    Production,

    /// <summary>
    /// Development environment. Use this for development, testing, and integration work.
    /// Connects to: wss://captivat-dev.io and https://api.captivat-dev.io
    /// </summary>
    Development
}
