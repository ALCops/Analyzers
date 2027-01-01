---
paths:
  - "src/ALCops.PlatformCop/**/DuplicateODataEntityName*"
  - "src/ALCops.PlatformCop.Test/Rules/DuplicateODataEntityName/**"
---

# PC0033: DuplicateODataEntityName

## Purpose

Detects page controls that produce duplicate OData EntityNames after the EDMX name transformation. For example, `"PTE No."` and `"PTE No"` both transform to `PTE_No`, causing a runtime error when users use "Edit in Excel" or any OData integration. The AL compiler has similar checks (AL0757/AL0758/AL0678) but they use a different name mangling (`MangleUnquotedIdentifierName()` which maps `.` → `a46`), NOT the OData/EDMX transformation, so those checks don't catch OData-specific collisions.

Registers `RegisterSymbolAction` on `Page` and `PageExtension`; main type `DuplicateODataEntityName`.

**References:**
- [GitHub Discussion #119](https://github.com/ALCops/Analyzers/discussions/119)
- [MS Docs: EDMX Metadata](https://learn.microsoft.com/en-us/dynamics365/business-central/dev-itpro/webservices/return-obtain-service-metadata-edmx-document)
- [MS Docs: Edit in Excel](https://learn.microsoft.com/en-us/dynamics365/business-central/across-work-with-excel)

## Design decisions

| Decision | Rationale |
|---|---|
| PlatformCop | Platform runtime behaviour (OData/EDMX transformation, Edit in Excel) |
| Severity Warning | Causes runtime errors in OData integrations and Edit in Excel |
| Page types Card, Document, List, ListPart, ListPlus, Worksheet only | These support Edit in Excel / OData; API pages have their own naming rules (AL0528) and RoleCenter, ConfirmationDialog, NavigatePage etc. do not expose OData |
| PageExtensions are analyzed against the base page and all sibling extensions, but diagnostics are reported only on extension-added controls | Extension fields participate in OData, yet the developer can only fix their own code |
| Primary-key fields join the uniqueness check | EDMX docs: PK fields are auto-added as OData properties |
| A key field counts as present only when a control shows it from the page's own source record, under any control name (Common's `IControlSymbol.IsSourceRecordField`) | `RelatedFieldSymbol` is also set for a field of another record variable or of `xRec`, and those do not expose the key of the page's entity |
| For a base page or sibling extension in a project-referenced app, the bound `RelatedFieldSymbol` names the field and the receiver is read from the syntax nodes | The field is bound, but the syntax belongs to another compilation, so the receiver cannot be bound here. A bare global variable has no related field and does not count |
| For a control from an `.app` package the field name is parsed from the source expression text (`Rec."Field"`, `this.Rec."Field"` or a bare name, with quotes and whitespace allowed around the parts, and comments and directive lines around the whole) | The text is all the package has (see SDK facts). Treating every such key field as absent reports extension controls whose name only resembles a key field the base page already shows |
| Case-insensitive comparison of OData names | OData property names are case-insensitive per the OData spec |
| Name transformation delegated via reflection to the SDK's `NameTransformations.MangleIntoValidXmlIdentifier` (`ODataNameHelper` in ALCops.Common) rather than reimplemented | The transformation has many edge cases (underscore dedup, trailing trim, Subform→Line, `XmlConvert` encoding); the SDK method is what the platform runs |
| When the SDK method is unavailable the analyzer exits early with no diagnostics | Older SDKs lack the method; silent degradation instead of errors |
| No CodeFix | Auto-renaming controls is complex and could break existing integrations |

### Receiver-form verdicts

The receiver axis is the source expression of a field control: it decides whether a primary-key field is on the page. "ok" and "fixed" both mean that the form is handled and that the named fixtures pin it; "fixed" marks the forms that needed a dedicated check. `HD` is `HasDiagnostic/`, `ND` is `NoDiagnostic/`. In the "key shown" fixtures the key field is on the page through that form, so nothing is reported; in the "collision" fixtures the page does not show the key field and the control with the same OData name is reported.

Same module:

| Form | Context | Verdict | Key shown | Collision |
|---|---|---|---|---|
| `Rec."Field"` | page | ok | ND `PrimaryKeyFieldOnPage` | HD `PrimaryKeyCollision` |
| Bare `"Field"` | page | ok | ND `PrimaryKeyFieldOnPageBareSelf` | HD `PrimaryKeyCollisionBareSelf` |
| `this.Rec."Field"` (runtime 14.0+) | page | ok | ND `PrimaryKeyFieldOnPageThisRecSelf` | HD `PrimaryKeyCollisionThisRecSelf` |
| Named variable of the source table | page | fixed, does not show the key | ND `PrimaryKeyFieldOnPageNextToNamedVariable` (next to `Rec`) | HD `PrimaryKeyCollisionNamedVariable` |
| `this.OtherRec."Field"` (runtime 14.0+) | page | fixed, does not show the key | n/a | HD `PrimaryKeyCollisionThisNamedVariable` |
| `xRec."Field"` | page | fixed, does not show the key | n/a | HD `PrimaryKeyCollisionXRec` |
| Named variable of another table | page | ok, does not show the key | n/a | HD `PrimaryKeyCollisionNamedVariableOfOtherTable` |
| Global variable named like the key field (`implicitwith` disabled) | page | ok, does not show the key | n/a | HD `PrimaryKeyCollisionGlobalVariableNamedLikeField` |
| `Rec."Field"`, table without a `keys` section | page | ok | ND `PrimaryKeyFieldOnPageImplicitPrimaryKey` | HD `PrimaryKeyCollisionImplicitPrimaryKey` |
| `Rec."Field"`, namespaced `SourceTable` | page | ok | ND `PrimaryKeyFieldOnPageNamespacedRecSelf` | HD `PrimaryKeyCollisionNamespacedRecSelf` |
| Bare `"Field"`, namespaced `SourceTable` | page | ok | ND `PrimaryKeyFieldOnPageNamespacedBareSelf` | HD `PrimaryKeyCollisionNamespacedBareSelf` |
| Named variable, fully qualified type | page | fixed, does not show the key | n/a | HD `PrimaryKeyCollisionNamespacedNamedVariable` |
| `Rec."Field"` | pageextension | ok | ND `PageExtensionPrimaryKeyFieldRecSelf` | HD `PageExtensionPrimaryKeyCollisionRecSelf` |
| Bare `"Field"` | pageextension | ok | ND `PageExtensionPrimaryKeyFieldBareSelf` | HD `PageExtensionPrimaryKeyCollisionBareSelf` |
| Named variable | pageextension | fixed, does not show the key | n/a | HD `PageExtensionPrimaryKeyCollisionNamedVariable` |
| `Rec."Field"` on the base page | pageextension | ok | ND `PageExtensionPrimaryKeyOnBasePageRecSelf`, `PageExtensionPrimaryKeyOnBasePageNamespaced` | n/a |
| Bare `"Field"` on the base page | pageextension | ok | ND `PageExtensionPrimaryKeyOnBasePageBareSelf` | n/a |
| `this.Rec."Field"` on the base page (runtime 14.0+) | pageextension | ok | ND `PageExtensionPrimaryKeyOnBasePageThisRecSelf` | n/a |
| Named variable on the base page | pageextension | fixed, does not show the key | n/a | HD `PageExtensionPrimaryKeyOnBasePageNamedVariable` |
| `Rec."Field"` on a sibling extension | pageextension | ok | ND `PageExtensionPrimaryKeyOnSiblingRecSelf` | n/a |
| Bare `"Field"` on a sibling extension | pageextension | ok | ND `PageExtensionPrimaryKeyOnSiblingBareSelf` | n/a |
| Named variable on a sibling extension | pageextension | fixed, does not show the key | n/a | HD `PageExtensionPrimaryKeyOnSiblingNamedVariable` |

Base page in another app, each fixture run against a project reference and against packaged symbols unless the row names one:

| Form on the base page | Verdict | Fixture |
|---|---|---|
| `Rec."Field"` | fixed | ND `ReferencedPagePrimaryKeyRecSelf` |
| `Rec.Field` | fixed | ND `ReferencedPagePrimaryKeyUnquotedRecSelf` |
| Bare `"Field"` | fixed | ND `ReferencedPagePrimaryKeyBareSelf` |
| Bare `Field` | ok | ND `ReferencedPagePrimaryKeyUnquotedBareSelf` |
| `this.Rec."Field"` (runtime 14.0+) | fixed | ND `ReferencedPagePrimaryKeyThisRecSelf` |
| `Rec."Field"` on a sibling extension in that app | fixed | ND `ReferencedPagePrimaryKeyOnSiblingRecSelf` |
| Named variable | fixed, does not show the key | HD `ReferencedPagePrimaryKeyNamedVariable` |
| `xRec."Field"` | fixed, does not show the key | HD `ReferencedPagePrimaryKeyXRec` |
| Named variable on a sibling extension in that app | fixed, does not show the key | HD `ReferencedPagePrimaryKeyOnSiblingNamedVariable` |
| Quotes, spaces or a line break around the receiver (`"Rec"."Field"`, `Rec . "Field"`) | ok | ND `ReferencedPagePrimaryKeyQuotedRecSelf`, `ReferencedPagePrimaryKeySpacedRecSelf`, `ReferencedPagePrimaryKeyLineBreakRecSelf` |
| The same around `this.Rec` (runtime 14.0+) | ok | ND `ReferencedPagePrimaryKeySpacedThisRecSelf` |
| The same around a named variable | ok, does not show the key | HD `ReferencedPagePrimaryKeySpacedNamedVariable` |
| Comments or directive lines around the expression | ok | ND `ReferencedPagePrimaryKeyLeadingCommentRecSelf`, `ReferencedPagePrimaryKeyTrailingCommentRecSelf`, `ReferencedPagePrimaryKeyLeadingDirectiveRecSelf` |
| Comments around and inside a named variable expression | ok, does not show the key | HD `ReferencedPagePrimaryKeyCommentNamedVariable` |
| Key field not on the page | ok | HD `ReferencedPageWithoutPrimaryKeyField` |
| Global variable named like the key field (`implicitwith` disabled), project reference | ok, does not show the key | HD `ReferencedPagePrimaryKeyNamedLikeGlobalVariable` |
| Global variable named like the key field (`implicitwith` disabled), packaged symbols | known limitation, not reported | ND `ReferencedPagePrimaryKeyNamedLikeGlobalVariable` |

n/a:

- `this.Rec` in a pageextension does not compile (AL0847), and `this."Field"` on a page is not a record field.
- Request page: its controls are not published as OData, and it is not a `SymbolKind.Page`.
- Table, tableextension, `TableNo` `OnRun`, data item, xmlport: no page control with a source expression.

Not pinned:

- A namespaced base page in another app. Neither path reads the namespace.

## Deliberate non-reports

- Non-Field controls (Group, Area, Part): only Field controls produce OData properties.
- API pages and page types that do not expose OData.
- Query objects: they already restrict special characters.
- Table fields with `AllowInCustomizations = Always`: deferred, not part of the check.
- Obsolete symbols (standard ALCops convention).
- Base-page controls when analyzing a PageExtension: only extension-added controls are reported.

## Known issues

- On SDKs without `MangleIntoValidXmlIdentifier` the rule produces nothing at all.
- The obsolete guard covers the page or page extension; an obsolete field control inside a live one is still reported.
- Collisions caused by space→underscore are also caught by the compiler's AL0757 (MetadataName maps spaces the same way); the redundant warning is acceptable.

- For a base page or sibling extension from an `.app` package, a bare source expression that names a global variable instead of a field (possible with `implicitwith` disabled) reads as the key field, so a collision with that key field is not reported.
- For a base page from an `.app` package, a source expression with a comment or directive between its parts (`Rec. /* key */ "No."`), or with an inactive `#if` branch around it, is not recognised, so its key field counts as absent. `SyntaxFactory.ParseExpression` is internal at the SDK 12 floor, and the spelling is rare.

## SDK facts

- `ReferenceControlSymbol.RelatedFieldSymbol` (a control from an `.app` package) compares the serialized source expression text with the field names, and the converter writes that text with `Expression.ToFullString()`, so it includes the comments and directives in the leading and trailing trivia. It is therefore null for `Rec."No."`, `Rec.Code` and even a quoted bare `"No."`; only an unquoted bare name resolves. The text is available as the `ValueText` of the member property named `SourceExpression`, which has no `PropertyKind` (same from the SDK 12 floor to SDK 30).

- `Microsoft.Dynamics.Nav.AL.Common.NameTransformations.MangleIntoValidXmlIdentifier` is the OData/EDMX transform: space, `.`, `()`, `/`, `-`, `:`, `@`, `\` and `"` become `_`, consecutive underscores are deduplicated, trailing underscores trimmed, `%` becomes `Percent`, a `Subform` suffix becomes `Line`, and remaining characters go through `XmlConvert.EncodeName` (`'` → `_x0027_`).
- The compiler's `MangleUnquotedIdentifierName()` (behind AL0757/AL0758) maps `.` → `a46`, `(` → `a40`, `/` → `a47`, so `"PTE No."` and `"PTE No"` have distinct MetadataNames but the same OData name.

## Test notes

- Same-module page extension targets are gated on 13.0 and `this` fixtures on 14.0 (`SkipTestIfVersionIsTooLow`). The page extension in the dependency app has the 13.0 gate as well, because its target is in that same app.
- The `ReferencedPage*` fixtures take their base page from `DependencyProject/` and run twice: as a workspace project (source symbols of another compilation) and as packaged symbols, where the test writes and reads back the symbol reference and serves it through its own `ISymbolReferenceLoader` (`PackagedDependency` in the test project). RoslynTestKit has no option for the second form.
- Fixtures must not rely on names that differ only by space versus underscore (`"PTE No"` vs `PTE_No`): AL0757 makes them a compile error before this rule runs.
