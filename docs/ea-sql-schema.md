# EA SQL schema reference

Working notes for implementing `SqliteBackend`/`DbmsBackend` enquiry tools. Extracted by
decompiling `MCP_EA.dll` (the Sparx Japan EA Add-In, found at
`Sparx Systems\EA\MCP_Addin\MCP_EA.dll` in the EA install — a managed .NET assembly, decompiled
with `ilspycmd`) and supplemented with publicly documented EA repository schema where the addin
relies on COM instead of raw SQL. The decompiled source itself is not vendored in this repo (it's
obfuscated, large, and not ours to redistribute) — only the extracted facts below are kept.

## Architecture note

`MCP_EA.dll` is the EA-side Add-In, not the MCP server itself. It hooks `EA_OnPostInitialized` /
`EA_FileOpen` and opens a named pipe (`"EA_MCP"`) that `MCP3.exe` (the actual MCP server process)
talks to. Every query below runs through EA's COM `Repository.SQLQuery()`, with a live EA session
already attached — that matters for two reasons:

- **Wildcards**: the addin's `LIKE` queries use `*`/`?` (Access/Jet-style), e.g.
  `WHERE Name LIKE '*foo*'`. EA's `SQLQuery()` translates these per the underlying DBMS. Our
  backends query SQLite/MySQL/SQL Server directly, so **use `%`/`_`, not `*`/`?`**.
- **Tagged values and stereotypes are fetched via COM collections** (`Element.TaggedValues`,
  `Connector.TaggedValues`, `Attribute.TaggedValues`), never via raw SQL in this addin — because it
  has a live session, it never needed to. Our SQL backends don't have that luxury and must query
  the underlying tables directly (see "Gaps" below).

## Core tables and the columns actually selected

Column aliases are the addin's own (`AS NM`, `AS GID`, etc.) — kept here since they show exactly
which columns are read.

**`t_package`** (root query: `WHERE Parent_ID = 0`)
```sql
SELECT Name AS NM, Notes AS NT, Package_ID AS PC, Parent_ID AS PA,
       CreatedDate AS CD, ModifiedDate AS MD
FROM t_package
```

**`t_object`** (elements). Root elements of a package: `WHERE Package_ID = {pkgId} AND ParentID = 0
AND NOT Object_Type = 'Package'`. Find-by-name: `WHERE Name LIKE '%text%' AND NOT Object_Type =
'Package'` (exact-match variant omits the wildcards).
```sql
SELECT Name AS NM, Object_Type AS TP, NType AS SU, Note AS NT, o.Object_ID AS OID,
       ea_guid AS GID, Classifier AS CLID, ParentID AS PID, PDATA1 AS P1, Package_ID AS PC,
       Classifier_guid AS CGID, Backcolor AS BCLR, BorderWidth AS WI, Fontcolor AS TCLR,
       Bordercolor AS DCLR
FROM t_object o
```
Gotcha: the element "subtype" column is named `NType`, not `Subtype` (inconsistent with
`t_connector`, see below). `Stereotype` is conspicuously **not** selected here — see "Gaps".

**`t_connector`**
```sql
SELECT Name AS NM, Connector_Type AS TP, Subtype AS SU, Notes AS NT, Connector_ID AS CID,
       ea_guid AS GID, Stereotype AS STE, Start_Object_ID AS SID, End_Object_ID AS EID,
       Direction AS DR, PDATA1 AS P1, PDATA2 AS P2, PtStartY AS SY, SourceRole AS RS,
       DestRole AS RT, SourceCard AS MS, DestCard AS MT, SourceAccess AS SS, DestAccess AS ST,
       IsBold AS WI, LineColor AS CLR
FROM t_connector c
```
Sequence-diagram messages are `t_connector` rows too, ordered/numbered via
`SELECT SeqNo FROM t_connector WHERE DiagramID = {diagramId} ORDER BY SeqNo DESC` (next message
number = max + 1).

**`t_diagram`**
```sql
SELECT Name AS NM, Diagram_Type AS TP, Notes AS NT, Diagram_ID AS DID, Package_ID AS PC,
       StyleEx AS SE, ParentID AS PID, ea_guid AS GID, CreatedDate AS CD, ModifiedDate AS MD
FROM t_diagram d
```

**`t_attribute`**
```sql
SELECT [ID] AS AID, Name AS NM, Type AS TP, Scope AS SC, Stereotype AS ST, Notes AS NT,
       [Default] AS VA, Classifier AS CID, Pos AS PO
FROM t_attribute
```

**`t_operation`** / **`t_operationparams`**
```sql
SELECT Name AS NM, Type AS TP, Scope AS SC, Stereotype AS ST, Notes AS NT, OperationID AS OID,
       Classifier AS CID, Pos AS PO, ea_guid AS GID
FROM t_operation

SELECT Name AS NM, Type AS TP, Notes AS NT, Classifier AS CID, ea_guid AS GID
FROM t_operationparams
```

**`t_objectscenarios`** (behaviors/test scenarios attached to an element)
```sql
SELECT Scenario AS SC, ScenarioType AS TY, NOTES AS NT, XMLContent AS XM, ea_guid AS GU
FROM t_objectscenarios WHERE Object_ID = {objectId} ORDER BY EValue
```

## Join/junction tables

- **`t_diagramobjects`** — elements placed on a diagram:
  `... INNER JOIN t_diagramobjects d ON o.Object_ID = d.Object_ID WHERE d.Diagram_ID = {id}`
- **`t_diagramlinks`** — connectors visible on a diagram (note the `NOT Hidden = 1` filter and the
  exclusion of sequence-diagram connectors, which are rendered as messages instead):
  `... INNER JOIN t_diagramlinks d ON c.Connector_ID = d.ConnectorID WHERE d.DiagramID = {id} AND
  NOT d.Hidden = 1 AND NOT c.Connector_Type = 'Sequence'`
- **`find_element_in_diagrams`** matches a diagram if the element is placed on it directly, OR if
  any placed element's `PDATA1`/`Classifier` points back at it (covers elements shown as an
  instance/classifier reference):
  ```sql
  ... WHERE EXISTS (SELECT 1 FROM t_diagramobjects do
                     WHERE d.Diagram_ID = do.Diagram_ID AND do.Object_ID = {elementId})
         OR EXISTS (SELECT 1 FROM t_diagramobjects do, t_object o
                     WHERE d.Diagram_ID = do.Diagram_ID AND do.Object_ID = o.Object_ID
                       AND (o.PDATA1 = '{elementGuid}' OR o.Classifier = {elementId}))
  ```

## `guid_search` algorithm

EA GUIDs aren't namespaced by type, so resolving one means probing every table that has an
`ea_guid` column:
```sql
SELECT 'Pkg' AS FT, Package_ID   AS OID FROM t_package   WHERE ea_guid = '{guid}'
UNION ALL
SELECT 'Obj' AS FT, Object_ID    AS OID FROM t_object    WHERE ea_guid = '{guid}'
UNION ALL
SELECT 'Dgm' AS FT, Diagram_ID   AS OID FROM t_diagram   WHERE ea_guid = '{guid}'
UNION ALL
SELECT 'Att' AS FT, [ID]         AS OID FROM t_attribute WHERE ea_guid = '{guid}'
UNION ALL
SELECT 'Ope' AS FT, OperationID  AS OID FROM t_operation WHERE ea_guid = '{guid}'
```
First matching row wins; `FT` tags the result type (`Pkg`/`Obj`/`Dgm`/`Att`/`Ope`), `OID` is that
table's internal numeric ID (not the GUID) — needed for any follow-up query, since most tables key
on the numeric ID rather than the GUID internally.

## MDG / custom properties / multi-stereotype storage

Profile-qualified stereotypes (e.g. `ArchiMate3::ArchiMate_ApplicationComponent`) and MDG custom
properties are **not** stored as plain text on `t_object`/`t_connector`. They live in `t_xref`:
```sql
SELECT Name AS NM, TYPE AS TP, [Behavior] AS BE, Description AS DE
FROM t_xref
WHERE Type IN ('element property', 'connector property')
  AND Name IN ('CustomProperties', 'MOFProps', 'Stereotypes')
  AND Client = '{elementOrConnectorGuid}'
```
`Description` is **not XML** — it's EA's own pseudo-tag delimited format, confirmed against
`EAExample.qea`:
```
@STEREO;Name=NavigationCell;GUID={E8D06774-24E1-4b6e-8E54-EC166F46BFCF};@ENDSTEREO;
```
One `@STEREO;...;@ENDSTEREO;` block per stereotype applied (multiple blocks concatenated for
multi-stereotype elements); `Name` is the bare stereotype name, `GUID` points at the stereotype's
defining element in the MDG profile's own model (follow it to resolve the owning profile name for
the `Profile::StereotypeName` form). `t_object.Stereotype`/`t_connector.Stereotype` holds only the
bare name with no profile prefix and is frequently blank even when `t_xref` has a `Stereotypes`
entry for that GUID — **`t_xref` is authoritative when present; fall back to the plain column
otherwise.** `CustomProperties`/`MOFProps` rows presumably use a similar `@`-delimited convention
(not yet confirmed against a real example) — re-check before relying on it.

## Tagged value tables (confirmed against `EAExample.qea`)

No raw SQL in the addin (COM-only there), but confirmed directly via `PRAGMA table_info` /
sample rows:

- **`t_objectproperties`** — element tagged values: `Object_ID, Property, Value, Notes, ea_guid`
- **`t_attributetag`** — attribute tagged values: `PropertyID, ElementID, Property, VALUE, NOTES, ea_guid`
- **`t_connectortag`** — connector tagged values: same shape as `t_attributetag`
- **`t_operationtag`** — operation tagged values: same shape as `t_attributetag`

Gotcha: the owning-row column is named `Object_ID` on `t_objectproperties` but `ElementID` on the
other three (despite "Element" being a misnomer there — it's actually the attribute/connector/
operation's own ID, not an element ID). Column casing (`VALUE`/`NOTES` vs `Value`/`Notes`) is also
inconsistent between tables — harmless in SQLite/MySQL (case-insensitive identifiers) but worth
matching exactly if a backend ever goes through a case-sensitive provider.
