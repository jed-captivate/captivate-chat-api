using System;
using System.Threading;
using System.Threading.Tasks;
using Vienna.Configuration;
using Vienna.Interfaces;
using SystemEventArgs = System.EventArgs;

namespace Vienna.Utilities;

/// <summary>
/// Manages WebSocket connection lifecycle including reconnection with exponential backoff.
/// Implements Single Responsibility Principle - only handles connection management.
/// </summary>
public class ConnectionManager : IConnectionManager
{
    private readonly IWebSocketClient _webSocket;
    private readonly CaptivateChatOptions _options;
    private readonly ILogger _logger;
    private int _reconnectAttempts;
    private readonly SemaphoreSlim _connectionLock = new(1, 1);

    /// <inheritdoc/>
    public bool IsConnected => _webSocket.IsConnected;

    /// <inheritdoc/>
    public int ReconnectAttempts => _reconnectAttempts;

    /// <inheritdoc/>
    public event EventHandler<bool>? ConnectionStateChanged;

    /// <summary>
    /// Initializes a new instance of the ConnectionManager class.
    /// </summary>
    public ConnectionManager(
        IWebSocketClient webSocket,
        CaptivateChatOptions options,
        ILogger logger)
    {
        _webSocket = webSocket ?? throw new ArgumentNullException(nameof(webSocket));
        _options = options ?? throw new ArgumentNullException(nameof(options));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        // Subscribe to WebSocket events
        _webSocket.Connected += OnWebSocketConnected;
        _webSocket.Disconnected += OnWebSocketDisconnected;
    }

    /// <inheritdoc/>
    public async Task ConnectAsync(CancellationToken cancellationToken = default)
    {
        await _connectionLock.WaitAsync(cancellationToken);
        try
        {
            if (IsConnected)
            {
                _logger.LogDebug("Already connected");
                return;
            }

            _logger.LogInformation("Connecting to WebSocket...");

            using var timeoutCts = new CancellationTokenSource(_options.ConnectionTimeoutMs);
            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(
                cancellationToken,
                timeoutCts.Token
            );

            await _webSocket.ConnectAsync(linkedCts.Token);
            _reconnectAttempts = 0;

            _logger.LogInformation("Connection established successfully");
        }
        catch (OperationCanceledException)
        {
            _logger.LogError("Connection timeout or cancelled");
            throw new TimeoutException("Connection timeout exceeded");
        }
        finally
        {
            _connectionLock.Release();
        }
    }

    /// <inheritdoc/>
    public async Task DisconnectAsync(CancellationToken cancellationToken = default)
    {
        await _connectionLock.WaitAsync(cancellationToken);
        try
        {
            if (!IsConnected)
            {
                return;
            }

            _logger.LogInformation("Disconnecting from WebSocket...");
            await _webSocket.DisconnectAsync(cancellationToken);
            _reconnectAttempts = 0;
        }
        finally
        {
            _connectionLock.Release();
        }
    }

    /// <inheritdoc/>
    public async Task ReconnectAsync(CancellationToken cancellationToken = default)
    {
        if (_reconnectAttempts >= _options.MaxReconnectAttempts)
        {
            _logger.LogError($"Max reconnection attempts ({_options.MaxReconnectAttempts}) reached");
            throw new InvalidOperationException(
                $"Max reconnection attempts ({_options.MaxReconnectAttempts}) exceeded"
            );
        }

        _reconnectAttempts++;

        // Calculate exponential backoff delay
        var delay = _options.ReconnectDelayMs * Math.Pow(2, _reconnectAttempts - 1);
        var delayMs = Math.Min((int)delay, 30000); // Cap at 30 seconds

        _logger.LogInformation(
            "Reconnection attempt {0}/{1} in {2}ms",
            _reconnectAttempts,
            _options.MaxReconnectAttempts,
            delayMs
        );

        await Task.Delay(delayMs, cancellationToken);

        try
        {
            await DisconnectAsync(cancellationToken);
            await ConnectAsync(cancellationToken);

            _logger.LogInformation("Reconnection successful");
        }
        catch (Exception ex)
        {
            _logger.LogError("Reconnection attempt {0} failed", ex, _reconnectAttempts);
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task EnsureConnectedAsync(CancellationToken cancellationToken = default)
    {
        if (IsConnected)
        {
            return;
        }

        _logger.LogWarning("Connection lost, attempting to reconnect...");

        try
        {
            await ReconnectAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError("Failed to ensure connection", ex);
            throw new InvalidOperationException(
                "WebSocket connection is not active and reconnection failed",
                ex
            );
        }
    }

    private void OnWebSocketConnected(object? sender, SystemEventArgs e)
    {
        _logger.LogDebug("WebSocket connected event received");
        ConnectionStateChanged?.Invoke(this, true);
    }

    private void OnWebSocketDisconnected(object? sender, SystemEventArgs e)
    {
        _logger.LogDebug("WebSocket disconnected event received");
        ConnectionStateChanged?.Invoke(this, false);
    }
}
