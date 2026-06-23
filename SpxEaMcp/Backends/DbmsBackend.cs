namespace SpxEaMcp.Backends;

/// <summary>
/// Reads a server-hosted EA repository (MySQL / SQL Server) via connection string.
/// Shares the same SQL schema as <see cref="SqliteBackend"/> once it's extracted.
/// </summary>
public sealed class DbmsBackend(string connectionString) : SqlEaRepositoryBase
{
    public string ConnectionString { get; } = connectionString;
}
