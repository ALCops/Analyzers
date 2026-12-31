---
paths:
  - "src/ALCops.PlatformCop/**/MandatoryFieldMissingOnApiPage*"
  - "src/ALCops.PlatformCop.Test/Rules/MandatoryFieldMissingOnApiPage/**"
---

# PC0026: MandatoryFieldMissingOnApiPage

## Purpose

Requires every API page to expose `SystemId` as control `id` and `SystemModifiedAt` as control `lastModifiedDateTime`. API consumers rely on both for addressing entities and for delta synchronisation.

Registers `RegisterSymbolAction` on `SymbolKind.Page`; one diagnostic per missing pair, reported on the page.

## Design decisions

| Decision | Rationale |
|---|---|
| Existence is decided from `IPageTypeSymbol.FlattenedControls` (`RelatedFieldSymbol.Name` and control `Name`), not from the source text | The source expression can be `Rec.SystemId`, `this.Rec.SystemId`, `Rec."SystemId"` or a bare `SystemId`; only the bound field symbol is spelling-independent. `FlattenedControls` also covers controls outside the repeater |
| The control must also read the page's own source record (Common's `IControlSymbol.IsSourceRecordField`, shared with LC0063) | `RelatedFieldSymbol` is set for a field of any record variable. The `SystemId` of another record, or of a second variable of the same table, does not identify the entity the page exposes, and neither does `xRec` |
| A field exposed under another control name still reports | The API contract needs the exact property names `id` and `lastModifiedDateTime`, not just the fields |
| Pages with `SourceTableTemporary = true` are skipped | A temporary source has no persisted `SystemId`/`SystemModifiedAt` to expose |
| Pages without a `SourceTable` are skipped | There is no `Rec` whose system fields the page could expose |
| A page with a `SourceTable` whose only table fields come from other record variables still reports | It has an entity and exposes data, so the contract applies; the receiver only matters for the two mandatory fields |

### Receiver-form verdicts

The receiver axis is the source expression of a field control on the API page. "ok" and "fixed" both mean that the form is handled and that the named fixture pins it; "fixed" forms were wrong before. "By design" forms do not count as exposing the field, so the page is reported. `HD` is `HasDiagnostic/`, `ND` is `NoDiagnostic/`.

| Form | Verdict | Fixture | CodeFix fixture (`HasFix/` unless stated) |
|---|---|---|---|
| `Rec."Field"` | ok | HD `MissingExposedAsId`, ND `FieldsIdAndLastModifiedDateTimeDeclared` | `MissingSystemModifiedAt`, `ExistingIdQuotedField` |
| Bare `"Field"` (implicit with) | ok | HD `MissingExposedAsIdBareSelf`, ND `ExposedFieldsBareSelf` | `ExistingIdImplicitRec` |
| `this.Rec."Field"` (runtime 14.0+) | ok | HD `MissingExposedAsIdThisRecSelf`, ND `ExposedFieldsThisRecSelf` | `ExistingIdThisQualified` |
| Named record variable of another table | fixed, by design not an exposure | HD `ExposedIdNamedVariable`, `ExposedLastModifiedDateTimeNamedVariable` | `ControlNameUsedByNamedVariable`, `NoFix/ControlNameUsedByNamedVariable` |
| Named record variable of the source table | fixed, by design not an exposure | HD `ExposedIdNamedVariableOfSourceTable` | same path, see below |
| `this.OtherRec."Field"` (runtime 14.0+) | fixed, by design not an exposure | HD `ExposedIdThisNamedVariable` | same path, see below |
| `xRec."Field"` | fixed, by design not an exposure | HD `ExposedIdXRec` | same path, see below |
| Named record variable next to the exposed `Rec` fields | ok | ND `ExposedFieldsNextToNamedVariable` | n/a, nothing is missing |
| Only named record variable fields, with a `SourceTable` | ok, reported | HD `MissingFieldsNamedVariable` | same path, see below |
| Named record variable, page without `SourceTable` | fixed, not reported | ND `MissingFieldsNamedVariableWithoutSourceTable`, `ExposedFieldsNamedVariableWithoutSourceTable` | n/a, no diagnostic |
| Namespaced, fully qualified `SourceTable`, `Rec` | ok | HD `MissingExposedAsIdNamespacedRecSelf`, ND `ExposedFieldsNamespacedRecSelf` | `ExistingIdNamespacedRecSelf` |
| Namespaced, fully qualified `SourceTable`, bare | ok | HD `MissingExposedAsIdNamespacedBareSelf`, ND `ExposedFieldsNamespacedBareSelf` | `ExistingIdNamespacedBareSelf` |
| Namespaced, fully qualified named variable | fixed, by design not an exposure | HD `ExposedIdNamespacedNamedVariable` | same path, see below |

n/a:

- `this."Field"`: in a page `this` is the page, so the record is only reached through `this.Rec`.
- Table, tableextension, `TableNo` `OnRun`, data item, xmlport: no page control with a source expression.
- Page extension and request page: API pages cannot be extended, and a request page is not a `SymbolKind.Page`, the only kind the rule registers.

Not pinned:

- The CodeFix for the "same path" rows. The fix reads control names only, never the receiver, so those forms cannot differ from `ControlNameUsedByNamedVariable`.

## Deliberate non-reports

- Obsolete pages and pages whose `PageType` is not `API`.
- API pages without a `SourceTable`.
- API pages without any field control bound to a table field (nothing to check against).

## Known issues

- The analyzer compares control names ordinally, because the API property names are exact, while the CodeFix compares them case-insensitively, because AL names are. A control named `ID` therefore reports, and no fix is offered (`NoFix/ControlNameInOtherCasing`): a second `id` would duplicate the control name.
- A control named `id` or `lastModifiedDateTime` inside an inactive `#if` branch does not exist in the syntax tree, so the page reports in that configuration. That is correct for the configuration; the fix is withheld (see CodeFix).

## SDK facts

- `SourceControlSymbol.RelatedFieldSymbol` is the field of the bound field access whatever its receiver; the compiler makes the distinction internally in `GetSourceRecordFieldAccess`, with the same test as `IsSourceRecordField`.
- A repeater needs a `SourceTable` (AL0429), so a page without one shows its fields in a `group`.

## Test notes

- The `this` fixtures are gated on runtime 14.0 (`SkipTestIfVersionIsTooLow`) in `HasDiagnostic`, `NoDiagnostic` and `HasFix`. No other gates are needed.
- Both missing fields report at the page name, so the `HasFixAll` fixtures split that name over two adjacent markers to match the diagnostic count.
- `FixIsOfferedPerDiagnostic` hands the diagnostics of a page to the provider one by one, because `TestCodeFix` passes them together and does not show which one the action was registered for.
- A `group` inside a `repeater` does not compile (AL0376), so the repeater without a direct field is pinned as an empty one (`HasFix/EmptyRepeater`).
- The fix's formatter indents `#region`/`#endregion` lines inside the inserted text, so the region fixtures indent them; `#if` and `#pragma` lines stay at column 0.

## CodeFix: MandatoryFieldMissingOnApiPageCodeFix

| Decision | Rationale |
|---|---|
| A mandatory control is inserted only when no control in `FlattenedControls` has its name (`SemanticFacts.IsSameName`) | A control with the name either exposes the field, in any spelling and also outside the repeater, or shows something else, such as a field of another record variable. A second control with the same name does not compile, and rewriting the existing one would change what the API returns |
| The fix is not offered when nothing can be inserted, instead of returning an unchanged document | The author has to rename or repoint the existing control, so a quick fix that does nothing would mislead |
| The analyzer passes the control name in the diagnostic properties (`ControlName`), and the action is registered only for the diagnostics whose control it inserts | A page can carry one diagnostic per mandatory field at the same span. Without the link, a page whose `id` name is taken offered on the `SystemId` diagnostic a fix that only adds `lastModifiedDateTime` |
| A control name that occurs in the page's disabled text (`(<name>;`, any casing, spacing or quoting) counts as taken | The inserted control would duplicate it once the preprocessor symbol is defined. The match is textual, so it also hits commented-out code in that branch; the only cost is that no fix is offered |
| Insert only when the page has exactly one repeater, appended after its last control | With zero or several repeaters the right target is ambiguous; not offering the fix is safer than guessing |
| Only the indentation and end-of-line of the first field are copied | The rest of its leading trivia, comments and directives, belongs to that field; copying it duplicated them. An empty repeater has no field to copy from: the new controls are indented one level deeper than its closing brace and use the document's line break, because elastic trivia left the closing brace on the last control's line |
| Directives between the last control and the next token stay before the inserted controls | They close a block around the last control (`#endif`, `#endregion`, `#pragma warning restore`); inserting before them would put the mandatory fields inside that block |
| New controls are written as `field(<control>; Rec.<Field>) { }`, existing controls keep the author's spelling | The canonical form for API pages |
