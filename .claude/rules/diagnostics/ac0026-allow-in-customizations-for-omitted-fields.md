---
paths:
  - "src/ALCops.ApplicationCop/**/AllowInCustomizationsForOmittedFields*"
  - "src/ALCops.ApplicationCop.Test/Rules/AllowInCustomizationsForOmittedFields/**"
---

# AC0026: AllowInCustomizationsForOmittedFields

## Purpose

Detects table/table extension fields that are not placed on any page and do not have `AllowInCustomizations` explicitly set. Fields omitted from pages should declare `AllowInCustomizations = Always` (or `Never`) so page customizers know whether the field is intentionally hidden.

Registers `RegisterCompilationStartAction` (table-to-page index) with an inner `RegisterSymbolAction` on `Table` and `TableExtension`; main type `AllowInCustomizationsForOmittedFields`.

## Design decisions

| Decision | Rationale |
|---|---|
| Version-gated on the `AddPageControlInPageCustomization` feature, no netstandard2.1 stub | `AllowInCustomizations` only exists on runtimes that have the feature; every TFM compiles the same code. |
| Two-level lazy index: a cheap table-to-pages/page-extensions map at CompilationStart, and per-table field resolution deferred to the symbol callback through a `ConcurrentDictionary<ITableTypeSymbol, Lazy<HashSet<IFieldSymbol>>>` | Calling `GetDeclaredApplicationObjectSymbols()` per table cost 8.6s on the Base App, and eagerly materializing `FlattenedControls` for all 2591 pages still cost 2.9s. Tables that exit early never pay for control materialization, and the remaining work runs in parallel across symbol callbacks. |
| Fields placed by a page extension (`AddedControlsFlattened`) count as placed | The extension's `Target` is the extended page whose `RelatedTable` identifies the source table. |
| API pages are not counted as placements | API pages do not use `AllowInCustomizations`. |
| Table-extension fields are flagged even without a page when the base table declares `LookupPageId` or `DrillDownPageId` | Those properties imply page usage. |
| Only pages whose `SourceTable` is the field's table, and extensions of those pages, count as placements | The question is whether the developer already decided on the field's visibility on the pages where a customization can add it, and those are the pages of its own table. A field shown through a record variable on a page of another table is still missing there. |
| Cross-checks page placement, unlike AppSourceCop AS0138 (`RuleUseAllowInCustomizationsProperty`) | AS0138 flags every field without `AllowInCustomizations`; AC0026 only flags fields that appear on no page. |

### Receiver-form verdicts

The receiver axis is the source expression of a page field control: it decides which table field counts as placed. The diagnostic itself is reported on the field declaration. AC0026 has no CodeFix.

| Form | Page | Page extension |
|---|---|---|
| `Rec."Field"` | ok, `FieldOnPage` | ok, `TableExtension` |
| Bare `"Field"` (implicit with) | ok, `FieldOnPageBareSelf` | ok, `FieldOnPageBareSelfInPageExtension` |
| `this.Rec."Field"` (runtime 14.0+) | ok, `FieldOnPageThisRecSelf` | n/a, does not compile (AL0847, see SDK facts) |
| Named record variable of the page's source table | ok, `FieldOnPageNamedVariable` | ok, `FieldOnPageNamedVariableInPageExtension` |
| Named record variable of another table, same field name | ok, does not place the source table's field, `OtherTableFieldOnPageNamedVariable` | same path, not pinned |
| Named record variable on a page sourced on another table | by design, does not place the field, `FieldOnOtherTablePageNamedVariable` | same path, not pinned |
| Namespaced, fully qualified | ok, `FieldOnPageNamespacedRecSelf` (`SourceTable`), `FieldOnPageNamespacedNamedVariable` (variable type), `FieldOmittedPageNamespaced` (reported) | same path, not pinned |

Request pages are not indexed, because a page customization extends a page, never a request page. A field shown only there is still reported when its table otherwise passes the page check (it has a page or page extension of its own, or it is the table-extension `LookupPageId`/`DrillDownPageId` case; the fixtures declare such a page). The report extension fixture gives the extended request page a `SourceTable`, so indexing request page extensions would fail it:

| Form | Request page | Request page control added by a report extension |
|---|---|---|
| `Rec."Field"` | by design, `FieldOnRequestPageRecSelf` | n/a, does not compile: the extension has no `Rec` of its own and the request page's is inaccessible (AL0161) |
| Named record variable | same path, not pinned | by design, `FieldOnRequestPageNamedVariableInReportExtension` |

`this."Field"` does not apply: in a page `this` is the page, not the record. Tables, table extensions, codeunit `OnRun`, data item triggers and xmlport elements have no page control.

## Deliberate non-reports

- Obsolete tables and extensions, and objects that already set `AllowInCustomizations` at table/tableextension level.
- Fields outside the user ID range, local or protected fields, FlowFilters, disabled or obsolete fields, and unsupported types (`Blob`, `Media`, `MediaSet`, `RecordId`, `TableFilter`).
- Fields of a table that is no page's `SourceTable`, even when a page of another table shows one through a record variable (`FieldOnOtherTablePageWithoutOwnPageNamedVariable`).
- Fields placed only by a `pagecustomization`: customizations are not indexed, because they are profile-specific and are exactly what the property governs, so such a field is still reported; not pinned by a fixture. Only pages and page extensions of the current app are considered. The exception is a table-extension field whose base table declares `LookupPageId` or `DrillDownPageId`.

## Known issues

- A parenthesized source expression, `field(MyControl; (Rec.MyField))`, does not place the field: the control's `RelatedFieldSymbol` is null because the bound expression is a parenthesized expression, not a field access, so the field is reported although the page shows it. Rare; not unwrapped yet.

## SDK facts

- `SourceControlSymbol.RelatedFieldSymbol` is the `FieldSymbol` of the bound source expression whenever that is a `BoundFieldAccess`, whatever its receiver (the same at 12.0). A method call or a computed expression gives null, so such a control does not place a field.
- In a page `this` binds to the page and `this.Rec` to its synthesized `Rec` global, so `this.Rec."Field"` is a `BoundFieldAccess` like `Rec."Field"`. In a page extension `this` binds to the target page while `Rec` is a global of the extension itself, so `Binder.ReportDiagnosticsIfNotInSameContainer` rejects `this.Rec` with AL0847 (the same at 14.0).
- A page customization cannot declare variables (`ERR_CannotHaveVariablesOnPageCustomization`), and a field control it adds must have a field access as its source expression (`PageCustomizationObjectMembers.ValidateControlFieldSource`).
- Page controls reference a field's `OriginalDefinition`, not the field instance seen through a table extension; compare on `field.OriginalDefinition as IFieldSymbol`.
- `ITableTypeSymbol` keys use default reference equality, which is stable within one compilation's symbol set.
- `FlattenedControls` and `AddedControlsFlattened` are SDK `Lazy<ImmutableArray>` properties and are safe to read concurrently.

## Test notes

- Table-extension, page-extension and report-extension fixtures are gated on 13.0 (same-module target); the fixtures with object-level `AllowInCustomizations` are gated on 16.0; the `this.Rec` fixture on 14.0.
