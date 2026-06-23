using Microsoft.Data.Sqlite;
using SpxEaMcp.Models;

namespace SpxEaMcp.Backends;

/// <summary>
/// Reads a .qea file directly via SQLite. Queries and column mappings are derived from
/// docs/ea-sql-schema.md (decompiled from MCP_EA.dll, confirmed against a real EAExample.qea).
/// </summary>
public sealed class SqliteBackend(string filePath) : SqlEaRepositoryBase
{
    public string FilePath { get; } = filePath;

    private const string PackageSelect = """
        SELECT p.ea_guid AS Guid, p.Name AS Name, p.Notes AS Notes, parent.ea_guid AS ParentGuid
        FROM t_package p
        LEFT JOIN t_package parent ON p.Parent_ID = parent.Package_ID
        """;

    private const string ElementSelect = """
        SELECT o.ea_guid AS Guid, o.Name AS Name, o.Object_Type AS Type, o.Stereotype AS Stereotype,
               o.Note AS Notes, pkg.ea_guid AS PackageGuid, parent.ea_guid AS ParentElementGuid
        FROM t_object o
        LEFT JOIN t_package pkg ON o.Package_ID = pkg.Package_ID
        LEFT JOIN t_object parent ON o.ParentID = parent.Object_ID
        """;

    private const string ConnectorSelect = """
        SELECT c.ea_guid AS Guid, c.Connector_Type AS Type, c.Stereotype AS Stereotype, c.Notes AS Notes,
               src.ea_guid AS SourceElementGuid, dst.ea_guid AS TargetElementGuid
        FROM t_connector c
        LEFT JOIN t_object src ON c.Start_Object_ID = src.Object_ID
        LEFT JOIN t_object dst ON c.End_Object_ID = dst.Object_ID
        """;

    private const string DiagramSelect = """
        SELECT d.ea_guid AS Guid, d.Name AS Name, d.Diagram_Type AS Type,
               pkg.ea_guid AS PackageGuid, parentEl.ea_guid AS ParentElementGuid
        FROM t_diagram d
        LEFT JOIN t_package pkg ON d.Package_ID = pkg.Package_ID
        LEFT JOIN t_object parentEl ON d.ParentID = parentEl.Object_ID
        """;

    public override async Task<IReadOnlyList<PackageInfo>> GetRootPackagesAsync(CancellationToken ct = default)
    {
        await using var connection = await OpenConnectionAsync(ct);
        await using var command = connection.CreateCommand();
        command.CommandText = $"{PackageSelect} WHERE p.Parent_ID = 0";
        return await ReadPackagesAsync(command, ct);
    }

    public override async Task<IReadOnlyList<PackageInfo>> GetPackagesInformationAsync(IReadOnlyList<string> guids, CancellationToken ct = default)
    {
        if (guids.Count == 0) return [];
        await using var connection = await OpenConnectionAsync(ct);
        await using var command = connection.CreateCommand();
        command.CommandText = $"{PackageSelect} WHERE p.ea_guid IN ({AddGuidParameters(command, guids)})";
        return await ReadPackagesAsync(command, ct);
    }

    public override async Task<IReadOnlyList<PackageInfo>> FindPackagesByNameAsync(string name, CancellationToken ct = default)
    {
        await using var connection = await OpenConnectionAsync(ct);
        await using var command = connection.CreateCommand();
        command.CommandText = $"{PackageSelect} WHERE p.Name LIKE @pattern";
        command.Parameters.AddWithValue("@pattern", $"%{name}%");
        return await ReadPackagesAsync(command, ct);
    }

    public override async Task<IReadOnlyList<ElementInfo>> GetElementsInformationAsync(IReadOnlyList<string> guids, CancellationToken ct = default)
    {
        if (guids.Count == 0) return [];
        await using var connection = await OpenConnectionAsync(ct);
        await using var command = connection.CreateCommand();
        command.CommandText = $"{ElementSelect} WHERE o.ea_guid IN ({AddGuidParameters(command, guids)})";
        return await ReadElementsAsync(command, ct);
    }

    public override async Task<IReadOnlyList<ElementInfo>> FindElementsByNameAsync(string name, CancellationToken ct = default)
    {
        await using var connection = await OpenConnectionAsync(ct);
        await using var command = connection.CreateCommand();
        command.CommandText = $"{ElementSelect} WHERE o.Name LIKE @pattern AND NOT o.Object_Type = 'Package'";
        command.Parameters.AddWithValue("@pattern", $"%{name}%");
        return await ReadElementsAsync(command, ct);
    }

    public override async Task<IReadOnlyList<ConnectorInfo>> GetConnectorsInformationAsync(IReadOnlyList<string> guids, CancellationToken ct = default)
    {
        if (guids.Count == 0) return [];
        await using var connection = await OpenConnectionAsync(ct);
        await using var command = connection.CreateCommand();
        command.CommandText = $"{ConnectorSelect} WHERE c.ea_guid IN ({AddGuidParameters(command, guids)})";
        return await ReadConnectorsAsync(command, ct);
    }

    public override async Task<IReadOnlyList<DiagramInfo>> GetDiagramsInformationAsync(IReadOnlyList<string> guids, CancellationToken ct = default)
    {
        if (guids.Count == 0) return [];
        await using var connection = await OpenConnectionAsync(ct);
        await using var command = connection.CreateCommand();
        command.CommandText = $"{DiagramSelect} WHERE d.ea_guid IN ({AddGuidParameters(command, guids)})";
        return await ReadDiagramsAsync(command, ct);
    }

    public override async Task<IReadOnlyList<DiagramInfo>> FindElementInDiagramsAsync(string elementGuid, CancellationToken ct = default)
    {
        await using var connection = await OpenConnectionAsync(ct);
        await using var command = connection.CreateCommand();
        // An element appears on a diagram if it's placed directly, or if a placed element
        // references it as a classifier/instance (PDATA1/Classifier) — see docs/ea-sql-schema.md.
        command.CommandText = $"""
            {DiagramSelect}
            WHERE EXISTS (
                SELECT 1 FROM t_diagramobjects ddo
                WHERE ddo.Diagram_ID = d.Diagram_ID
                  AND ddo.Object_ID = (SELECT Object_ID FROM t_object WHERE ea_guid = @elementGuid)
            )
            OR EXISTS (
                SELECT 1 FROM t_diagramobjects ddo2, t_object placed
                WHERE ddo2.Diagram_ID = d.Diagram_ID AND ddo2.Object_ID = placed.Object_ID
                  AND (placed.PDATA1 = @elementGuid
                       OR placed.Classifier = (SELECT Object_ID FROM t_object WHERE ea_guid = @elementGuid))
            )
            """;
        command.Parameters.AddWithValue("@elementGuid", elementGuid);
        return await ReadDiagramsAsync(command, ct);
    }

    public override async Task<GuidSearchResult?> GuidSearchAsync(string guid, CancellationToken ct = default)
    {
        await using var connection = await OpenConnectionAsync(ct);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT 'Package' AS ObjectType, ea_guid AS Guid, Package_ID AS Id FROM t_package WHERE ea_guid = @guid
            UNION ALL
            SELECT 'Element', ea_guid, Object_ID FROM t_object WHERE ea_guid = @guid
            UNION ALL
            SELECT 'Diagram', ea_guid, Diagram_ID FROM t_diagram WHERE ea_guid = @guid
            UNION ALL
            SELECT 'Attribute', ea_guid, ID FROM t_attribute WHERE ea_guid = @guid
            UNION ALL
            SELECT 'Operation', ea_guid, OperationID FROM t_operation WHERE ea_guid = @guid
            LIMIT 1
            """;
        command.Parameters.AddWithValue("@guid", guid);
        await using var reader = await command.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct)) return null;
        return new GuidSearchResult(GetString(reader, "ObjectType"), GetString(reader, "Guid"), GetInt32(reader, "Id"));
    }

    private async Task<SqliteConnection> OpenConnectionAsync(CancellationToken ct)
    {
        var connection = new SqliteConnection($"Data Source={FilePath};Mode=ReadOnly");
        await connection.OpenAsync(ct);
        return connection;
    }

    private static string AddGuidParameters(SqliteCommand command, IReadOnlyList<string> guids)
    {
        var names = new string[guids.Count];
        for (int i = 0; i < guids.Count; i++)
        {
            names[i] = $"@g{i}";
            command.Parameters.AddWithValue(names[i], guids[i]);
        }
        return string.Join(",", names);
    }

    private static async Task<IReadOnlyList<PackageInfo>> ReadPackagesAsync(SqliteCommand command, CancellationToken ct)
    {
        var results = new List<PackageInfo>();
        await using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            results.Add(new PackageInfo(
                GetString(reader, "Guid"),
                GetString(reader, "Name"),
                GetNullableString(reader, "ParentGuid"),
                GetNullableString(reader, "Notes")));
        }
        return results;
    }

    private static async Task<IReadOnlyList<ElementInfo>> ReadElementsAsync(SqliteCommand command, CancellationToken ct)
    {
        var results = new List<ElementInfo>();
        await using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            results.Add(new ElementInfo(
                GetString(reader, "Guid"),
                GetString(reader, "Name"),
                GetString(reader, "Type"),
                GetNullableString(reader, "Stereotype"),
                GetNullableString(reader, "PackageGuid"),
                GetNullableString(reader, "ParentElementGuid"),
                GetNullableString(reader, "Notes")));
        }
        return results;
    }

    private static async Task<IReadOnlyList<ConnectorInfo>> ReadConnectorsAsync(SqliteCommand command, CancellationToken ct)
    {
        var results = new List<ConnectorInfo>();
        await using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            results.Add(new ConnectorInfo(
                GetString(reader, "Guid"),
                GetString(reader, "Type"),
                GetNullableString(reader, "Stereotype"),
                GetNullableString(reader, "SourceElementGuid") ?? "",
                GetNullableString(reader, "TargetElementGuid") ?? "",
                GetNullableString(reader, "Notes")));
        }
        return results;
    }

    private static async Task<IReadOnlyList<DiagramInfo>> ReadDiagramsAsync(SqliteCommand command, CancellationToken ct)
    {
        var results = new List<DiagramInfo>();
        await using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            results.Add(new DiagramInfo(
                GetString(reader, "Guid"),
                GetString(reader, "Name"),
                GetString(reader, "Type"),
                GetNullableString(reader, "PackageGuid"),
                GetNullableString(reader, "ParentElementGuid")));
        }
        return results;
    }

    private static string? GetNullableString(SqliteDataReader reader, string column)
    {
        int ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
    }

    private static string GetString(SqliteDataReader reader, string column) => reader.GetString(reader.GetOrdinal(column));

    private static int GetInt32(SqliteDataReader reader, string column) => reader.GetInt32(reader.GetOrdinal(column));
}
