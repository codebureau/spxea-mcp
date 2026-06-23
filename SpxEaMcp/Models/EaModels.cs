namespace SpxEaMcp.Models;

public sealed record PackageInfo(
    string Guid,
    string Name,
    string? ParentGuid,
    string? Notes);

public sealed record ElementInfo(
    string Guid,
    string Name,
    string Type,
    string? Stereotype,
    string? PackageGuid,
    string? ParentElementGuid,
    string? Notes);

public sealed record ConnectorInfo(
    string Guid,
    string Type,
    string? Stereotype,
    string SourceElementGuid,
    string TargetElementGuid,
    string? Notes);

public sealed record DiagramInfo(
    string Guid,
    string Name,
    string Type,
    string? PackageGuid,
    string? ParentElementGuid);

public sealed record TaggedValue(
    string OwnerGuid,
    string Name,
    string Value);

public sealed record ElementDependency(
    string ElementGuid,
    string ConnectorGuid,
    string RelatedElementGuid,
    string ConnectorType,
    int Depth);

public sealed record SearchResult(
    string Guid,
    string ObjectType,
    string Name,
    string MatchedField,
    string Snippet);

public sealed record ModelMetrics(
    int PackageCount,
    int ElementCount,
    int ConnectorCount,
    int DiagramCount,
    IReadOnlyDictionary<string, int> ElementCountByType);

public sealed record OperationInfo(
    string Guid,
    string ElementGuid,
    string Name,
    string? ReturnType,
    string? Notes);

public sealed record AttributeInfo(
    string Guid,
    string ElementGuid,
    string Name,
    string? Type,
    string? Notes);

public sealed record MessageInfo(
    string Guid,
    string DiagramGuid,
    string SourceElementGuid,
    string TargetElementGuid,
    string Name,
    int SequenceNumber);

public sealed record LinkedDocument(
    string OwnerGuid,
    string FileName,
    string RtfContent);

/// <summary>EA GUIDs aren't namespaced by type, so resolving one means reporting which table it came from.</summary>
public sealed record GuidSearchResult(
    string ObjectType,
    string Guid,
    int InternalId);
