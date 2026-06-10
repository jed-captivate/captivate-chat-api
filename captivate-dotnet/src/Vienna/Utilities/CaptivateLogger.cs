using System;
using Vienna.Interfaces;

namespace Vienna.Utilities;

/// <summary>
/// Default implementation of ILogger for Captivate Chat SDK.
/// </summary>
public class CaptivateLogger : ILogger
{
    private const string Prefix = "[Vienna]";

    /// <inheritdoc/>
    public bool IsDebugEnabled { get; set; }

    /// <summary>
    /// Initializes a new instance of the CaptivateLogger class.
    /// </summary>
    public CaptivateLogger(bool isDebugEnabled = false)
    {
        IsDebugEnabled = isDebugEnabled;
    }

    /// <inheritdoc/>
    public void LogDebug(string message, params object[] args)
    {
        if (IsDebugEnabled)
        {
            Console.WriteLine($"{Prefix} [DEBUG] {string.Format(message, args)}");
        }
    }

    /// <inheritdoc/>
    public void LogInformation(string message, params object[] args)
    {
        Console.WriteLine($"{Prefix} [INFO] {string.Format(message, args)}");
    }

    /// <inheritdoc/>
    public void LogWarning(string message, params object[] args)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"{Prefix} [WARN] {string.Format(message, args)}");
        Console.ResetColor();
    }

    /// <inheritdoc/>
    public void LogError(string message, Exception? exception = null, params object[] args)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"{Prefix} [ERROR] {string.Format(message, args)}");
        if (exception != null)
        {
            Console.WriteLine($"{Prefix} [ERROR] Exception: {exception}");
        }
        Console.ResetColor();
    }
}
