using SpxEaMcp.Models;

namespace SpxEaMcp.Backends;

/// <summary>
/// Tool-shaped abstraction over an EA repository. Methods correspond to MCP tool
/// inputs/outputs rather than low-level EA domain objects (see CONTEXT.md "Key design decisions").
/// </summary>
public interface IEaRepository
{
    // --- Enquiry tools: implemented across all three backends ---

    Task<IReadOnlyList<PackageInfo>> GetRootPackagesAsync(CancellationToken ct = default);

    Task<IReadOnlyList<PackageInfo>> GetPackagesInformationAsync(IReadOnlyList<string> guids, CancellationToken ct = default);

    Task<IReadOnlyList<ElementInfo>> GetElementsInformationAsync(IReadOnlyList<string> guids, CancellationToken ct = default);

    Task<IReadOnlyList<ConnectorInfo>> GetConnectorsInformationAsync(IReadOnlyList<string> guids, CancellationToken ct = default);

    Task<IReadOnlyList<DiagramInfo>> GetDiagramsInformationAsync(IReadOnlyList<string> guids, CancellationToken ct = default);

    Task<IReadOnlyList<ElementInfo>> FindElementsByNameAsync(string name, CancellationToken ct = default);

    Task<IReadOnlyList<PackageInfo>> FindPackagesByNameAsync(string name, CancellationToken ct = default);

    Task<IReadOnlyList<DiagramInfo>> FindElementInDiagramsAsync(string elementGuid, CancellationToken ct = default);

    Task<GuidSearchResult?> GuidSearchAsync(string guid, CancellationToken ct = default);

    // --- Extended enquiry tools: implemented across all three backends ---

    Task<IReadOnlyList<ElementInfo>> FindElementsByStereotypeAsync(string stereotype, CancellationToken ct = default);

    Task<IReadOnlyList<ElementInfo>> FindElementsByTaggedValueAsync(string tagName, string? tagValue, CancellationToken ct = default);

    Task<IReadOnlyList<ElementDependency>> GetElementDependenciesAsync(string elementGuid, int depth, CancellationToken ct = default);

    Task<IReadOnlyList<SearchResult>> SearchModelAsync(string text, CancellationToken ct = default);

    Task<ModelMetrics> GetModelMetricsAsync(CancellationToken ct = default);

    /// <summary>Raw SQL passthrough. SQL backends only; COM backend throws <see cref="NotSupportedException"/>.</summary>
    Task<string> QueryModelAsync(string sql, CancellationToken ct = default);

    Task<string> ExportXmiAsync(string packageOrElementGuid, CancellationToken ct = default);

    // --- get_current_* tools: COM backend only. SQL backends throw EaNotSupportedException. ---

    Task<DiagramInfo> GetCurrentDiagramAsync(CancellationToken ct = default);

    Task<PackageInfo> GetCurrentPackageAsync(CancellationToken ct = default);

    Task<IReadOnlyList<ElementInfo>> GetCurrentElementsAsync(CancellationToken ct = default);

    Task<ConnectorInfo> GetCurrentConnectorAsync(CancellationToken ct = default);

    // --- Write / manipulation tools: stubbed, COM-only. SQL backends throw NotImplementedException. ---

    Task<IReadOnlyList<ElementInfo>> CreateOrUpdateElementsAsync(IReadOnlyList<ElementInfo> elements, CancellationToken ct = default);

    Task<IReadOnlyList<ConnectorInfo>> CreateOrUpdateConnectorsAsync(IReadOnlyList<ConnectorInfo> connectors, CancellationToken ct = default);

    Task<IReadOnlyList<DiagramInfo>> CreateOrUpdateDiagramsAsync(IReadOnlyList<DiagramInfo> diagrams, CancellationToken ct = default);

    Task<IReadOnlyList<PackageInfo>> CreateOrUpdatePackagesAsync(IReadOnlyList<PackageInfo> packages, CancellationToken ct = default);

    Task DeleteConnectorsOrMessagesAsync(IReadOnlyList<string> guids, CancellationToken ct = default);

    Task<IReadOnlyList<ElementInfo>> CloneElementsAsync(IReadOnlyList<string> elementGuids, string targetPackageGuid, CancellationToken ct = default);

    Task<PackageInfo> ClonePackageAsync(string packageGuid, string targetParentPackageGuid, CancellationToken ct = default);

    Task PlaceElementsOnDiagramAsync(string diagramGuid, IReadOnlyList<string> elementGuids, CancellationToken ct = default);

    Task OpenDiagramsAsync(IReadOnlyList<string> diagramGuids, CancellationToken ct = default);

    Task SelectElementInBrowserAsync(string elementGuid, CancellationToken ct = default);

    Task SelectElementInDiagramAsync(string diagramGuid, string elementGuid, CancellationToken ct = default);

    Task<string> CreateBaselineAsync(string packageGuid, string name, CancellationToken ct = default);

    Task ApplyBaselineAsync(string packageGuid, string baselineGuid, CancellationToken ct = default);

    Task<IReadOnlyList<OperationInfo>> CreateOrUpdateOperationsAsync(IReadOnlyList<OperationInfo> operations, CancellationToken ct = default);

    Task<IReadOnlyList<AttributeInfo>> CreateOrUpdateAttributesAsync(IReadOnlyList<AttributeInfo> attributes, CancellationToken ct = default);

    Task<IReadOnlyList<MessageInfo>> CreateOrUpdateMessagesAsync(IReadOnlyList<MessageInfo> messages, CancellationToken ct = default);

    Task LayoutConnectorsAsync(string diagramGuid, CancellationToken ct = default);

    Task ChangeConnectorVisibilityAsync(string diagramGuid, string connectorGuid, bool visible, CancellationToken ct = default);

    Task ReloadDiagramsAsync(IReadOnlyList<string> diagramGuids, CancellationToken ct = default);

    Task<IReadOnlyList<LinkedDocument>> ExportElementLinkedDocumentsAsync(string elementGuid, CancellationToken ct = default);

    Task ImportElementLinkedDocumentsAsync(string elementGuid, IReadOnlyList<LinkedDocument> documents, CancellationToken ct = default);
}
