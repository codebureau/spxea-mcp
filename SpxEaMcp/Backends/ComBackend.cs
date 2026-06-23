namespace SpxEaMcp.Backends;

/// <summary>
/// Drives a live EA session via COM automation (lib/Interop.EA.dll). The only backend
/// that can support get_current_* and the write/manipulation tools; currently a stub
/// pending full implementation (see CONTEXT.md "Write / manipulation tools").
/// </summary>
public sealed class ComBackend : EaRepositoryBase
{
}
