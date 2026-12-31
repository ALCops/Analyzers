---
paths:
  - "src/ALCops.ApplicationCop/**/TableFieldToolTip*"
  - "src/ALCops.ApplicationCop.Test/Rules/TableFieldToolTipShouldBeDefined/**"
  - "src/ALCops.ApplicationCop.Test/Rules/DuplicateToolTipBetweenPageAndTable/**"
---

# AC0028 / AC0029: TableFieldToolTip

## Purpose

- **AC0028** (`TableFieldToolTipShouldBeDefined`): a page field control has a `ToolTip` while the table field it shows has none. The text belongs on the table field, where every page inherits it.
- **AC0029** (`DuplicateToolTipBetweenPageAndTable`): the control repeats the exact `ToolTip` of its table field, so the copy on the control can go.

Registers `RegisterSymbolAction` on `Page` and `PageExtension`; main type `TableFieldToolTip` serves both rules.

**References:** [Add tooltips to table and page fields](https://learn.microsoft.com/dynamics365/business-central/dev-itpro/developer/devenv-adding-tooltips)

## Design decisions

| Decision | Rationale |
|---|---|
| One analyzer for both IDs | Both compare the same control with the same table field; for one control at most one of them applies. |
| The table field comes from `IControlSymbol.RelatedFieldSymbol`, not from the control name or the page's `SourceTable` | It is the field the source expression binds to, so the receiver form does not matter and a same-named field of the source table is never mistaken for it. |
| Reported on the `ToolTip` property of the control | That is the text to move or remove. |
| Runtime 13.0 or later (`SupportedVersions`) | Table fields have no `ToolTip` property before that. |
| Page extensions are registered next to pages | An extension adds its own field controls (`AddedControlsFlattened`) with their own ToolTips. |

### Receiver-form verdicts

The receiver axis is the source expression of a page field control: it decides which table field the ToolTip is compared with. Both rules share one resolution, so both test folders hold the same fixtures: each reported form exists in `HasDiagnostic/` and `NoDiagnostic/`, each request page form in `NoDiagnostic/` only. In the `OtherTable` and `NamespacedNamedVariable` fixtures the source table has a field of the same name with the opposite ToolTip state, so resolving through `SourceTable` fails the test. There is no CodeFix.

| Form | Page | Page extension | Request page |
|---|---|---|---|
| `Rec."Field"` | ok, `PageWithToolTip` | ok, `PageExtensionWithToolTip` | not covered (known limitation), `RecSelfInRequestPage` |
| Bare `"Field"` (implicit with) | ok, `BareSelf` | ok, `BareSelfInPageExtension` | not covered, `BareSelfInRequestPage` |
| `this.Rec."Field"` | ok, `ThisSelf` | n/a, does not compile (AL0847) | not covered, not pinned |
| Named record variable of the source table | ok, `NamedVariable` | ok, `NamedVariableInPageExtension` | not covered, `NamedVariableInRequestPage`; report extension: `NamedVariableInRequestPageExtension` |
| Named record variable of another table | ok, `NamedVariableOtherTable` | ok, `NamedVariableOtherTableInPageExtension` | not covered, not pinned |
| Named record variable, no `SourceTable` | ok, `NamedVariableWithoutSourceTable` | same path, not pinned | not covered, not pinned |
| Report data item | n/a | n/a | not covered, `DataItemInRequestPage` |
| Namespaced, fully qualified | ok, `NamespacedRecSelf` (`SourceTable`), `NamespacedNamedVariable` (`SourceTable` and variable type) | same path, not pinned | not covered, not pinned |

Tables, table extensions, codeunit `OnRun`, data item triggers and xmlport elements have no control with a source expression.

## Deliberate non-reports

- Obsolete pages and page extensions.
- AC0028 stays silent when the table field comes from a symbol package (`IsSourceSymbol`): the developer cannot add a ToolTip there. AC0029 still applies, because the change is on the page.
- Controls whose source expression is not a field access (a variable, a method call, a computed expression) have no table field to compare with.
- AC0029 compares the text only, case-sensitively and in full; a different text counts as an override. `Locked`, `Comment` and `MaxLength` are not compared (Known issues).

## Known issues

- Request pages and request page extensions are not covered: only `Page` and `PageExtension` are registered, and no reason for leaving request pages out is recorded (Microsoft's AA0218 does register request pages, but it only reports a control when neither the control nor its table field has a ToolTip; it reports neither a ToolTip that belongs on the table field nor a duplicate, so it closes neither gap). The `NoDiagnostic` request page fixtures pin the current behaviour, not a decision; covering request page extensions also needs a Common change (see SDK facts).
- AC0029 compares the ToolTip text only: a page ToolTip whose `Locked`, `Comment` or `MaxLength` differs from the table field's still counts as a duplicate, although removing it changes translation behaviour.
- Read in the source, not yet pinned by fixtures: a ToolTip overridden with `modify` in a tableextension is not considered (AC0029 may call a page ToolTip a duplicate of a base text the extension replaced; AC0028 may report a field whose only ToolTip comes from `modify`); obsolescence is checked on the page or page extension only, not on the field or the control; `ToolTipML` on a table field is not recognised as a ToolTip.
- Fields shown through a record variable are reported like `Rec` fields, also on a page without a `SourceTable`. Microsoft documents the inheritance for controls that reference a table field, without naming the receiver, and AA0218 accepts the table field's ToolTip for any receiver; whether the client shows it for a record variable has not been verified.
- Controls changed with `modify` in a page extension are not checked: `AddedControlsFlattened` holds added controls only.

## SDK facts

- `SourceControlSymbol.RelatedFieldSymbol` is the `FieldSymbol` of the bound source expression whenever that is a `BoundFieldAccess`, whatever its receiver, and null otherwise (the same at 12.0).
- Microsoft's code action that moves a ToolTip to the table field (`ToolTipsToTableFieldCodeFixProvider`) is offered only when the source expression is spelled `Rec."Field"`, so the other forms need a manual edit.
- `IRequestPageExtensionTypeSymbol` is not an `IPageExtensionBaseTypeSymbol`, so `GetFlattenedControls()` returns null for it; registering the kind alone would not cover request page extensions.

## Test notes

- Every test method requires SDK 14.0, which also covers the 13.0 gate for same-module extension targets and the 14.0 gate for `this`.
