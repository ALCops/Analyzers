---
paths:
  - "src/ALCops.PlatformCop/**/UseValidateForFieldAssignment*"
  - "src/ALCops.PlatformCop.Test/Rules/UseValidateForFieldAssignment/**"
---

# PC0037: UseValidateForFieldAssignment

## Purpose

Detects direct field assignments on non-temporary record variables and recommends using `Validate()` instead. Direct assignment bypasses OnValidate triggers and event subscribers, silently breaking business logic in an extensible platform.

Registers `RegisterOperationAction` on `AssignmentStatement`, which also covers compound assignments (see SDK facts); main type `UseValidateForFieldAssignment`.

**References:**
- [Discussion #259](https://github.com/ALCops/Analyzers/discussions/259)
- [Issue #422](https://github.com/ALCops/Analyzers/issues/422) (`TableType = Temporary` and the `temporary` keyword)

## Design decisions

| Decision | Rationale |
|---|---|
| All fields flagged, including primary-key and system fields | Community consensus: no exceptions, use a pragma for justified cases |
| `temporary` record variables of persisted (`TableType = Normal`) tables are excluded | A real table used as a scratch buffer may carry OnValidate side effects the caller never signed up for ([Discussion #259](https://github.com/ALCops/Analyzers/discussions/259)) |
| `TableType = Temporary` tables stay in scope with or without the `temporary` keyword | Whoever wrote OnValidate on an inherently temporary table meant it to run (BaseApp w1-28: 22 of 211 such tables have triggers, ~30 of those 75 triggers have external effects), and MS applies the keyword inconsistently (0-37% by table vintage), so keying on it would be a loophole ([#422](https://github.com/ALCops/Analyzers/issues/422)); consistent with PC0027 exempting these tables |
| Include-list `{Normal, Temporary}` on `BaseTable.TableType`; externally-backed types (CRM, CDS, ExternalSQL, Exchange, MicrosoftGraph) and an unresolved base table are skipped | Their OnValidate runs only for AL-side changes, so suggesting `Validate()` falsely implies it validates external input ([#369](https://github.com/ALCops/Analyzers/issues/369)); an include-list also auto-excludes future external table types, and silence on unresolved tables avoids false positives |
| A bare write in a table or tableextension (`"Field" := Value`, `+=`, `"Field"[1] := 'A'`) is not reported | It skips the same triggers as `Rec."Field"`, but it is the usual spelling in table code and reporting it changes the volume of the rule substantially (see Known issues) |
| An index write (`Rec.Description[1] := 'A'`) is reported like a whole-field write | It changes the value of the field and runs no `OnValidate` either; PC0012 and DC0002 treat it the same way. A bare field in a table or tableextension is the exception, like its whole-field write |
| Assignment of a field to the current record (`Rec`/`this`/bare field) inside that field's own `OnValidate`/`OnBeforeValidate`/`OnAfterValidate` is suppressed; cross-field cascades, `xRec` and other same-table variables still fire | Default values and value transformation there are by design and `Validate()` would recurse ([#357](https://github.com/ALCops/Analyzers/issues/357)); other fields and other records still have subscribers that must run |
| The current record is `this` or a synthesized variable named `Rec`; a user-declared variable named `Rec` is another record | Only `IsSynthesized` separates the compiler's `Rec` from a local that shadows it |
| A page control owns the trigger's field only when it shows a field of the page's own record (Common's `GetSourceRecordFieldName`), also when the base page comes from another app | `RelatedFieldSymbol` is also set for a control over a record variable, and a same-named `Rec` field assigned there is a cascade. A control of a referenced app cannot be bound: a project reference still has the syntax of its source expression, an `.app` package only the text, where `RelatedFieldSymbol` is null for `Rec."Field"` and for a quoted name |
| Assignments after `Init()` are not excluded | The Init+assign+Insert pattern should still use `Validate` where possible |
| No `ChangeCompany` handling | Use a pragma for legacy ChangeCompany+write patterns |

### Receiver-form verdicts

"Ok" and "fixed" both mean that the analyzer (or the code fix) handles the form and the named fixture pins it. Fixtures are in `HasDiagnostic/` unless a folder is given; the code fix column names `HasFix/` cases.

| Form and context | Verdict | Fixture | Code fix | Fix fixture |
|---|---|---|---|---|
| Named variable | ok | `SimpleAssignment` | ok | `SimpleAssignment` |
| Namespaced, fully qualified variable | ok | `FieldAssignmentNamespacedNamedVariable` | ok | `NamespacedNamedVariable` |
| Element of a record array | ok | `FieldAssignmentArrayElement` | ok | `ArrayElement` |
| Bare field in a `with` statement | ok | `FieldAssignmentWithStatement` | fixed | `WithStatement`, `NestedWithStatement` |
| Bare field where a bare `Validate` binds elsewhere: `with` over another record, a local, parameter, global variable or procedure named `Validate` | ok | the `NoFix/` fixtures also assert the report | by design none | `NoFix/ForeignWithStatement`, `NoFix/ForeignNestedWithStatement`, `NoFix/LocalVariableNamedValidate`, `NoFix/ParameterNamedValidate`, `NoFix/GlobalVariableNamedValidate`, `NoFix/PageProcedureNamedValidate` |
| `Rec` in a table | ok | `FieldAssignmentRecSelf` | ok | `RecSelf` |
| Bare self in a table, also with `TableType = Temporary` | known limitation: silent, see Known issues | `NoDiagnostic/FieldAssignmentBareSelf`, `NoDiagnostic/InherentlyTemporaryTableBareSelf` | n/a, no diagnostic | |
| `this` in a table | ok | `ThisFieldAssignment` | ok | `ThisSelf` |
| `Rec` in a tableextension, base and extension field | ok | `FieldAssignmentRecSelfInTableExtension` | ok | `RecSelfInTableExtension` |
| Bare self in a tableextension, base and extension field | known limitation: silent | `NoDiagnostic/FieldAssignmentBareSelfInTableExtension` | n/a, no diagnostic | |
| `this` in a tableextension, base field | ok | `FieldAssignmentThisSelfInTableExtension` | ok | `ThisSelfInTableExtension` |
| `this` in a tableextension, extension field | n/a (AL0847) | | | |
| Other field in a validate trigger, `Rec` and `this` | ok | `OnValidateDifferentFieldOnRec`, `OnValidateDifferentFieldThisSelf` | see Not pinned | |
| Other field in a validate trigger, bare self: table field, `modify` and added field of a tableextension | known limitation: silent | `NoDiagnostic/OnValidateDifferentFieldBareSelf`, `NoDiagnostic/OnAfterValidateDifferentFieldBareSelfInTableExtension`, `NoDiagnostic/OnValidateAddedFieldDifferentFieldBareSelfInTableExtension` | n/a, no diagnostic | |
| Own field in its validate trigger through `xRec`, another variable or a `with` statement | ok | `OnValidateXRecSameField`, `OnValidateOtherRecordSameField`, `OnValidateWithStatementSameField` | see Not pinned | |
| Own field in its validate trigger through a local variable named `Rec` | fixed | `OnValidateLocalVariableNamedRec` | see Not pinned | |
| `Rec` field in the trigger of a page control over a same-named field of a record variable | fixed | `PageNamedVariableControlOnValidateRecSameField` | see Not pinned | |
| `Rec` in a `TableNo` codeunit `OnRun` | ok | `FieldAssignmentOnRunRec` | ok | `OnRunRec` |
| Bare self in a `TableNo` codeunit `OnRun` | ok | `FieldAssignmentOnRunBareSelf` | fixed | `OnRunBareSelf` |
| `Rec`, `this.Rec` on a page | ok | `FieldAssignmentPageRec`, `FieldAssignmentPageThisRec` | ok | `PageRec`, `PageThisRec` |
| Bare self on a page | ok | `FieldAssignmentPageBareSelf` | fixed | `PageBareSelf` |
| `Rec` on a pageextension | ok | `FieldAssignmentPageExtensionRec` | see Not pinned | |
| Bare self on a pageextension | ok | `FieldAssignmentPageExtensionBareSelf` | fixed | `PageExtensionBareSelf` |
| `this.Rec` on a pageextension | n/a (AL0847) | | | |
| `Rec`, `this.Rec` on a report request page | ok | `FieldAssignmentRequestPageRec`, `FieldAssignmentRequestPageThisRec` | see Not pinned | |
| Bare self on a report request page | ok | `FieldAssignmentRequestPageBareSelf` | fixed | `RequestPageBareSelf` |
| `Rec` on an xmlport request page | ok | `FieldAssignmentXmlPortRequestPageRec` | see Not pinned | |
| Reportextension request page, `Rec` and bare field | n/a (AL0161, AL0118) | | | |
| Report data item, named | ok | `FieldAssignmentReportDataItemNamed` | ok | `ReportDataItemNamed` |
| Report data item, bare self | ok | `FieldAssignmentReportDataItemBareSelf` | fixed | `ReportDataItemBareSelf` |
| Data item modified by a reportextension, named and bare | ok | `FieldAssignmentReportExtensionDataItemNamed`, `FieldAssignmentReportExtensionDataItemBareSelf` | see Not pinned | |
| Xmlport table element, named | ok | `FieldAssignmentXmlPortElementNamed` | ok | `XmlPortElementNamed` |
| Xmlport table element, bare self | n/a (AL0118) | | | |
| Query | n/a, a query column cannot be assigned | | | |
| Compound assignment: named variable, `Rec`, `this`, `OnRun` `Rec`, page `Rec` and bare self | ok | `CompoundAssignment`, `CompoundAssignmentRecSelf`, `CompoundAssignmentThisSelf`, `CompoundAssignmentOnRunRec`, `CompoundAssignmentPageRec`, `CompoundAssignmentPageBareSelf` | by design none | `NoFix/CompoundAssignmentNamedVariable`, `NoFix/CompoundAssignmentPageBareSelf` |
| Compound assignment, bare self in a table | known limitation: silent | `NoDiagnostic/CompoundAssignmentBareSelf` | n/a, no diagnostic | |
| Index write: named variable, `Rec` and `this` in a table | fixed | `TextIndexAssignmentNamedVariable`, `TextIndexAssignmentRecSelf`, `TextIndexAssignmentThisSelf` | by design none | `NoFix/TextIndexAssignmentNamedVariable` |
| Index write, `Rec` and bare self: page, `TableNo` `OnRun` | fixed | `TextIndexAssignmentPageRec`, `TextIndexAssignmentPageBareSelf`, `TextIndexAssignmentOnRunRec`, `TextIndexAssignmentOnRunBareSelf` | by design none | `NoFix/TextIndexAssignmentPageBareSelf` |
| Index write: report data item named and bare, xmlport element named | fixed | `TextIndexAssignmentReportDataItemNamed`, `TextIndexAssignmentReportDataItemBareSelf`, `TextIndexAssignmentXmlPortElementNamed` | by design none | see Not pinned |
| Index write, bare self in a table, a field trigger and a tableextension | known limitation: silent | `NoDiagnostic/TextIndexAssignmentBareSelf`, `NoDiagnostic/OnValidateDifferentFieldTextIndexBareSelf`, `NoDiagnostic/TextIndexAssignmentBareSelfInTableExtension` | n/a, no diagnostic | |
| `Rec` with `SourceTableTemporary`, on a pageextension of such a page and on a request page | known limitation: reported, see Known issues | `PageExtensionSourceTableTemporaryRec`, `RequestPageSourceTableTemporaryRec` | n/a | |
| `for` and `foreach` loop variable, `var` argument | known limitation: silent, see Known issues | `NoDiagnostic/ForLoopVariable`, `NoDiagnostic/ForeachLoopVariable`, `NoDiagnostic/VarArgumentWrite` | n/a | |
| `Rec` and bare field in a `modify` trigger on a control of a referenced app's page that shows another record variable | fixed for a project reference, ok for an `.app` package | `ReferencedPageControlNamedVariable` | see Not pinned | |
| `Rec` in the trigger of a control added next to an obsolete control | ok, the anchor is not its parent | `PageExtensionControlAddedAfterObsoleteControl` | see Not pinned | |
| Named variable, `Rec` and bare self where the table declares a `Validate` procedure; `Rec` where a table extension does | ok | the `NoFix/` fixtures also assert the report | by design none | `NoFix/TableProcedureNamedValidateNamedVariable`, `NoFix/TableProcedureNamedValidateRec`, `NoFix/TableProcedureNamedValidateBareSelf`, `NoFix/TableExtensionProcedureNamedValidate`; table in a referenced app: `NoFix/ReferencedTableProcedureNamedValidate`, `NoFix/ReferencedTableExtensionNamedValidate` |

Deliberately silent, all in `NoDiagnostic/`. The bare cells in a table or tableextension are silent through the limitation above, not through the own-field exemption:

| Form and context | Fixture |
|---|---|
| Own field in its table `OnValidate`: `Rec`, bare self, `this`, `+=`, index write | `TableFieldOnValidateSameField`, `TableFieldOnValidateSameFieldBareReference`, `OnValidateSameFieldThisReference`, `TableFieldOnValidateSameFieldCompoundAssignment`, `TableFieldOnValidateSameFieldTextIndex` |
| Own field in a tableextension `modify` trigger: `Rec`, bare self, `this` | `TableExtensionFieldOnBeforeValidateSameField`, `TableExtensionFieldOnAfterValidateSameField`, `TableExtensionFieldOnBeforeValidateSameFieldBareReference`, `TableExtensionFieldOnAfterValidateSameFieldBareReference`, `TableExtensionFieldOnAfterValidateSameFieldThisReference` |
| Own field in a page control trigger: `Rec`, bare self, `this.Rec`, and a control with a bare or `this.Rec` source expression | `PageControlOnValidateSameField`, `PageControlOnValidateSameFieldBareReference`, `PageControlOnValidateSameFieldThisRec`, `PageBareControlOnValidateSameField`, `PageThisRecControlOnValidateSameField` |
| Own field in a pageextension `modify` trigger when the base page is in a referenced app, as a project and as an `.app` package: base control over `Rec`, bare and `this.Rec` | `ReferencedPageControlRecSelf`, `ReferencedPageControlBareSelf`, `ReferencedPageControlThisRecSelf` |
| Own field in the trigger of a control added by a pageextension: `Rec`, bare self | `PageExtensionAddedControlOnValidateSameField` |
| Any write in the trigger of an obsolete table field, page control or action | `ObsoleteFieldTrigger`, `ObsoletePageControlTrigger`, `ObsoleteActionTrigger` |
| Any write in a `modify` trigger on an obsolete field, control or action | `ObsoleteModifiedFieldTrigger`, `ObsoleteModifiedControlTrigger`, `ObsoleteModifiedActionTrigger` |
| Own field in a pageextension `modify` trigger: `Rec`, bare self | `PageExtensionControlOnBeforeValidateSameField`, `PageExtensionControlOnAfterValidateSameField`, `PageExtensionControlOnAfterValidateSameFieldBareReference` |
| Own field in a request page control trigger: `Rec`, bare self | `RequestPageControlOnValidateSameField` |
| Temporary record: variable, array element, page with `SourceTableTemporary`, data item and xmlport element with `UseTemporary` | `TemporaryVariable`, `TemporaryArrayElement`, `TemporaryPageRec`, `TemporaryReportDataItem`, `TemporaryXmlPortElement` |
| Externally-backed table: named variable, `Rec` | `CRMTableType`, `CDSTableType`, `CRMTableTypeRecSelf` |

Not pinned:

- The code fix for the cells that say so. The fix reads only whether the target is a member access or a lone identifier, so those forms take the path of a pinned one.
- Bare self and `this.Rec` on an xmlport request page (same path as the report request page), and a record variable on a reportextension request page or in a query (the named variable path).

## Deliberate non-reports

- `temporary` variables of `TableType = Normal` tables.
- Records of externally-backed table types (CRM, CDS, ExternalSQL, Exchange, MicrosoftGraph) and records whose base table cannot be resolved.
- Writes in obsolete code, including the triggers of an obsolete field, control or action and the `modify(...)` triggers on one.
- The validated field assigned to the current record inside its own validate trigger (table field, page control, and `modify(...)` extension triggers).

## Known issues

- A bare `"Field" := Value`, `"Field" += Value` or index write `"Field"[1] := 'A'` in a table or tableextension is not reported, in procedures and triggers alike, although it bypasses `OnValidate` like `Rec."Field" := Value`. The binder leaves `IFieldAccess.Instance` null there, and the analyzer returns when the instance has no record type. To report them, resolve the table with `GetReceiverTableType` and let `IsCurrentRecordInstance` accept a null instance, or an own-field write in `OnValidate` becomes a false positive; on the Base Application (w1-29) that adds 12,746 whole-field reports to 32,073, 12,435 in tables and 311 in tableextensions, and one index write. Bare fields on pages, in `OnRun` and in data items have a bound receiver and are reported.
- `Rec` of a pageextension whose target page has `SourceTableTemporary = true`, and of a request page that has it itself, is reported: the compiler types it as a regular record. Resolving it needs the property of the page behind the synthesized `Rec`, which the record type does not expose.
- A field used as a `for` or `foreach` loop variable is not reported: the loop statement holds the field access itself, without a nested assignment statement. A field written through a `var` argument (`Evaluate(Rec."Field", MyText)`) is not an assignment statement either.
- Do not replace the table-type gate with `IRecordTypeSymbol.IsTemporary()` from Common: that OR-merges the keyword and `TableType` cases this rule must keep apart.
- Detection of `this` and of `Rec` versus `xRec` follows `.claude/rules/receiver-forms.md`.

## SDK facts

- A user procedure named `Validate` competes with the built-in. `Binder.LookupMembersInClass` collects the methods of the table, of every table extension across modules, and then of the base type that holds the built-ins into one candidate set, and `OverloadResolution.BetterFunctionMember` prefers the exact parameter types and, between equal conversions, the member of the module being compiled over the built-in, which has no module (verified against SDK 12.0 and 30.0).
- The single `AssignmentStatement` registration covers `+=` and the other operators on every SDK: see "Compound assignments bind as plain assignments" in `symbol-resolution.md`.
- `SemanticModel.GetOperation` on a statement inside a `with` block does not see the `with` record: a bare field there comes back unresolved or bound to an outer record. Binding the outermost `with` statement and searching its descendants gives the real receiver, whose `Syntax` is the `WithId` expression.
- An index write binds as an `ITextIndexAccess` whose `TextExpression` is the field access.
- `IRecordTypeSymbol.Temporary` reflects the `temporary` keyword only (`RecordTypeSymbol` ctor / `Binder`); `Rec` inside a table object is hard-coded non-temporary even for `TableType = Temporary`.
- `TableType = Temporary` tables are extensible (`SemanticFacts.IsTableTypeExtensible`), so extensions may add `OnBefore`/`OnAfterValidate` to them.
- `OnBeforeValidate`/`OnAfterValidate` are only valid on modified fields/controls (`modify(...)`), not on newly added extension fields (AL0162).
- The change-modify symbol of a `modify(...)` block exposes the modified base field/control through an internal `Target` property; Common's `GetModifiedSymbol` reads it.

## Test notes

- `this` fixtures are gated on runtime 14.0; table, page and report extension fixtures on 13.0 (earlier runtimes reject extensions whose target is declared in the same module).
- The two `SourceTableTemporary` fixtures under `HasDiagnostic` pin a known limitation, not wanted behaviour.
- `HasFixAll/IdenticalStatements` guards the custom Fix All: with `BatchFixer` it fails on the replayed text edits.
- The field-trigger branch of Common's `GetReceiverTableType`, which this rule does not use, is pinned by the `BareSelfInFieldTrigger` fixtures of the rules that call it: AC0030, AC0031/AC0032, DC0002, LC0040, LC0081/LC0082, LC0088, PC0003, PC0013, PC0020/PC0021, PC0022, PC0029, PC0040/PC0041 and PC0042. They land with the PC0035 change, which merges before this one.
- The `ReferencedPage*` fixtures take their base page from `DependencyProject/` and run twice: as a workspace project and as packaged symbols (`PackagedDependency` in the test project).
- Extension fixtures use `modify("Unit Price")` on a base field because AL0162 forbids `OnBefore`/`OnAfterValidate` on added fields.

## CodeFix: UseValidateForFieldAssignmentCodeFixProvider

| Decision | Rationale |
|---|---|
| The author's receiver stays as written: only the field name of a member access is replaced, and a bare field becomes a bare `Validate` call | The author's spelling is a style choice the fix has no reason to change |
| The fix is not offered, for any receiver form, when the record's table or a table extension of it (also from a dependency) declares a procedure named `Validate` | The rewritten call could bind to that procedure and assign nothing (SDK facts). Only the name is compared, so an overload that could not win declines too |
| Fix All rewrites all assignments of a document in one `ReplaceNodes` instead of using `BatchFixer` | The editor applies the text edits between the two documents, and with `BatchFixer` those miss the last of several identical assignments in a row |
| For a bare field the fix is offered only where a bare `Validate` binds to the same record: the innermost `with` must be over the record that owns the field, and without a `with` no local, parameter, named return value, procedure or global variable of the containing object may be named `Validate` | The field and the call are looked up by different names, so a `with` over another record (every record has a `Validate`) or a declaration named `Validate` captures the call. The check on object members is conservative as well |
| Rewrite `Rec.Field := Value` to `Rec.Validate(Field, Value)` for simple `:=` only | Compound assignments (`+=`, `-=`) need binary-expression expansion and stay unfixed |
| Not offered for an index write | `Validate` takes the whole value, not one character |
| Not offered when a directive sits inside the assignment | The assignment token disappears, which would drop or unbalance the directive; directives before and after the statement are kept |
| The comma takes over the comments and the line break around the assignment token, all as its trailing trivia; the new tokens carry no elastic trivia | Nothing the author wrote is lost, no new token starts with a line break (which crashes the text diff of SDK 14.0 to 15.x), and the formatter does not re-indent the directives and comments before the statement |
| Trivia after a value without a semicolon moves behind the closing parenthesis | A trailing line comment would otherwise comment out the parenthesis |
| Reuse the original `SemicolonToken` (a missing token when absent) instead of fabricating one | A then-branch assignment directly before `else` must stay compilable ([#395](https://github.com/ALCops/Analyzers/issues/395)) |
