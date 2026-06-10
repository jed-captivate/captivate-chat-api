using System;
using System.Threading;
using System.Threading.Tasks;

namespace Vienna.Interfaces;

/// <summary>
/// Abstraction for WebSocket client operations (Dependency Inversion Principle).
/// </summary>
public interface IWebSocketClient : IDisposable
{
    /// <summary>
    /// Gets a value indicating whether the WebSocket is connected.
    /// </summary>
    bool IsConnected { get; }

    /// <summary>
    /// Gets the socket ID received from the server.
    /// </summary>
    string? SocketId { get; }

    /// <summary>
    /// Event raised when a message is received.
    /// </summary>
    event EventHandler<string>? MessageReceived;

    /// <summary>
    /// Event raised when the connection is established.
    /// </summary>
    event EventHandler? Connected;

    /// <summary>
    /// Event raised when the connection is closed.
    /// </summary>
    event EventHandler? Disconnected;

    /// <summary>
    /// Connects to the WebSocket server.
    /// </summary>
    Task ConnectAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Disconnects from the WebSocket server.
    /// </summary>
    Task DisconnectAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a message through the WebSocket.
    /// </summary>
    Task SendAsync(string message, CancellationToken cancellationToken = default);
}
