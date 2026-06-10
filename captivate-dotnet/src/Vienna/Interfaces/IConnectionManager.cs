using System;
using System.Threading;
using System.Threading.Tasks;

namespace Vienna.Interfaces;

/// <summary>
/// Manages connection lifecycle including reconnection logic (Single Responsibility Principle).
/// </summary>
public interface IConnectionManager
{
    /// <summary>
    /// Gets a value indicating whether the connection is active.
    /// </summary>
    bool IsConnected { get; }

    /// <summary>
    /// Gets the current reconnection attempt count.
    /// </summary>
    int ReconnectAttempts { get; }

    /// <summary>
    /// Event raised when the connection state changes.
    /// </summary>
    event EventHandler<bool>? ConnectionStateChanged;

    /// <summary>
    /// Connects to the service.
    /// </summary>
    Task ConnectAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Disconnects from the service.
    /// </summary>
    Task DisconnectAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Attempts to reconnect with exponential backoff.
    /// </summary>
    Task ReconnectAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Ensures the connection is active before executing an operation.
    /// </summary>
    Task EnsureConnectedAsync(CancellationToken cancellationToken = default);
}
