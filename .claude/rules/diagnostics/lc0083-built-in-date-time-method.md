---
paths:
  - "src/ALCops.LinterCop/**/BuiltInDateTimeMethod*"
  - "src/ALCops.LinterCop.Test/Rules/BuiltInDateTimeMethod/**"
---

# LC0083: BuiltInDateTimeMethod

## Purpose

Detects calls to outdated built-in date/time functions (`Date2DMY`, `Date2DWY`, `DT2Date`, `DT2Time`, `Format(... , 0, '<HOURS24|MINUTES|SECONDS|THOUSANDS>')`) and suggests the modern extension methods on `Date`, `Time`, and `DateTime` values (`.Date()`, `.Time()`, `.Day()`, `.Month()`, `.Year()`, `.DayOfWeek()`, `.WeekNo()`, `.Hour()`, `.Minute()`, `.Second()`, `.Millisecond()`). Ships with `BuiltInDateTimeMethodCodeFixProvider`.

Registers `OperationAction` on `OperationKind.InvocationExpression`; main type `BuiltInDateTimeMethod`.

## Design decisions

| Decision | Rationale |
|---|---|
| Version gate `Fall2024OrGreater` | The extension methods were introduced in BC25. |
| Explicit `IsFieldReferenceValueAccess` guard kept alongside the `Variant`/`Joker` type check, matching both `IInvocationExpression` and `IFieldAccess` shapes | Defensive redundancy: if a future SDK stops typing `FieldRef.Value` as `Joker` or remodels it as a property access, the shape-based guard still catches it. The `IFieldAccess` branch must not be pruned as dead code. |
| Only `.Value` is guarded among `FieldRef` members | `.Name`, `.GetFilter()`, `.Number` and the rest intentionally flow through the normal analysis path. |
| Diagnostic properties carry only `ReplacementMethodName` | Minimal state handed to the CodeFix; syntax reconstruction happens in the fix itself. |

### Receiver-form verdicts

The rule reads only the type of the first argument, never its receiver, so every form reports the same way. The CodeFix keeps the operand's text; a context marked "same path" goes through that code without a fixture of its own. Fixtures are in `HasDiagnostic/` and `HasFix/`.

| Operand and context | Analyzer | Fixture | CodeFix |
|---|---|---|---|
| Field, named variable | ok | `DT2XOnRecordField` | ok, `FieldNamedVariable` |
| Field, `Rec` in table, tableextension | ok | `FieldRecSelf`, `FieldRecSelfInTableExtension` | ok, `FieldRecSelf` (table) |
| Field, bare in table, tableextension | ok | `FieldBareSelf`, `FieldBareSelfInTableExtension` | ok, `FieldBareSelf` (table) |
| Field, `this` in table, tableextension | ok | `FieldThisSelf`, `FieldThisSelfInTableExtension` | ok, `FieldThisSelf` (table) |
| Field, `Rec` and bare in `TableNo` OnRun (`this."Field"` does not compile) | ok | `FieldOnRunRec`, `FieldOnRunBareSelf` | same path |
| Field, `Rec`, bare and `this.Rec` on a page (code and control source) | ok | `FieldPageRec`, `FieldPageBareSelf`, `FieldPageThisRec` | ok, `FieldPageControl` (control source) |
| Field, `Rec` and bare in a pageextension (`this.Rec` does not compile, AL0847) | ok | `FieldPageExtensionRec`, `FieldPageExtensionBareSelf` | same path |
| Field, `Rec`, bare and `this.Rec` on a report request page | ok | `FieldRequestPageRec`, `FieldRequestPageBareSelf`, `FieldRequestPageThisRec` | same path |
| Field, xmlport request page | ok | `FieldXmlPortRequestPageRec` | same path |
| Field, data item named and bare (trigger and column source) | ok | `FieldDataItemNamed`, `FieldDataItemBareSelf` | same path |
| Field, reportextension: data items, and request page sources through a variable or data item (`Rec` AL0161 and bare AL0118 do not compile) | ok | `FieldReportExtension` | same path |
| Field, xmlport element named (bare does not compile, AL0118) | ok | `FieldXmlPortElement` | same path |
| Query column | ok | `FieldQueryColumn` | same path |
| Field, namespaced fully qualified variable | ok | `FieldNamespaced` | same path |
| Field named `Value` (named, `Rec`, bare, `this`), not mistaken for `FieldRef.Value` | ok | `FieldNamedValue`, `FieldNamedValueThisSelf` | same path |
| Procedure call, named variable (record, codeunit) | ok | `ProcedureCallNamedVariable` | ok, `ProcedureCallNamedVariable` |
| Procedure call, bare and `this` in a codeunit | ok | `ProcedureCallBareSelf`, `ProcedureCallThisSelf` | ok, same names |
| Procedure call, `Rec`, bare and `this` in table, tableextension | ok | `ProcedureCall{RecSelf,BareSelf,ThisSelf}InTable`, `...InTableExtension` | same path |
| Procedure call, `Rec` on page and in `TableNo` OnRun | ok | `ProcedureCallPageRec`, `ProcedureCallOnRunRec` | same path |
| Procedure call returning `Variant` or `FieldRef` (named, bare, `this`) | by design, not reported | `DynamicValueProcedureCall`, `DynamicValueProcedureCallThisSelf` (`NoDiagnostic/`) | n/a |

## Deliberate non-reports

- User-defined methods: only `MethodKind == BuiltInMethod` invocations are candidates.
- `Date2DWY(x, 3)`: the year part can disagree with `x.Year()` in ISO weeks straddling January, so neither a diagnostic nor a fix is produced.
- Calls whose first argument is statically typed `Variant` or `Joker` (including `FieldRef.Value`): a `.Date()`/`.Time()` suggestion on a dynamic value would be invalid.
- Obsolete symbols (standard ALCops convention).

## Known issues

- `Format` reasoning is string-based: `Format(TextVar, 0, '<HOURS24>')` would still be offered `TextVar.Hour()`. Pre-existing and nonsensical only for misuse; no planned change.
- `Format(...)` returns `Text`, `.Hour()` and its siblings return `Integer`. The fix does not touch the surrounding code, so `Evaluate(i, Format(MyTime, 0, '<HOURS24>'))` becomes `Evaluate(i, MyTime.Hour())`, which does not compile (AL0133) until the developer drops the `Evaluate`. The `Format_*` `HasFix` fixtures pin this output.
- The message prints the operand without the parentheses the fix adds: `MyDate + 5.Day()`.

## SDK facts

- `FieldRef.Value` (and similar dynamic accessors) has static type `NavTypeKind.Joker`, not `NavTypeKind.Variant`; a plain Variant check misses it.
- The current SDK models `FieldRef.Value` as a getter `IInvocationExpression`, not as an `IFieldAccess`.

## CodeFix: BuiltInDateTimeMethodCodeFixProvider

| Decision | Rationale |
|---|---|
| Rewrites `Outer(<arg>[, extras])` into `<arg>.Replacement()` using the `ReplacementMethodName` property, keeping `<arg>` verbatim | The analyzer already decided the replacement; preserving the argument text keeps the author's receiver form and avoids reformatting user code. |
| An operand that is not a primary expression gets parentheses | Member access binds tighter than any operator: `Date2DMY(D + 5, 1)` without them becomes `D + 5.Day()`. The check lists the kinds that need none, so expression kinds missing at the compile floor (conditional expressions) are wrapped too. |
| Comments between the call's tokens (documentation comments included) move before or after the new call, from the first comment on | The tokens they hang on disappear. A line comment keeps its line break, or it would comment out the rest of the statement. Other line breaks after the last comment go with the removed tokens; the `;` takes the indentation of the last one. Without comments the whitespace is dropped, so a multi-line call collapses to one line. |
| The rewritten text never starts or ends with a moved line break: a comment on its own line after `(` moves up to the line of the call, and indentation or a space follows a trailing line break | `SyntaxDiffer.GetCommonEdgeLengths` in SDK 14.0 to 15.x walks back over line breaks at both edges of a change without a lower bound on the new text, so such an edit throws `IndexOutOfRangeException` when the editor host diffs the fixed syntax root. |
| No fix when a directive sits inside the call | The rewrite would drop or unbalance it. Directives around the statement are untouched. |
| Custom `FixAllProvider` with one `ReplaceNodes` pass per document | `Date2DMY(DT2Date(x), 1)` is common and reports twice, one call inside the other. `BatchFixer` merges the two text edits into unbalanced parentheses; `ReplaceNodes` hands the outer rewrite the already rewritten inner call. |

## Test notes

- Version gates: 14.0 for every `this` fixture and for `ConditionalExpression`; 13.0 for fixtures that extend a table, page or report declared in the same file.
- `HasFixAll/NestedCalls` marks only the method names, because the harness cannot nest markers.
- On SDK 14.0 to 15.x RoslynTestKit skips the host replay of a `TestFixAll` document when that differ crash occurs and only writes a note, and `TestCodeFix` never replays host edits. A green run on those versions therefore does not prove that an edit is free of the crash; check the edges of the new text when changing the trivia handling. `HasFixAll/CommentsOnOwnLine` pins the expected placement for the four comment kinds, with the closing parenthesis in the first column.
