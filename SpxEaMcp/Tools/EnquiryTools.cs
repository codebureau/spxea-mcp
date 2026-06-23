using System.ComponentModel;
using ModelContextProtocol.Server;
using SpxEaMcp.Backends;
using SpxEaMcp.Models;

namespace SpxEaMcp.Tools;

[McpServerToolType]
public sealed class EnquiryTools(IEaRepository repository)
{
    [McpServerTool(Name = "get_root_packages")]
    [Description("Returns the EA model's root (top-level) packages.")]
    public async Task<IReadOnlyList<PackageInfo>> GetRootPackagesAsync(CancellationToken cancellationToken)
        => await repository.GetRootPackagesAsync(cancellationToken);

    [McpServerTool(Name = "get_packages_information")]
    [Description("Returns package details for the given package GUIDs.")]
    public async Task<IReadOnlyList<PackageInfo>> GetPackagesInformationAsync(
        [Description("EA package GUIDs to look up.")] IReadOnlyList<string> guids,
        CancellationToken cancellationToken)
        => await repository.GetPackagesInformationAsync(guids, cancellationToken);

    [McpServerTool(Name = "get_elements_information")]
    [Description("Returns element details for the given element GUIDs.")]
    public async Task<IReadOnlyList<ElementInfo>> GetElementsInformationAsync(
        [Description("EA element GUIDs to look up.")] IReadOnlyList<string> guids,
        CancellationToken cancellationToken)
        => await repository.GetElementsInformationAsync(guids, cancellationToken);

    [McpServerTool(Name = "get_connectors_information")]
    [Description("Returns connector (relationship) details for the given connector GUIDs.")]
    public async Task<IReadOnlyList<ConnectorInfo>> GetConnectorsInformationAsync(
        [Description("EA connector GUIDs to look up.")] IReadOnlyList<string> guids,
        CancellationToken cancellationToken)
        => await repository.GetConnectorsInformationAsync(guids, cancellationToken);

    [McpServerTool(Name = "get_diagrams_information")]
    [Description("Returns diagram details for the given diagram GUIDs.")]
    public async Task<IReadOnlyList<DiagramInfo>> GetDiagramsInformationAsync(
        [Description("EA diagram GUIDs to look up.")] IReadOnlyList<string> guids,
        CancellationToken cancellationToken)
        => await repository.GetDiagramsInformationAsync(guids, cancellationToken);

    [McpServerTool(Name = "find_elements_by_name")]
    [Description("Finds elements whose name contains the given text (case-insensitive substring match).")]
    public async Task<IReadOnlyList<ElementInfo>> FindElementsByNameAsync(
        [Description("Substring to search for in element names.")] string name,
        CancellationToken cancellationToken)
        => await repository.FindElementsByNameAsync(name, cancellationToken);

    [McpServerTool(Name = "find_packages_by_name")]
    [Description("Finds packages whose name contains the given text (case-insensitive substring match).")]
    public async Task<IReadOnlyList<PackageInfo>> FindPackagesByNameAsync(
        [Description("Substring to search for in package names.")] string name,
        CancellationToken cancellationToken)
        => await repository.FindPackagesByNameAsync(name, cancellationToken);

    [McpServerTool(Name = "find_element_in_diagrams")]
    [Description("Finds diagrams that show the given element, either placed directly or referenced as a classifier/instance.")]
    public async Task<IReadOnlyList<DiagramInfo>> FindElementInDiagramsAsync(
        [Description("GUID of the element to locate.")] string elementGuid,
        CancellationToken cancellationToken)
        => await repository.FindElementInDiagramsAsync(elementGuid, cancellationToken);

    [McpServerTool(Name = "guid_search")]
    [Description("Resolves an EA GUID to the object type and internal ID it belongs to (package, element, diagram, attribute, or operation).")]
    public async Task<GuidSearchResult?> GuidSearchAsync(
        [Description("The EA GUID to resolve.")] string guid,
        CancellationToken cancellationToken)
        => await repository.GuidSearchAsync(guid, cancellationToken);
}
