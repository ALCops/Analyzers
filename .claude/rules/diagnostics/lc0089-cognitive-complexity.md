---
paths:
  - "src/ALCops.LinterCop/**/*CognitiveComplexity*"
  - "src/ALCops.LinterCop.Test/Rules/CognitiveComplexity/**"
---

# LC0089 / LC0089i / LC0090: CognitiveComplexity

## Purpose

LC0089 reports a hidden metric diagnostic with the cognitive complexity score of each method/trigger. LC0089i (opt-in) reports per-increment diagnostics showing where each complexity point comes from and the nesting penalty. LC0090 reports a warning when cognitive complexity exceeds the configurable threshold. Together they give AL developers actionable feedback on method readability using the Cognitive Complexity model (Sonar).

Registers `CompilationStartAction` (captures threshold, LC0089i enablement and the recursion graph) then `CodeBlockAction`; main type `CognitiveComplexity` with `CognitiveComplexityRecursionGraphService`.

## Design decisions

| Decision | Rationale |
|---|---|
| Threshold and LC0089i enablement live in the `CompilationStart` closure, not instance fields | Analyzer instances are shared across passes and projects (see `.claude/rules/sdk-analysis-scope.md`); instance fields would be overwritten by an overlapping pass with a different `alcops.json` or ruleset. |
| Threshold read once from the compilation settings snapshot with the callback's cancellation token | Every method uses the same threshold. Failed HTTP requests can retry on a new compilation after the shared provider's cooldown; successful settings and deterministic configuration errors remain cached across compilations. |
| `CodeBlockAction` rather than `SyntaxNodeAction`/`OperationAction` | The score needs one walk of the full body with nesting tracking; the body is available directly and the pre-computed operation tree serves recursion detection. |
| Recursion detection in a separate compilation-scoped `CognitiveComplexityRecursionGraphService` | The call graph is built once per compilation while the complexity walk is per method; mixing the two scopes in one class would be wrong. |
| LC0089 and LC0089i are `Info` and `isEnabledByDefault: false`; LC0089i is gated behind `IsDiagnosticEnabled` | A metric is not a violation and per-increment detail is noise unless a specific method is being investigated; the gate makes the walk-and-report cost zero when disabled. |
| Recursion compares declaration syntax nodes (`IMethodSymbol.DeclaringSyntaxReference`), not `IMethodSymbol.Id` | `Id` hashes the name, return type and parameters but not the object, so it cannot tell `Helper.Refresh()` from the `Refresh()` that calls it, nor two procedures with the same signature in the graph. The declaration node is unique and leads straight to the body. |
| A guard call is recognized with and without parentheses | `CurrReport.Skip;` and `MyFieldRef.FieldError;` are the same calls as their parenthesized forms; the callee is then the statement's expression instead of an `InvocationExpressionSyntax`. |
| Guard-clause discount | Standard Cognitive Complexity: an early exit (`if <condition> then` followed by `exit`, `break`, `Error`, `FieldError`, `continue`, or `Break`, `Skip` or `Quit` on `CurrReport`/`currXMLport`) simplifies flow and does not increment. |
| `exit` and `break` are matched by statement type (`ExitStatementSyntax`, `BreakStatementSyntax`), `continue` by name | `exit` and `break` are keywords to the parser, so `break;` is never an expression statement and never reaches the name check; a procedure can only be called `"Break"` in quotes, which is an identifier. |
| Built-in error guards are recognized through the shared `FlowTerminatingBuiltIns` classifier (`Dialog.Error`, `Table.FieldError`, `FieldRef.FieldError`); user-defined procedures named `Error` or `FieldError` stay ordinary calls | One semantic definition of "terminates the procedure" shared with PC0038 and FC0007; a name match alone would discount a user procedure that merely happens to be called `Error`. |
| Recursion detection (the per-method increment and the call-graph edges) falls back to `SemanticModel.GetMethodInvokedByAssignmentSyntax` when `GetSymbolInfo` on the call target returns a null `Symbol` | A property-style setter call (`Proc := Value`, `Obj.Proc := Value`, `this.Proc := Value`) leaves the target unresolved, so without the fallback recursion through it would not be seen, neither directly nor through the call graph (`.claude/rules/symbol-resolution.md`, Property-style setter calls). The operation bind happens only for assignment targets whose `GetSymbolInfo` symbol is null (setter calls, and unresolved targets in invalid code), not for resolved variable or field targets; this matters in the graph service because it walks every reachable method body. |
| A bare `"Break"`, `Continue`, `Quit` or `Skip` that binds to a user procedure is an ordinary call | The names are matched as text. `continue` is an identifier to the parser and becomes the loop statement only when no procedure of that name is in scope, in which case the identifier has no symbol; a resolved procedure returns to the caller. |
| `CurrReport`/`CurrXMLport` `Break`, `Skip` and `Quit` keep their own syntax check instead of joining `FlowTerminatingBuiltIns` | They are valid guard exits for complexity but not general procedure terminators, so they must not leak into PC0038's flow analysis. |
| Default interface method bodies (AL 18.0+) are measured like any other procedure; abstract interface members are excluded by the `Body is null` bail; ControlAddIn members stay skipped. `CyclomaticComplexityAndMaintainabilityIndex` (LC0007-LC0010) applies the same filter | A default body is real code that every implementer without an override runs, so its complexity is as relevant as a codeunit procedure's. The object kind needs no version gate: before 18.0 an interface member cannot have a body and is already excluded by `Body is null`. The ControlAddIn skip is unchanged. |

### Receiver-form verdicts

Two parts of the metric depend on the receiver. **Recursion** resolves user procedure calls to their declaration. **Guard clauses** classify `FieldError` through the shared `FlowTerminatingBuiltIns`, whose verdict (terminating in every receiver form) is recorded in the FC0007 doc; the fixtures here pin that this rule's syntax checks reach the classifier.

| Form and context | Recursion | `FieldError` guard |
|---|---|---|
| Named variable | ok: `RecursionNamedVariable` (record), `RecursionIndirectPropertySyntax` (codeunit) | ok: `BuiltInFieldErrorGuardClauses` |
| `Rec` in a table | ok: `RecursionRecSelf`, `RecursionRecSelfPropertySyntax` | ok: `FieldErrorRecSelf` |
| Bare in a table | ok: `RecursionBareSelf` | ok: `FieldErrorBareSelf` |
| `this` in a table | ok: `RecursionThisSelf` | ok: `FieldErrorThisSelf` |
| Named, `Rec`, bare, `this` in a tableextension | ok: `RecursionNamedVariableInTableExtension`, `RecursionRecSelfInTableExtension`, `RecursionBareSelfInTableExtension`, `RecursionThisSelfInTableExtension` | ok: `FieldErrorRecSelfInTableExtension`, `FieldErrorBareSelfInTableExtension`, `FieldErrorThisSelfInTableExtension` |
| `TableNo` codeunit `OnRun` | n/a, a trigger is not a recursion target | ok: `FieldErrorOnRunRec`, `FieldErrorOnRunBareSelf` |
| Page | ok: `RecursionPageBareSelf`, `RecursionPageThisSelf`, and through a table procedure `RecursionIndirectPageRec` (`CurrPage.Proc()` does not compile, AL0161) | ok: `FieldErrorPageRec`, `FieldErrorPageBareSelf`, `FieldErrorPageThisRec` |
| Pageextension | ok: `RecursionPageBareSelfInPageExtension` | ok: `FieldErrorPageRecInPageExtension`, `FieldErrorPageBareSelfInPageExtension` (`this.Rec` does not compile, AL0847) |
| Report request page | ok: `RecursionRequestPageBareSelf` | ok: `FieldErrorRequestPageRec`, `FieldErrorRequestPageBareSelf`, `FieldErrorRequestPageThisRec` |
| Xmlport request page | same path as the report request page, not pinned | same path, not pinned |
| Reportextension request page | same path, not pinned | `Rec` and bare do not compile; a named variable is the first row |
| Report data item trigger | n/a, trigger | ok: `FieldErrorDataItemNamed`, `FieldErrorDataItemBareSelf` |
| Query data item | n/a, no triggers | n/a |
| Xmlport table element | n/a, trigger | ok, named: `FieldErrorXmlPortElement` (bare does not compile, AL0118) |
| Namespaced | ok: `RecursionNamespaced` | ok: `FieldErrorNamespaced` |
| Procedure with the same signature on another object | fixed, no recursion: `SameSignatureOnOtherCodeunit` (also `WithoutParentheses`, `PropertySyntax`), `SameSignatureOnOtherTable`, `SameSignatureOnSourceTable`, `SameSignatureOnInterface`, `SameSignatureIndirect`, `SameSignatureNamespaced`; a real cycle through a same-signature procedure is reported: `RecursionIndirectSameSignatureOnOtherObject` | |
| Call without parentheses used as a receiver (`GetName.ToUpper()`) | fixed: `RecursionWithoutParenthesesAsReceiver`, `RecursionIndirectWithoutParenthesesAsReceiver` | |
| `FieldRef` receiver | | with parentheses ok: `FieldRefFieldError`; without fixed: `FieldRefFieldErrorWithoutParentheses` |
| `CurrReport`/`currXMLport` without parentheses | | fixed: `CurrReportBreakWithoutParentheses`, `CurrReportQuitWithoutParentheses`, `CurrReportSkipWithoutParentheses`, `CurrXMLportSkipWithoutParentheses` |
| User procedure named `Skip`, `Quit`, `Break` or `Continue`, bare | | fixed, not a guard: `UserDefinedSkipBareSelf` and siblings, each also `WithoutParentheses` |
| User procedure named `FieldError` | | by design not a guard: `UserDefinedFieldErrorBareSelf` (also `WithoutParentheses`), `UserDefinedFieldErrorNamedVariableWithoutParentheses`, `UserDefinedErrorMethodsAreNotGuardClauses` |

## Deliberate non-reports

- LC0089 and LC0089i are never emitted unless explicitly enabled via `.editorconfig` or a ruleset.
- Guard clauses (`if cond then exit/break/error/fielderror/continue`, and `CurrReport`/`currXMLport` `Break`/`Skip`/`Quit`) add no complexity, so methods made of early exits stay below the threshold.
- A call to an abstract interface member is not recursion, even inside a procedure that implements that member: the implementation behind the variable is unknown, and a wrapper that delegates to an inner implementation is not a cycle. An interface method with a default body (runtime 18.0+) is followed like any other procedure, so a default body that calls the same method on a variable of its own interface type does score a point.

## Known issues

- An exit inside a block (`if <condition> then begin exit; end;`, the same for `break` and every other exit) keeps its increment: the guard check reads only the direct `then` statement.
- An `if` with an `else` branch, or an `else if`, whose `then` statement is an exit is discounted like a guard although it is not the only path: the guard check does not look at the `else` or at the parent `if`. In `repeat if A then Foo() else if B then break; until Done;` the `else if` adds nothing and the score is 3. A plain `else` still adds its own increment.
- Procedures of another app are leaves in the call graph: a symbol package has no source, and the syntax tree of a project-referenced app belongs to another compilation.
- Successful settings and deterministic configuration errors remain cached by workspace path; editing those requires restarting the language server. Failed HTTP requests retry on a new compilation after the shared provider's cooldown (see `common-library.md`).
- A collectible `Error(ErrorInfo)` inside an `ErrorBehavior::Collect` scope is discounted as a guard although execution continues; inherited from the shared classifier (see PC0038's Known issues).

## Test notes

- Fixtures are version-gated with `SkipTestIfVersionIsTooLow`: nested conditional expressions and `this` need `14.0`, `continue` needs `15.0`. The `*PropertySyntax` recursion fixtures avoid `this` so they run on every SDK; only `RecursionDirectPropertySyntaxThis` is gated.
- `InterfaceDefaultBody` fixtures (here and in `CyclomaticComplexityMetric`/`MaintainabilityIndexMetric`) are gated on `18.0` with `SkipTestIfVersionIsTooLow`: default interface method bodies need runtime 18.0 and the harness compiles at the loaded SDK's release, so they run only on the net10.0 leg.
- Receiver-form fixtures are gated on `13.0` when an extension's target is declared in the same file and on `14.0` for `this`. They share one body that scores 14, so the single call under test decides whether the threshold of 15 is reached.
- `RecursionWithCallIntoDependencyProject` puts the callee in a second workspace project and asserts `NoException`, because binding a foreign syntax tree throws.
- The shared-instance race has no regression fixture: it requires overlapping compilation passes against different `alcops.json` files, which unit tests cannot reproduce.

## Settings

| Setting | Default | Effect |
|---|---|---|
| `CognitiveComplexityThreshold` | `15` | Score above which LC0090 is reported. |
