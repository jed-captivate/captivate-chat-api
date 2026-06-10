using System;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Vienna.Interfaces;
using SystemEventArgs = System.EventArgs;

namespace Vienna.Utilities;

/// <summary>
/// WebSocket client implementation using ClientWebSocket.
/// Implements IWebSocketClient for dependency injection and testability.
/// </summary>
public class WebSocketClient : IWebSocketClient
{
    private ClientWebSocket? _socket;
    private readonly Uri _uri;
    private readonly ILogger _logger;
    private CancellationTokenSource? _receiveCts;

    /// <inheritdoc/>
    public bool IsConnected => _socket?.State == WebSocketState.Open;

    /// <inheritdoc/>
    public string? SocketId { get; private set; }

    /// <inheritdoc/>
    public event EventHandler<string>? MessageReceived;

    /// <inheritdoc/>
    public event EventHandler? Connected;

    /// <inheritdoc/>
    public event EventHandler? Disconnected;

    /// <summary>
    /// Initializes a new instance of the WebSocketClient class.
    /// </summary>
    /// <param name="url">The WebSocket URL to connect to.</param>
    /// <param name="logger">Logger instance for debugging.</param>
    public WebSocketClient(string url, ILogger logger)
    {
        _uri = new Uri(url);
        _logger = logger;
    }

    /// <inheritdoc/>
    public async Task ConnectAsync(CancellationToken cancellationToken = default)
    {
        if (IsConnected)
        {
            _logger.LogWarning("WebSocket is already connected");
            return;
        }

        try
        {
            _socket = new ClientWebSocket();
            _logger.LogDebug("Connecting to WebSocket: {0}", _uri);

            await _socket.ConnectAsync(_uri, cancellationToken);

            _logger.LogInformation("WebSocket connected successfully");
            Connected?.Invoke(this, SystemEventArgs.Empty);

            // Start receiving messages
            _receiveCts = new CancellationTokenSource();
            _ = ReceiveMessagesAsync(_receiveCts.Token);
        }
        catch (Exception ex)
        {
            _logger.LogError("Failed to connect to WebSocket", ex);
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task DisconnectAsync(CancellationToken cancellationToken = default)
    {
        if (_socket == null || _socket.State != WebSocketState.Open)
        {
            return;
        }

        try
        {
            if (_receiveCts != null)
                await _receiveCts.CancelAsync();

            await _socket.CloseAsync(
                WebSocketCloseStatus.NormalClosure,
                "Client disconnect",
                cancellationToken
            );

            _logger.LogInformation("WebSocket disconnected");
            Disconnected?.Invoke(this, SystemEventArgs.Empty);
        }
        catch (Exception ex)
        {
            _logger.LogError("Error during WebSocket disconnect", ex);
        }
        finally
        {
            _socket?.Dispose();
            _socket = null;
            _receiveCts?.Dispose();
            _receiveCts = null;
        }
    }

    /// <inheritdoc/>
    public async Task SendAsync(string message, CancellationToken cancellationToken = default)
    {
        if (!IsConnected || _socket == null)
        {
            throw new InvalidOperationException("WebSocket is not connected");
        }

        try
        {
            var bytes = Encoding.UTF8.GetBytes(message);
            var buffer = new ArraySegment<byte>(bytes);

            await _socket.SendAsync(
                buffer,
                WebSocketMessageType.Text,
                endOfMessage: true,
                cancellationToken
            );

            _logger.LogDebug("Message sent via WebSocket");
        }
        catch (Exception ex)
        {
            _logger.LogError("Failed to send message via WebSocket", ex);
            throw;
        }
    }

    /// <summary>
    /// Continuously receives messages from the WebSocket.
    /// </summary>
    private async Task ReceiveMessagesAsync(CancellationToken cancellationToken)
    {
        var buffer = new byte[8192];

        try
        {
            while (_socket != null && _socket.State == WebSocketState.Open && !cancellationToken.IsCancellationRequested)
            {
                var segment = new ArraySegment<byte>(buffer);
                var result = await _socket.ReceiveAsync(segment, cancellationToken);

                if (result.MessageType == WebSocketMessageType.Close)
                {
                    _logger.LogInformation("WebSocket close message received");
                    await DisconnectAsync(cancellationToken);
                    break;
                }

                if (result.MessageType == WebSocketMessageType.Text)
                {
                    var message = Encoding.UTF8.GetString(buffer, 0, result.Count);
                    _logger.LogDebug("Message received via WebSocket: {0}", message);

                    // Check for socket_connected event to extract socket_id
                    if (message.Contains("socket_connected") && string.IsNullOrEmpty(SocketId))
                    {
                        try
                        {
                            // Parse and extract socket_id
                            var socketIdMatch = System.Text.RegularExpressions.Regex.Match(
                                message,
                                @"""socket_id""\s*:\s*""([^""]+)"""
                            );

                            if (socketIdMatch.Success)
                            {
                                SocketId = socketIdMatch.Groups[1].Value;
                                _logger.LogInformation("Socket ID received: {0}", SocketId);
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogWarning("Failed to extract socket_id", ex);
                        }
                    }

                    MessageReceived?.Invoke(this, message);
                }
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogDebug("WebSocket receive loop cancelled");
        }
        catch (Exception ex)
        {
            _logger.LogError("Error in WebSocket receive loop", ex);
            Disconnected?.Invoke(this, SystemEventArgs.Empty);
        }
    }

    /// <summary>
    /// Disposes the WebSocket resources.
    /// </summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Disposes the WebSocket resources.
    /// </summary>
    /// <param name="disposing">True if disposing managed resources.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            _receiveCts?.Cancel();
            _receiveCts?.Dispose();
            _socket?.Dispose();
        }
    }
}
