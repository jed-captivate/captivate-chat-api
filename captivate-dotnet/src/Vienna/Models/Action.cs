using System.Collections.Generic;

namespace Vienna.Models;

/// <summary>
/// Represents an action sent between client and server.
/// </summary>
public class Action
{
    /// <summary>
    /// Unique action identifier.
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Action payload data.
    /// </summary>
    public Dictionary<string, object>? Data { get; set; }
}
