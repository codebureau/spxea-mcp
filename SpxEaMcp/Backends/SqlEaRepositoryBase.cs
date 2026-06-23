using SpxEaMcp.Models;

namespace SpxEaMcp.Backends;

/// <summary>
/// Shared base for the two SQL-backed repositories (sqlite, dbms): neither has a live
/// EA session, so get_current_* tools are uniformly unsupported.
/// </summary>
public abstract class SqlEaRepositoryBase : EaRepositoryBase
{
    public override Task<DiagramInfo> GetCurrentDiagramAsync(CancellationToken ct = default) => throw new EaNotSupportedException(nameof(GetCurrentDiagramAsync));
    public override Task<PackageInfo> GetCurrentPackageAsync(CancellationToken ct = default) => throw new EaNotSupportedException(nameof(GetCurrentPackageAsync));
    public override Task<IReadOnlyList<ElementInfo>> GetCurrentElementsAsync(CancellationToken ct = default) => throw new EaNotSupportedException(nameof(GetCurrentElementsAsync));
    public override Task<ConnectorInfo> GetCurrentConnectorAsync(CancellationToken ct = default) => throw new EaNotSupportedException(nameof(GetCurrentConnectorAsync));
}
