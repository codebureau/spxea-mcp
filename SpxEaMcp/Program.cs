using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SpxEaMcp.Backends;

var builder = Host.CreateApplicationBuilder(args);

// stdio is the MCP transport, so stdout must stay reserved for protocol messages.
builder.Logging.AddConsole(options => options.LogToStandardErrorThreshold = LogLevel.Trace);

var backend = builder.Configuration["backend"]
    ?? throw new InvalidOperationException("--backend is required (sqlite|dbms|com)");

builder.Services.AddSingleton<IEaRepository>(_ => backend switch
{
    "sqlite" => new SqliteBackend(builder.Configuration["file"]
        ?? throw new InvalidOperationException("--file is required for --backend sqlite")),
    "dbms" => new DbmsBackend(builder.Configuration["connection-string"]
        ?? throw new InvalidOperationException("--connection-string is required for --backend dbms")),
    "com" => new ComBackend(),
    _ => throw new InvalidOperationException($"Unknown --backend '{backend}'. Expected sqlite, dbms, or com.")
});

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

await builder.Build().RunAsync();
