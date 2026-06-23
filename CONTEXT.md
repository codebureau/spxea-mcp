# SpxEaMcp — Context

## What this is

An MCP (Model Context Protocol) server for **Sparx Enterprise Architect**, written in C# / .NET 9.
This repository is a **reference implementation** — designed to be legible and portable to other environments where EA is installed, rather than a production-hardened deployment.

Inspired by the Sparx Systems Japan MCP Server (ships as `MCP3.exe` in the EA install), but reimplemented from scratch with a multi-backend architecture and an expanded tool surface.

## Domain concepts

| Term | Meaning |
|---|---|
| **EA** | Sparx Enterprise Architect — the modelling tool |
| **Repository** | An EA model store. Can be a `.qea` SQLite file, a server DBMS (MySQL/SQL Server), or a cloud repo accessed via Pro Cloud Server |
| **Package** | A container node in the EA model tree. Root packages are the top-level nodes |
| **Element** | Any model node (Class, Component, ArchiMate_Node, custom stereotype, etc.) owned by a Package or another Element |
| **Connector** | A relationship between two Elements (Association, Dependency, ArchiMate_Serving, etc.) |
| **Diagram** | A visual canvas owned by a Package or Element; contains placed Elements and Connectors |
| **Tagged Value** | A key-value metadata property on an Element, Connector, Package, or Diagram |
| **Stereotype** | A profile extension on an Element or Connector, e.g. `ArchiMate3::ArchiMate_ApplicationComponent` |
| **MDG** | Model Driven Generation — a Sparx technology package that defines custom stereotypes, tagged value schemas, diagram types, and toolboxes. This project's primary user works with a custom MDG |
| **Pro Cloud Server (PCS)** | Sparx's cloud gateway for DBMS-hosted repositories. Enterprise deployments typically use this |
| **Classifier** | An Element that types another Element (e.g. a Class that types an Object) |
| **Linked Document** | An RTF document embedded in or attached to an Element |
| **Baseline** | A named snapshot/backup of a Package at a point in time |
| **Backend** | This project's abstraction for how the server accesses EA data: `sqlite`, `dbms`, or `com` |

## Architecture

```
MCP Client (Claude Desktop, etc.)
        │  stdio / MCP protocol
        ▼
   SpxEaMcp.exe
        │
        ├─ IEaRepository
        │       ├── SqliteBackend   (.qea files — SQLite direct access)
        │       ├── DbmsBackend     (MySQL / SQL Server — connection string)
        │       └── ComBackend      (live EA session — COM automation)
        │
        └─ lib/Interop.EA.dll       (vendored EA COM interop, no NuGet package)
```

### Backend selection

Passed as command-line arguments at startup. Examples:

```
spxea-mcp.exe --backend sqlite --file "C:\models\mymodel.qea"
spxea-mcp.exe --backend dbms --connection-string "Server=ea-db;Database=eadb;..."
spxea-mcp.exe --backend com
```

The MCP client config (Claude Desktop `claude_desktop_config.json`) supplies these as `args`.

### Project structure

```
SpxEaMcp/
├── Program.cs
├── Tools/          # MCP tool definitions ([McpServerTool] methods)
├── Backends/       # IEaRepository interface + all three implementations
├── Models/         # Shared DTOs (ElementInfo, PackageInfo, ConnectorInfo, etc.)
└── lib/            # Vendored Interop.EA.dll
```

## Tool surface

### Enquiry tools — implemented across all three backends

- `get_root_packages`
- `get_packages_information`
- `get_elements_information`
- `get_connectors_information`
- `get_diagrams_information`
- `find_elements_by_name`
- `find_packages_by_name`
- `find_element_in_diagrams`
- `guid_search`

### Extended enquiry tools — implemented across all three backends

- `find_elements_by_stereotype`
- `find_elements_by_tagged_value`
- `get_element_dependencies` (transitive connector traversal)
- `search_model` (full-text: names, notes, tagged values)
- `get_model_metrics` (element/diagram/connector counts by type/package)
- `query_model` (raw SQL passthrough — SQL backends only)
- `export_xmi` (package/element XMI export)

### `get_current_*` tools — COM backend only

`get_current_diagram`, `get_current_package`, `get_current_elements`, `get_current_connector`.
SQL backends return a `NotSupported` result with: `"This tool requires a live EA session (--backend com)"`.

### Write / manipulation tools — stubbed, COM-only

`create_or_update_elements`, `create_or_update_connectors`, `create_or_update_diagrams`,
`create_or_update_packages`, `create_or_update_operations`, `create_or_update_attributes`,
`create_or_update_messages`, `delete_connectors_or_messages`, `clone_elements`, `clone_package`,
`place_elements_on_diagram`, `layout_connectors`, `change_connector_visibility`,
`open_diagrams`, `reload_diagrams`, `select_element_in_browser`, `select_element_in_diagram`,
`export_element_linked_documents`, `import_element_linked_documents`,
`create_baseline`, `apply_baseline`.

SQL backends throw `NotImplementedException`. COM backend is a stub pending full implementation.

## Key design decisions

- **Single project** — all backends, tools, and models in one `SpxEaMcp` project. Easier to read as a reference; splitting projects is a straightforward later refactor.
- **`IEaRepository` is tool-shaped** — methods correspond roughly to MCP tool inputs/outputs, not to low-level EA domain objects. Avoids a mapping layer in a reference codebase.
- **SQL schema source** — derived by decompiling `MCP_EA.dll` (the Sparx Japan EA Addin, ships in the EA install) and supplemented by community-documented EA schema.
- **MDG handled at query time** — stereotypes and tagged value keys are first-class query parameters. The server does not need to know the MDG schema upfront. MDG definition introspection (reading `.mts` files) is a planned future extension.
- **`Interop.EA.dll` vendored in `lib/`** — no NuGet package exists; vendoring is standard practice for proprietary COM interop assemblies.

## Out of scope (planned future extensions)

- MDG definition introspection (`read_mdg_technology`)
- HTTP/SSE transport (currently stdio only)
- Direct Pro Cloud Server API access without EA running
- DBMS repositories without EA (connection string access requires EA schema knowledge beyond current scope)

Natural next steps (in order):
1. /init or scaffold the C# project structure and IEaRepository interface
2. Decompile MCP_EA.dll to extract the EA SQL schema and queries
3. Implement the SqliteBackend enquiry tools against a real .qea file (the EABase.qea in the EA install is a convenient test fixture)
4. Stub the DbmsBackend and ComBackend
5. Wire up the MCP tool registrations