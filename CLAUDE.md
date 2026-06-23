# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Repository status

The project is scaffolded but unimplemented: `IEaRepository` declares the full tool surface, all
three backends exist as stubs (every method throws `NotImplementedException`, except
`get_current_*` on the SQL backends which throw `EaNotSupportedException`), and one example tool
(`get_root_packages`) is wired end-to-end to prove the MCP pipeline works. No backend has real EA
data access yet.

The natural next steps, per `CONTEXT.md`, are (in order):
1. ~~Scaffold the C# project structure and `IEaRepository` interface~~ — done
2. Decompile `MCP_EA.dll` (Sparx Japan's EA Addin) to extract the EA SQL schema and queries
3. Implement `SqliteBackend` enquiry tools against a real `.qea` file (`EABase.qea` from the EA install is a convenient test fixture)
4. Implement `DbmsBackend` and `ComBackend`
5. Wire up the remaining MCP tool registrations in `Tools/`

### Commands

```
dotnet build                                                    # build (solution: spxea-mcp.slnx)
dotnet run --project SpxEaMcp -- --backend sqlite --file <path.qea>
```

`global.json` pins the SDK to 9.0.x even if a newer SDK is also installed. No test project exists
yet — add one under a `tests/` or `SpxEaMcp.Tests/` folder when real backend logic lands.

**Note on manually testing the stdio transport**: piping pre-recorded NDJSON into the process via a
file or `dotnet run` and closing stdin immediately races the transport's shutdown signal and can
silently drop the last response(s) before they flush — this is a test-harness artifact, not a bug.
Real MCP clients hold stdin open for the life of the session, so it isn't an issue in practice. To
manually verify behavior, keep stdin open (e.g. a .NET `Process` with `RedirectStandardInput` that
you write to and `Flush()`, closing it only after reading the expected responses), or use an actual
MCP client/inspector.

## What this project is

An MCP (Model Context Protocol) server for **Sparx Enterprise Architect**, written in C# / .NET 9.
It's a **reference implementation** — designed to be legible and portable, not a production-hardened
deployment. Inspired by Sparx Systems Japan's `MCP3.exe`, but reimplemented from scratch with a
multi-backend architecture and a wider tool surface.

Full domain glossary (EA, Repository, Package, Element, Connector, Diagram, Tagged Value,
Stereotype, MDG, Pro Cloud Server, Classifier, Linked Document, Baseline, Backend) lives in
`CONTEXT.md` — read it before working in this area; don't drift to synonyms it avoids.

## Target architecture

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

Backend is selected via CLI args at startup (`--backend sqlite --file ...`, `--backend dbms
--connection-string ...`, `--backend com`), supplied as `args` in the MCP client config.

Single-project layout:

```
SpxEaMcp/
├── Program.cs
├── Tools/          # MCP tool definitions ([McpServerTool] methods)
├── Backends/       # IEaRepository interface + all three implementations
├── Models/         # Shared DTOs (ElementInfo, PackageInfo, ConnectorInfo, etc.)
└── lib/            # Vendored Interop.EA.dll
```

### Tool surface (see `CONTEXT.md` for the full list)

- **Enquiry + extended enquiry tools** — implemented across all three backends (e.g.
  `get_root_packages`, `find_elements_by_stereotype`, `search_model`, `query_model` (SQL-only),
  `export_xmi`).
- **`get_current_*` tools** — COM backend only; SQL backends return `NotSupported`.
- **Write/manipulation tools** — stubbed, COM-only; SQL backends throw `NotImplementedException`.

### Key design decisions

- **Single project** for all backends/tools/models — easier to read as a reference; splitting is a
  straightforward later refactor.
- **`IEaRepository` is tool-shaped** — methods map to MCP tool inputs/outputs, not low-level EA
  objects, to avoid a mapping layer.
- **MDG handled at query time** — stereotypes and tagged-value keys are query parameters; the server
  doesn't need the MDG schema upfront. MDG introspection (`.mts` files) is a planned extension.
- **`Interop.EA.dll` is vendored** in `lib/` — no NuGet package exists for it.

## Agent skills

### Issue tracker

Issues and PRDs live as GitHub issues on `codebureau/spxea-mcp`. Use the `gh` CLI for all operations
— see `docs/agents/issue-tracker.md` for conventions (create/list/comment/label/close).

### Triage labels

Label vocabulary: `needs-triage`, `needs-info`, `ready-for-agent`, `ready-for-human`, `wontfix`. See
`docs/agents/triage-labels.md`.

### Domain docs

Single-context repo: one `CONTEXT.md` + `docs/adr/` at the root. Read relevant ADRs before working in
an area, and flag (don't silently override) any contradiction with an existing ADR. See
`docs/agents/domain.md`.
