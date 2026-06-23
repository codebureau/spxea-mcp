namespace SpxEaMcp.Backends;

/// <summary>
/// Thrown when a tool is invoked against a backend that cannot service it
/// (e.g. a get_current_* tool against a SQL backend, which has no live EA session).
/// </summary>
public sealed class EaNotSupportedException(string toolName)
    : Exception($"This tool requires a live EA session (--backend com): {toolName}");
