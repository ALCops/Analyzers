---
paths:
  - "src/ALCops.FormattingCop/**/UseParenthesisForMethodAssignment*"
  - "src/ALCops.FormattingCop.Test/Rules/UseParenthesisForMethodAssignment/**"
---

# FC0005: UseParenthesisForMethodAssignment

## Purpose

Detects a method that takes a single parameter being invoked using assignment syntax (`target.Method := value;`) and recommends the explicit parenthesised call (`target.Method(value);`). The assignment form hides that a method is being called and would become more ambiguous if AL ever gains real object properties. Applies to built-in methods (`Rec.ReadIsolation := ...`, `currXMLport.TextEncoding := ...`) and user-defined procedures (`MyCodeunit.SetValue := 5`) alike; a CodeFix rewrites the assignment into a parenthesised invocation.

Registers `RegisterOperationAction` on `OperationKind.InvocationExpression`; main type `UseParenthesisForMethodAssignment`.

**References:** [discussion #235](https://github.com/ALCops/Analyzers/discussions/235)

## Design decisions

| Decision | Rationale |
|---|---|
| New rule (FC0005), not an extension of FC0003 | FC0003 covers the no-paren no-arg *call* form (`Rec.LockTable;`); the syntax shape and CodeFix differ. |
| Cover built-in methods and user procedures | Both compile via the same single-parameter assignment binding, and the discussion requests both. |
| `MethodKind.Property` exclusion is defensive only | Genuine properties (`SynthesizedPropertySymbol`) are getters with 0 parameters and cannot reach this analyzer today; the guard prevents a false positive and an invalid `prop(value)` fix (`ERR_PropertyUsedAsMethod`) should the SDK ever expose a settable property. |
| Operation action rather than a syntax action on assignment statements | Only the binder reveals that an assignment is a method call; the operation is already built and the `Syntax.IsKind(AssignmentStatement)` filter is a cheap early reject. |
| Report on the whole assignment statement | That is the `BoundCall`'s syntax and the natural fixable span. |

### Receiver-form verdicts

The analyzer never reads `Instance`: it reports the assignment statement whatever the receiver is. The fix keeps `assignment.Target` as written, so the receiver form survives. Every `SetterCall*` fixture holds both axes, the built-in `ReadIsolation` and the user procedure `SetValue`. Code fix cases are pinned in a table and share that path in the other contexts.

| Form and context | Analyzer | Pinned by | CodeFix |
|---|---|---|---|
| Named variable | ok | `BuiltInMethod`, `UserProcedure`, `SetterCallNamedVariable` | ok (`BuiltInMethod`, `UserProcedure`) |
| `currXMLport` | ok | `BuiltInMethodOnXmlport` | same path |
| `Rec` in a table | ok | `SetterCallRecSelf` | ok (`{BuiltInMethod,UserProcedure}RecSelf`) |
| Bare self in a table | ok | `SetterCallBareSelf` | ok (`{BuiltInMethod,UserProcedure}BareSelf`) |
| `this` in a table | ok | `SetterCallThisSelf` | ok (`{BuiltInMethod,UserProcedure}ThisSelf`) |
| `Rec`, bare and `this` in a tableextension | ok | `SetterCall{Rec,Bare,This}SelfInTableExtension` | same path |
| Own procedure in a codeunit, bare and `this` | ok | `UserProcedure{Bare,This}InCodeunit` | same path |
| `Rec` and bare in `OnRun` of a `TableNo` codeunit | ok | `SetterCallOnRun{Rec,Bare}` | same path |
| `this` as the record in `OnRun` | n/a, `this` is the codeunit (AL0132) | | |
| `Rec`, bare and `this.Rec` on a page | ok | `SetterCallPage{Rec,Bare,ThisRec}` | same path |
| `Rec` and bare in a pageextension | ok | `SetterCallPageExtension{Rec,Bare}` | same path |
| `this.Rec` in a pageextension | n/a, does not compile (AL0847) | | |
| `Rec`, bare and `this.Rec` in a report request page | ok | `SetterCallRequestPage{Rec,Bare,ThisRec}` | same path |
| Request page of an xmlport | same path as the report request page, not pinned | | same path |
| Named variable and target data item in a reportextension request page | ok | `SetterCallReportExtensionRequestPageNamed` | same path |
| `Rec` and bare in a reportextension request page | n/a, does not compile (AL0118) | | |
| Report data item trigger, named, bare and nested bare | ok | `SetterCallDataItem{Named,Bare,NestedBare}` | same path |
| Query data item | n/a, a query data item has no triggers | | |
| Xmlport table element, named | ok | `SetterCallXmlportElementNamed` | same path |
| Xmlport table element, bare | n/a, does not compile (AL0118) | | |
| Namespaced, fully qualified record type | ok | `SetterCallNamespaced` | same path |
| Field assignment (`Rec`, bare, `this`, named) | by design, not reported | `FieldAssignment{RecSelf,BareSelf,ThisSelf}`, `FieldAndVariableAssignment` | |
| Parenthesised call (`Rec`, bare, `this`, named) | by design, not reported | `AlreadyParenthesised{RecSelf,BareSelf,ThisSelf}`, `AlreadyParenthesised` | |

## Deliberate non-reports

- Compound assignments (`+=`, `-=`, ...): the binder does not rewrite them into a single-parameter method call.
- Obsolete symbols (`ctx.IsObsolete()`), following the standard cop convention.
- Methods with `MethodKind.Property` (see design decisions).

## SDK facts

- `Binder.BindAssignmentStatement`: when the target binds to a `BoundCall` whose method has `ParameterCount == 1`, `target := source` is rebound as `target(source)` via `BindInvocationExpression(..., asProperty: true, ...)`. It surfaces in the operation tree as an `IInvocationExpression` whose `Syntax` is an `AssignmentStatementSyntax` (the whole statement including the semicolon).
- `TextEncoding` (xmlport `currXMLport`) and `ReadIsolation` (record) are built-in single-parameter methods, not properties, so their assignment form is a method call. FC0003's NoDiagnostic fixtures use the assignment form of `TextEncoding` only because FC0003 targets a different shape.

## Test notes

- Version gates: 13.0 for the fixtures that extend a table, page or report declared in the same file, 14.0 for every fixture that uses `this`.

## CodeFix: UseParenthesisForMethodAssignmentCodeFix

| Decision | Rationale |
|---|---|
| The assignment becomes an `ExpressionStatementSyntax` around `InvocationExpression(Target, Source)`; the target keeps its leading trivia and the original `SemicolonToken` is reused | Indentation, leading comments and directives, and the trailing trivia carried by the semicolon survive without re-synthesising trivia. |
| Comments around `:=` and the value move onto the parentheses; gaps that hold only whitespace and line breaks are dropped | `Rec.SetValue := /* note */ 5;` keeps its comment, while a value that starts on the line after `:=` joins the call. |
| Without a semicolon (before `else`, `end` or `until`) the value's trailing trivia moves behind the `)` | It holds the line break and any trailing comment. Dropping it deletes the comment and leaves `else` on the same line as the call. |
| No fix when a directive sits inside the statement (after its first token) | The `)` would land in one branch of an `#if`/`#else` and break the other. Directives before the statement or after it are outside the edit and stay in place. Pinned by `NoFix/{ActiveIfDirective,InactiveIfDirective,PragmaWarning,Region}BeforeSource` and `NoFix/ActiveIfDirectiveAfterSourceWithoutSemicolon`. |
| No fix when the statement has no semicolon and disabled text precedes the next token | The value can continue in the inactive branch (`SetValue := 5`, `#if CLEAN25`, `+ 1`, `#endif`, `end`), which is leading trivia of `end` and not part of the statement. The fix would leave `SetValue(5) + 1` for that branch. Only disabled text counts: a directive alone, such as a closing `#pragma warning restore`, hides no code. Pinned by `NoFix/InactiveIfDirectiveAfterSourceWithoutSemicolon` and `HasFix/PragmaWarningBeforeEnd`. |
| The same guard withholds the fix before an inactive `#else` branch, although the edit would be correct there | In `#if not CLEAN25`, `Rec.SetValue := 5`, `#else`, `Rec.NewValue := 5`, `#endif`, `end` the disabled text is an alternative statement and cannot continue the value. Telling an alternative branch from a continuation needs an analysis of the directive structure that the fix does not do. The diagnostic is still reported; only the quick fix is missing, in a narrow shape. Pinned by `NoFix/ElseBranchAfterSourceWithoutSemicolon`. |
| `FindNode` without `getInnermostNodeForTie` | The reported span is the statement itself, and no child of an assignment statement spans all of it, so a missing semicolon creates no tie. |
| `WellKnownFixAllProviders.BatchFixer` | Statements never share an edited node, so the default merge is enough. |
