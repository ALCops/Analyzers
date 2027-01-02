---
paths:
  - "src/ALCops.LinterCop/**/ApiPageCanonicalFieldNameGuide*"
  - "src/ALCops.LinterCop.Test/Rules/ApiPageCanonicalFieldNameGuide/**"
---

# LC0063: ApiPageCanonicalFieldNameGuide

## Purpose

Detects API page field names that do not follow the canonical naming convention (e.g. `no` instead of `number` for a `"No."` source field).

Registers `SymbolAction` on `SymbolKind.Page`; main type `ApiPageCanonicalFieldNameGuide`.

## Design decisions

| Decision | Rationale |
|---|---|
| The table field comes from `IControlSymbol.RelatedFieldSymbol`, and the source expression is reported only when the bound `IFieldAccess.Instance` is the synthesized `Rec` global | The canonical names describe the entity the page exposes, which is the `SourceTable` record. Binding the expression treats `Rec."No."`, `this.Rec."No."` and a bare `"No."` alike, because all three bind to that global. It is the same test the compiler applies internally (`SourceControlSymbol.GetSourceRecordFieldAccess`), and it lives in Common's `IControlSymbol.IsSourceRecordField`, shared with PC0026. |
| The receiver is identified by `IsSynthesized` and the name `Rec` together | `xRec` is synthesized too, so `IsSynthesized` alone is not enough. |
| For a `No.` field only the `No` word segment of the control name becomes `Number`, and a name without one is not reported. A segment starts at the start of the name, after a non-letter, after a lowercase letter (`itemNo`, `itemNO`, `itemno`) or, as `No`, after an acronym (`customerVATNo`), and no lowercase letter follows it | A plain substring replacement turned `noteNo` into `numberteNumber`, reported `normal` and `annotation`, and suggested `customerNO` for `customerNO`, which is no report. |
| Table field names are compared with `SemanticFacts.NameEqualityComparer` / `NameEqualityComparison` | AL names are case-insensitive, so a field declared `name` is `Name`. The canonical name itself is compared case-sensitively: its spelling is what the rule asks for. |
| Only `SymbolKind.Page` is registered, no pageextension | API pages cannot be extended. |

### Receiver-form verdicts

Fixtures are in `HasDiagnostic/` unless stated otherwise. `FieldWithNo*` fixtures in `NoDiagnostic/` with the same name use the canonical field name.

| Form | Verdict | Fixture |
|---|---|---|
| `Rec."No."` | ok | `FieldWithNo`, `MappedFieldsRecSelf` |
| Bare `"No."` (implicit with) | fixed | `FieldWithNoBareSelf`, `MappedFieldsBareSelf` |
| `this.Rec."No."` | fixed | `FieldWithNoThisRecSelf` |
| `this."No."` | n/a: `this` is the page, not the record | |
| Named record variable of another table | by design, not reported | `NoDiagnostic/FieldWithNoNamedVariable` |
| Named record variable of the source table | by design, not reported | `NoDiagnostic/FieldWithNoNamedVariableOfSourceTable` |
| `this.OtherRec."No."` | by design, not reported | `NoDiagnostic/FieldWithNoThisNamedVariable` |
| `xRec."No."` | by design, not reported | `NoDiagnostic/FieldWithNoXRec` |
| Namespaced, fully qualified `SourceTable`, `Rec` | ok | `FieldWithNoNamespacedRecSelf` |
| Namespaced, fully qualified `SourceTable`, bare | fixed | `FieldWithNoNamespacedBareSelf` |
| Namespaced, fully qualified named variable | by design, not reported | `NoDiagnostic/FieldWithNoNamespacedNamedVariable` |
| Table, tableextension, `TableNo` OnRun, data item, xmlport, pageextension, request page | n/a: the rule reads field controls of API pages only | |

## Deliberate non-reports

- Obsolete page symbols (standard ALCops convention).
- Fields whose source is a record variable other than the page's `Rec`, also when that variable is of the source table: the value does not come from the entity the page exposes, so a name such as `id` or `number` could be wrong for it.
- Fields whose source expression is not a plain field access (a method call, a calculation, a variable): `RelatedFieldSymbol` is null.

## Known issues

- `NO` directly after an acronym (`VATNO`) is not reported: nothing shows where the acronym ends.
- A name that ends in `no` by itself (`casino` for `"Casino No."`) is read as the segment, like `documentno`.
- The obsolete guard covers the page; an obsolete field control inside a live page is still reported.

## SDK facts

- `IsSourceRecordField` returns false for a control whose syntax tree belongs to another compilation (project reference), because binding it would throw; the rule only passes controls of the page it analyzes.
- `SourceControlSymbol.RelatedFieldSymbol` is the field of the bound field access whatever the receiver, so it is also set for a named record variable and for `xRec`; the receiver needs its own check.
- `SemanticModel.GetOperation` on `PageFieldSyntax.Expression` returns the bound source expression, also at the 12.0 floor (`SyntaxTreeSemanticModel.GetMemberModel` has a `PageField` case).

## Test notes

- The `this` fixtures are gated on runtime 14.0 in both `HasDiagnostic` and `NoDiagnostic`. No other gates are needed.
