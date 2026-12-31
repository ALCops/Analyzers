---
paths:
  - "src/ALCops.FormattingCop/**/StatementBlocksSeparatedByBlankLine*"
  - "src/ALCops.FormattingCop.Test/Rules/StatementBlocksSeparatedByBlankLine/**"
---

# FC0007: StatementBlocksSeparatedByBlankLine

## Purpose

Reports missing blank lines around statement blocks: before/after control-flow constructs (`if`, `case`, `repeat`, `while`, `for`, `foreach`) and before scope-leaving statements (`exit`, built-in `Error(...)` and `FieldError(...)`). It is highly opinionated and therefore disabled by default; enable it explicitly and configure it via `alcops.json`.

Registers syntax-node actions from CompilationStart for control-flow statements, ExitStatement and InvocationExpression. Standalone calls are bound to operations and classified by `ALCops.Common.FlowTerminatingBuiltIns`; main type `StatementBlocksSeparatedByBlankLine`.

## Design decisions

| Decision | Rationale |
|---|---|
| Disabled by default | Spacing preferences vary widely; teams should opt in. |
| Settings live in a nested `StatementBlockSpacing` object (`StatementBlockSpacingSettings.cs`) with real C# enums serialized as strings (`JsonStringEnumConverter` on net8+, `StringEnumConverter` on netstandard2.1) | Keeps `ALCopsSettings` slim, gives type-safe tri-state options, and human-readable JSON matches the other settings; both converters are case-insensitive. |
| Blank-line check inspects `SourceText.Lines` strictly between the two token positions and requires at least one whitespace-only line, rather than comparing token line numbers | A line-number diff would count a comment-only or directive line as a separator, contradicting the intended semantics. |
| Sibling `StatementSyntax` nodes are taken from the parent, not from a `BlockSyntax` | Statement sequencing also occurs in contexts without a `BlockSyntax`, for example `repeat`. |
| Each statement gap has exactly one configuration-aware diagnostic owner: an adjacent block owns its "before" gap only when that check actually runs, otherwise the previous block's "after" check or the scope-leaver's "before" check does | Avoids duplicate diagnostics (e.g. a block followed by `exit`) while still reporting next to one-liners or when `ControlFlowBefore` is disabled. |
| Scope-leaving calls are the shared `FlowTerminatingBuiltIns` set (`Dialog.Error`, `Table.FieldError`, `FieldRef.FieldError`), including incomplete calls whose receiver binds to the matching `Dialog`, `Record` or `FieldRef` type, and incomplete calls without a receiver (a bare `FieldError` in a table or tableextension), whose error method sits on the matching built-in class | One semantic definition shared with PC0038 and LC0089; the exact class-and-method match keeps user-defined `Error`/`FieldError` procedures out, and accepting the invalid binding avoids flicker while a call is being typed. |
| The diagnostic names the terminating call that was found (`Error()`, `FieldError()`) | The message must match the statement the developer is looking at, not always say `Error()`. |
| Callbacks capture the compilation from CompilationStart; standalone invocations use GetOperation after cheap syntax checks | Settings and CM0001 must share one snapshot. The NAV SDK exposes no RegisterOperationAction on CompilationStart and supplies a different compilation through semantic-model contexts. Binding the invocation retains the same semantic classifier without relying on callback order. |

### Receiver-form verdicts

Only the `FieldError` branch touches a record. The verdict belongs to the shared `FlowTerminatingBuiltIns` classifier, so it also holds for LC0089, LC0090, PC0038 and PC0042: **a complete `FieldError` call is a terminator in every receiver form**. The classifier never reads `Instance`; it matches the bound `TargetMethod` on `MethodKind.BuiltInMethod`, the method name and the built-in class. `Table.FieldError` is declared once, on the SDK's `TableClassTypeSymbol`, which is the `BaseType` of every table, so all receiver forms bind to the same two overloads. Each form is pinned for the classifier in `FlowTerminatingBuiltInsTests` (Common) and for this rule by the fixture named below. How each rule finds the call in the first place stays that rule's own concern.

| Form and context | Verdict | Fixture |
|---|---|---|
| Named variable (local, `var` parameter, temporary), with and without text | ok | `FieldErrorNamedVariable` |
| `Rec` in a table (procedure and field trigger) | ok | `FieldErrorRecSelf` |
| Bare in a table | ok | `FieldErrorBareSelf` |
| Bare in a table, incomplete call | fixed (the error method of a call without a receiver sits on the built-in class, not on the record type) | `FieldErrorBareSelfInvalid`; tableextension in `FlowTerminatingBuiltInsTests` |
| `this` in a table | ok | `FieldErrorThisSelf` |
| `Rec`, bare, `this` in a tableextension | ok | `FieldErrorRecSelfInTableExtension`, `FieldErrorBareSelfInTableExtension`, `FieldErrorThisSelfInTableExtension` |
| `TableNo` codeunit `OnRun`: `Rec`, bare | ok | `FieldErrorOnRunRec`, `FieldErrorOnRunBareSelf` |
| Page: `Rec`, bare, `this.Rec` | ok | `FieldErrorPageRec`, `FieldErrorPageBareSelf`, `FieldErrorPageThisRec` |
| Pageextension: `Rec`, bare | ok (`this.Rec` does not compile there, AL0847) | `FieldErrorPageRecInPageExtension`, `FieldErrorPageBareSelfInPageExtension` |
| Report request page: `Rec`, bare, `this.Rec` | ok | `FieldErrorRequestPageRec`, `FieldErrorRequestPageBareSelf`, `FieldErrorRequestPageThisRec` |
| Xmlport request page | same path as the report request page, not pinned | |
| Reportextension request page | `Rec` and bare do not compile; a named variable is the first row | |
| Report data item trigger: named, bare | ok | `FieldErrorDataItemNamed`, `FieldErrorDataItemBareSelf` |
| Reportextension `modify` of a data item: named, bare | ok | `FieldErrorDataItemNamedInReportExtension`, `FieldErrorDataItemBareSelfInReportExtension` |
| Query data item | n/a, query data items have no triggers | |
| Xmlport table element, named | ok (bare does not compile, AL0118) | `FieldErrorXmlPortElement` |
| Namespaced, fully qualified `Record` type | ok | `FieldErrorNamespaced` |
| Lone identifier (`FieldError;`) on a record | n/a, the field argument is mandatory | |
| `MyFieldRef.FieldError;` without parentheses | known limitation of this rule (Known issues) | `FieldRefFieldErrorWithoutParentheses` |
| User procedure named `FieldError`, bare or through `this` | by design not a terminator | `UserDefinedFieldErrorBareSelf`, `UserDefinedFieldErrorThisSelf` |

## Deliberate non-reports

- The first statement in a block and the first statement directly owned by a control-flow construct.
- One-liner statements (the whole statement on a single line) unless `OneLinerMode = All`; `if X then Y` rarely benefits from surrounding blank lines.
- `else` that shares its line with the previous token (`if X then Y else Z`), even with `ElseChainBeforeMode = RequireBlank`.
- An `exit`, `Error(...)` or `FieldError(...)` used directly as an `if` branch: branch statements are not siblings in a statement list, so only the containing `if` is governed (by `ControlFlowBefore`/`ControlFlowAfter` and, for one-line guards, `OneLinerMode`).
- Loop-control statements (`break`, `continue`, `Skip`): only `exit` and the built-in `Error`/`FieldError` terminators are scope-leavers.
- User-defined procedures named `Error` or `FieldError`, whether called through a variable, bare, or through `this`; this includes a table procedure that overloads the built-in `FieldError`.
- Blank lines between the branches of a `case` statement; only the spacing around the whole `case` block is enforced.

## Known issues

- Comment-only lines between statements are not separators; only whitespace-only lines count, so a `//---- divider` line still yields a diagnostic.
- Compiler-directive lines (`#region`/`#endregion`, `#pragma`) count as non-blank interior lines and do not satisfy the blank-line requirement.
- A collectible `Error(ErrorInfo)` inside an `ErrorBehavior::Collect` scope is treated as scope-leaving although execution continues; inherited from the shared classifier (see PC0038's Known issues).
- `MyFieldRef.FieldError;` (the text is optional) is not reported: a call without parentheses is a `MemberAccessExpressionSyntax`, and the rule registers on `InvocationExpression` only.
- An incomplete call on a record of a table that overloads `FieldError` (itself or in an extension), from any object, cannot be told from the built-in one, because the binder replaces the candidates with a single error method. Until it compiles it counts as terminating through any receiver (variable, `Rec`, `this`), and bare inside that table or inside a tableextension whose target declares the overload. Only a bare call inside a tableextension that declares the overload itself does not count: without a receiver the error method takes the type of the first candidate, there the extension. All shapes are pinned in `FlowTerminatingBuiltInsTests`.

## Settings

All properties sit under the nested `StatementBlockSpacing` object in `alcops.json`; enum values are deserialized case-insensitively and `alcops.schema.json` is the source of truth for the value lists.

| Setting | Default | Effect |
|---|---|---|
| `ControlFlowBefore` | `true` | Require a blank line before control-flow blocks. |
| `ControlFlowAfter` | `true` | Require a blank line after control-flow blocks; skipped for an adjacent control-flow sibling only when that sibling's active "before" check owns the gap. |
| `ScopeLeavingMode` | `ExitAndError` | Which scope-leaving statements (`exit`, built-in `Error`/`FieldError`) require a blank line before them; `ErrorOnly` limits it to the built-in terminators, `Off` disables. |
| `ElseChainBeforeMode` | `Off` | `RequireBlank` requires a blank line before `else` / `else if` (one-line `else` exempt). |
| `OneLinerMode` | `None` | `All` includes one-liner statements in the spacing checks. |

## Test notes

- The rule is `isEnabledByDefault: false`, so the test class injects `StatementBlocksSeparatedByBlankLine.ruleset.json`.
- Settings variants are named `alcops.json` snippets injected via `MemoryFileSystem` and selected per `TestCase` (`null` = defaults).
- Two regression fixtures exercise the settings provider: a malformed enum value must fall back to defaults silently, and `"StatementBlockSpacing": null` must be normalized to defaults so the analyzer does not NRE ([#328](https://github.com/ALCops/Analyzers/issues/328)).
- An incomplete `FieldError` call is tested through a fixture created with `ThrowsWhenInputDocumentContainsError = false` (`HasDiagnosticInDocumentWithErrors`), and a message assertion checks that the diagnostic names `FieldError()`.
- Version gates: 13.0 for the tableextension, pageextension and reportextension fixtures (same-module target), 14.0 for every `this` fixture. `FlowTerminatingBuiltInsTests` applies the same gates through the loaded SDK's assembly version, because Common's tests do not reference RoslynTestKit.
- In a tableextension `this.FieldError("My Field")` with a field added by that extension does not compile (AL0847), so `FieldErrorThisSelfInTableExtension` names a field of the base table; `Rec` and bare calls accept both.
