namespace SpxEaMcp.Backends;

/// <summary>
/// Reads a .qea file directly via SQLite. Enquiry/extended-enquiry tool bodies land here
/// once the EA SQL schema is extracted from MCP_EA.dll (see CONTEXT.md next steps).
/// </summary>
public sealed class SqliteBackend(string filePath) : SqlEaRepositoryBase
{
    public string FilePath { get; } = filePath;
}
