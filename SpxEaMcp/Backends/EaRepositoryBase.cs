using SpxEaMcp.Models;

namespace SpxEaMcp.Backends;

/// <summary>
/// Stub implementation of every <see cref="IEaRepository"/> member. Concrete backends
/// override only the methods they support, so each backend's class body shows just
/// what's actually implemented rather than 30 repeated throw statements.
/// </summary>
public abstract class EaRepositoryBase : IEaRepository
{
    public virtual Task<IReadOnlyList<PackageInfo>> GetRootPackagesAsync(CancellationToken ct = default) => throw new NotImplementedException();
    public virtual Task<IReadOnlyList<PackageInfo>> GetPackagesInformationAsync(IReadOnlyList<string> guids, CancellationToken ct = default) => throw new NotImplementedException();
    public virtual Task<IReadOnlyList<ElementInfo>> GetElementsInformationAsync(IReadOnlyList<string> guids, CancellationToken ct = default) => throw new NotImplementedException();
    public virtual Task<IReadOnlyList<ConnectorInfo>> GetConnectorsInformationAsync(IReadOnlyList<string> guids, CancellationToken ct = default) => throw new NotImplementedException();
    public virtual Task<IReadOnlyList<DiagramInfo>> GetDiagramsInformationAsync(IReadOnlyList<string> guids, CancellationToken ct = default) => throw new NotImplementedException();
    public virtual Task<IReadOnlyList<ElementInfo>> FindElementsByNameAsync(string name, CancellationToken ct = default) => throw new NotImplementedException();
    public virtual Task<IReadOnlyList<PackageInfo>> FindPackagesByNameAsync(string name, CancellationToken ct = default) => throw new NotImplementedException();
    public virtual Task<IReadOnlyList<DiagramInfo>> FindElementInDiagramsAsync(string elementGuid, CancellationToken ct = default) => throw new NotImplementedException();
    public virtual Task<GuidSearchResult?> GuidSearchAsync(string guid, CancellationToken ct = default) => throw new NotImplementedException();

    public virtual Task<IReadOnlyList<ElementInfo>> FindElementsByStereotypeAsync(string stereotype, CancellationToken ct = default) => throw new NotImplementedException();
    public virtual Task<IReadOnlyList<ElementInfo>> FindElementsByTaggedValueAsync(string tagName, string? tagValue, CancellationToken ct = default) => throw new NotImplementedException();
    public virtual Task<IReadOnlyList<ElementDependency>> GetElementDependenciesAsync(string elementGuid, int depth, CancellationToken ct = default) => throw new NotImplementedException();
    public virtual Task<IReadOnlyList<SearchResult>> SearchModelAsync(string text, CancellationToken ct = default) => throw new NotImplementedException();
    public virtual Task<ModelMetrics> GetModelMetricsAsync(CancellationToken ct = default) => throw new NotImplementedException();
    public virtual Task<string> QueryModelAsync(string sql, CancellationToken ct = default) => throw new NotImplementedException();
    public virtual Task<string> ExportXmiAsync(string packageOrElementGuid, CancellationToken ct = default) => throw new NotImplementedException();

    public virtual Task<DiagramInfo> GetCurrentDiagramAsync(CancellationToken ct = default) => throw new NotImplementedException();
    public virtual Task<PackageInfo> GetCurrentPackageAsync(CancellationToken ct = default) => throw new NotImplementedException();
    public virtual Task<IReadOnlyList<ElementInfo>> GetCurrentElementsAsync(CancellationToken ct = default) => throw new NotImplementedException();
    public virtual Task<ConnectorInfo> GetCurrentConnectorAsync(CancellationToken ct = default) => throw new NotImplementedException();

    public virtual Task<IReadOnlyList<ElementInfo>> CreateOrUpdateElementsAsync(IReadOnlyList<ElementInfo> elements, CancellationToken ct = default) => throw new NotImplementedException();
    public virtual Task<IReadOnlyList<ConnectorInfo>> CreateOrUpdateConnectorsAsync(IReadOnlyList<ConnectorInfo> connectors, CancellationToken ct = default) => throw new NotImplementedException();
    public virtual Task<IReadOnlyList<DiagramInfo>> CreateOrUpdateDiagramsAsync(IReadOnlyList<DiagramInfo> diagrams, CancellationToken ct = default) => throw new NotImplementedException();
    public virtual Task<IReadOnlyList<PackageInfo>> CreateOrUpdatePackagesAsync(IReadOnlyList<PackageInfo> packages, CancellationToken ct = default) => throw new NotImplementedException();
    public virtual Task DeleteConnectorsOrMessagesAsync(IReadOnlyList<string> guids, CancellationToken ct = default) => throw new NotImplementedException();
    public virtual Task<IReadOnlyList<ElementInfo>> CloneElementsAsync(IReadOnlyList<string> elementGuids, string targetPackageGuid, CancellationToken ct = default) => throw new NotImplementedException();
    public virtual Task<PackageInfo> ClonePackageAsync(string packageGuid, string targetParentPackageGuid, CancellationToken ct = default) => throw new NotImplementedException();
    public virtual Task PlaceElementsOnDiagramAsync(string diagramGuid, IReadOnlyList<string> elementGuids, CancellationToken ct = default) => throw new NotImplementedException();
    public virtual Task OpenDiagramsAsync(IReadOnlyList<string> diagramGuids, CancellationToken ct = default) => throw new NotImplementedException();
    public virtual Task SelectElementInBrowserAsync(string elementGuid, CancellationToken ct = default) => throw new NotImplementedException();
    public virtual Task SelectElementInDiagramAsync(string diagramGuid, string elementGuid, CancellationToken ct = default) => throw new NotImplementedException();
    public virtual Task<string> CreateBaselineAsync(string packageGuid, string name, CancellationToken ct = default) => throw new NotImplementedException();
    public virtual Task ApplyBaselineAsync(string packageGuid, string baselineGuid, CancellationToken ct = default) => throw new NotImplementedException();
    public virtual Task<IReadOnlyList<OperationInfo>> CreateOrUpdateOperationsAsync(IReadOnlyList<OperationInfo> operations, CancellationToken ct = default) => throw new NotImplementedException();
    public virtual Task<IReadOnlyList<AttributeInfo>> CreateOrUpdateAttributesAsync(IReadOnlyList<AttributeInfo> attributes, CancellationToken ct = default) => throw new NotImplementedException();
    public virtual Task<IReadOnlyList<MessageInfo>> CreateOrUpdateMessagesAsync(IReadOnlyList<MessageInfo> messages, CancellationToken ct = default) => throw new NotImplementedException();
    public virtual Task LayoutConnectorsAsync(string diagramGuid, CancellationToken ct = default) => throw new NotImplementedException();
    public virtual Task ChangeConnectorVisibilityAsync(string diagramGuid, string connectorGuid, bool visible, CancellationToken ct = default) => throw new NotImplementedException();
    public virtual Task ReloadDiagramsAsync(IReadOnlyList<string> diagramGuids, CancellationToken ct = default) => throw new NotImplementedException();
    public virtual Task<IReadOnlyList<LinkedDocument>> ExportElementLinkedDocumentsAsync(string elementGuid, CancellationToken ct = default) => throw new NotImplementedException();
    public virtual Task ImportElementLinkedDocumentsAsync(string elementGuid, IReadOnlyList<LinkedDocument> documents, CancellationToken ct = default) => throw new NotImplementedException();
}
