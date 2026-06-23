# lib/

Vendored EA COM interop assembly goes here: `Interop.EA.dll`, copied from the EA install
(typically `C:\Program Files\Sparx Systems\EA\Interop.EA.dll` or generated via `tlbimp` against
`EA.dll`'s COM type library — see CONTEXT.md). No NuGet package exists for it.

Not yet vendored. `ComBackend` doesn't reference it yet since the assembly isn't present in this
checkout — add the `<COMReference>` / `<Reference HintPath="lib/Interop.EA.dll">` to
`SpxEaMcp.csproj` once it's copied in.
