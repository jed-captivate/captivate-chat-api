using System;

namespace Vienna.Interfaces;

/// <summary>
/// Abstraction for logging operations (Dependency Inversion Principle).
/// </summary>
public interface ILogger
{
    /// <summary>
    /// Gets or sets a value indicating whether debug logging is enabled.
    /// </summary>
    bool IsDebugEnabled { get; set; }

    /// <summary>
    /// Logs a debug message.
    /// </summary>
    void LogDebug(string message, params object[] args);

    /// <summary>
    /// Logs an informational message.
    /// </summary>
    void LogInformation(string message, params object[] args);

    /// <summary>
    /// Logs a warning message.
    /// </summary>
    void LogWarning(string message, params object[] args);

    /// <summary>
    /// Logs an error message.
    /// </summary>
    void LogError(string message, Exception? exception = null, params object[] args);
}
