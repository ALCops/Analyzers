---
paths:
  - "src/ALCops.PlatformCop/**/NotAllCodePathsReturnValue*"
  - "src/ALCops.PlatformCop.Test/Rules/NotAllCodePathsReturnValue/**"
  - "src/ALCops.Common/FlowTerminatingBuiltIns.cs"
---

# PC0038: NotAllCodePathsReturnValue

## Purpose

Detects procedure declarations with an explicit return type where at least one reachable path does not return a value.
The rule excludes TryFunction methods.

Registers `RegisterSyntaxNodeAction` on `SyntaxKind.MethodDeclaration`; main type `NotAllCodePathsReturnValue`, with flow-terminating calls classified by `ALCops.Common.FlowTerminatingBuiltIns`.

**References:** [#463](https://github.com/ALCops/Analyzers/issues/463) (`FieldError` false positive), [#468](https://github.com/ALCops/Analyzers/issues/468) (built-in name matching), [#471](https://github.com/ALCops/Analyzers/issues/471) (flow edge cases), [#596](https://github.com/ALCops/Analyzers/issues/596) (named record return), [#656](https://github.com/ALCops/Analyzers/issues/656) (interface default method bodies).

## Design decisions

| Decision | Rationale |
|---|---|
| Procedure declarations with explicit return syntax only; triggers are excluded even when they declare a return type | Targets methods that declare a return contract |
| TryFunction methods excluded | TryFunction has implicit platform semantics |
| Path-state analysis over the `IOperation` tree | Works consistently for nested blocks and AL control-flow constructs |
| A named return variable counts as returned when definitely assigned on every fallthrough path | Matches the AL named-return pattern without forcing `exit()` |
| Bare `exit` is a missing value unless the named return was already assigned on that path; `exit(<value>)`, bare `exit` and assigned fallthrough stay distinct | Prevents silent default-value returns on early exits |
| Only `Dialog.Error`, `Table.FieldError` and `FieldRef.FieldError` terminate a path, matched on the exact built-in class and method through the shared `FlowTerminatingBuiltIns` classifier; the former `ThrowError` special case is gone | Guard clauses like `if Cond then exit(x) else Error('...')` are pervasive; matching `MethodKind.BuiltInMethod` plus a name would also accept a future unrelated built-in or a crossed pair, and `ThrowError` is not an AL built-in |
| Incomplete (invalid) calls terminate only in two cases: incomplete calls whose receiver binds to the matching `Dialog`, `Record` or `FieldRef` type, and incomplete calls without a receiver (a bare `FieldError` in a table or tableextension), whose error method sits on the matching built-in class | Stops the diagnostic from flickering while an argument is being typed, without treating user-defined `Error`/`FieldError` procedures as terminators; the exception is a table that overloads `FieldError` (itself or in an extension), whose candidates the binder merges: an incomplete call then counts as terminating through any receiver (variable, `Rec`, `this`), and bare inside that table or inside a tableextension whose target declares the overload. Only a bare call inside a tableextension that declares the overload itself does not count: without a receiver the error method takes the type of the first candidate, there the extension |
| Passing the named return or one of its fields to a `var` parameter, or using either as an invocation receiver (`Rec.Get(No)`, `Evaluate(Result."Entry No.", Txt)`, `Result.Content.CreateOutStream(Output)`), counts as assignment | These calls can write the returned instance; the rule stops at the call boundary rather than proving the write interprocedurally, trading a possible false negative for bounded analysis and no noise. Assignments, receivers and `var` arguments share the same identity check, so fields on unrelated records do not initialize the return |
| Assigning a field of the named return (`Result."No." := No;`) counts as assignment | Fields belong to the returned instance. For record returns the named form is the one Microsoft recommends and the only one that hands filters and keys to a caller using the result directly (see Runtime facts). Property assignments such as `Result.ReadIsolation := ...` were already accepted before field assignments were, through the receiver rule |
| Writing one character of a returned text or one element of a returned array (`Result[1] := 'A'`, `Results[i] := 5`, `Results[1]."No." := No`) counts as assignment, in an assignment target, a `var` argument and a receiver alike | The index is a part of the returned value, like a field of a returned record. For an array an element write is the only form of assignment, because `Result := Other` does not compile (AL0145). Which elements were written is not tracked. |
| Conversions around a `var` argument are peeled before matching the named return or its field; invocation receivers are matched directly | The binder inserts a conversion when the parameter type differs: a temporary record passed to a non-temporary `var Record`, and `Clear(Result)`. Receiver-conversion handling is omitted because no supported receiver scenario demonstrates a need for it |
| `Clear(Result)` and `Result.Init()` count as assignment, even as the only statement | Both are explicit initialization. At runtime both apply the `InitValue` defaults, which a fresh record variable already holds, so neither changes an untouched return value; the rule still accepts them because the developer visibly chose the default value. They differ only when something was set before: `Init` keeps primary key, filters and key, `Clear` resets them |
| `if` conditions, `case` selectors, `while` and `repeat until` conditions, `for` bounds and `foreach` collection expressions contribute the `var` side effects of the invocations they contain | Those expressions execute at least once regardless of the body, so `if not JsonObject.Get(Key, Result) then Error(...)` initializes `Result` |
| Calls in an assignment value, and calls nested in the receiver or an argument of another call, contribute their writes too (`Found := Result.Get(No)`, `Message(Format(Result.Get(No)))`) | The value, the receiver and every argument are evaluated before the assignment or the outer call. Receiver and arguments are followed one by one, so an `and`/`or` in one argument does not hide a guaranteed write in another |
| Under `and`/`or` only the left operand is guaranteed; right-operand states are unioned with the short-circuit path, and conditional expressions union both branches. Every other binary operator, `xor` included, follows both operands | AL short-circuits `and`/`or` and evaluates only one branch of a conditional expression, while the other operators always evaluate both operands. Each operand is followed on its own, so `Result.Get(No) = (A or B)` keeps the guaranteed `Get` |
| A `with` statement follows its value and then its body with the same path states | The body always runs, so an `exit`, a write to the return or a missing value inside it counts as it does outside the `with` |
| A call in the index of an assignment target, and in the first label of a `case`, is followed; a later label is not | The index and the first label are always evaluated. A later label is evaluated only when the earlier ones do not match |
| Calls are collected from an expression before its syntax is scanned for `and`, `or` and conditional expressions, and expressions are not followed at all without a named return | The `Rec` receiver that the binder inserts for a bare call has the whole object declaration as its syntax, so scanning it for every bare call would walk the entire page |
| A `case` over an enum or option without `else` is exhaustive when every value visible in the current compilation is covered | Matches how the compiler sees the enum, including enum-extension values; a missing `else` on an exhaustive `case` is not a missing return |
| Named-return target matching falls back to symbol kind `ReturnValue`, never to name alone | Name comparison misclassified member accesses sharing the return variable's name (`Buf.Result := 5;` with a field named `Result`) |
| Loops conservatively include the non-executed path for optional loops; `break` is a loop exit, not body fallthrough | A loop body that may not run cannot guarantee a return, and a `repeat until` left through `break` never evaluates its condition |
| Interface methods with a default body (runtime 18.0+) are analyzed like codeunit methods, including an empty default body with a return type | A fallthrough silently returns the type's default value in an interface exactly as in a codeunit, and a default body is the contract implementers read, so its neutral answer should be an explicit `exit(<value>)` such as `exit(false)`. Abstract interface members have no body and are skipped by the `Body is null` check |
| Reported at the method name | User requirement |

### Receiver-form verdicts

"ok" means that the form was already handled and is now pinned; "fixed" marks the forms that needed a change. Fixtures are in `NoDiagnostic/` unless the row says `HD` (`HasDiagnostic/`).

`FieldError` ends the path. The verdict belongs to the shared `FlowTerminatingBuiltIns` classifier, which matches the bound method and never reads `Instance`:

| Form and context | Verdict | Fixture |
|---|---|---|
| Named variable | ok | `UnnamedFieldErrorNamedVariable` |
| Named variable, namespaced fully qualified type | ok | `UnnamedFieldErrorNamespaced` |
| `Rec`, bare, `this` in a table | ok | `UnnamedFieldErrorRecSelf`, `UnnamedFieldErrorBareSelf`, `UnnamedFieldErrorThisSelf` |
| `Rec`, bare, `this` in a tableextension | ok | `UnnamedFieldErrorRecSelfInTableExtension`, `UnnamedFieldErrorBareSelfInTableExtension`, `UnnamedFieldErrorThisSelfInTableExtension` |
| Bare in a table or tableextension, incomplete call | ok | `UnnamedFieldErrorBareSelfUnboundArgument`, `UnnamedFieldErrorBareSelfUnboundArgumentInTableExtension` |
| `Rec`, bare, `this.Rec` on a page | ok | `UnnamedFieldErrorPageRec`, `UnnamedFieldErrorPageBareSelf`, `UnnamedFieldErrorPageThisRec` |
| `Rec`, bare on a pageextension | ok | `UnnamedFieldErrorPageRecInPageExtension`, `UnnamedFieldErrorPageBareSelfInPageExtension` |
| `this.Rec` on a pageextension | n/a, does not compile (AL0847) | |
| `Rec`, bare, `this.Rec` on a report request page | ok | `UnnamedFieldErrorRequestPageRec`, `UnnamedFieldErrorRequestPageBareSelf`, `UnnamedFieldErrorRequestPageThisRec` |
| Report data item by name, from a report procedure | ok | `UnnamedFieldErrorDataItemNamed` |
| Xmlport table element by name, from an xmlport procedure | ok | `UnnamedFieldErrorXmlPortElement` |
| Xmlport table element, bare | n/a, does not compile (AL0118) | |
| `FieldRef.FieldError` without parentheses | ok | `UnnamedFieldRefFieldErrorWithoutParentheses` |
| `TableNo` codeunit `OnRun`, data item and xmlport element triggers | n/a, triggers are excluded and a procedure has no implicit receiver there | |

Writing the named return. Only the return variable itself may satisfy the check, so a write to the current record never does, even when it has the same table type:

| Form and context | Verdict | Fixture |
|---|---|---|
| Field, `var` argument or built-in method on the return | ok | `NamedRecordFieldAssignment`, `NamedRecordFieldInitializedByVarArgument`, `NamedRecordFieldInitializedByReceiver`, `NamedInitializedByReceiverCall` |
| User procedure called on the return (`Result.MyProcedure()`) | ok | `NamedRecordInitializedByUserProcedure` |
| Return with a namespaced fully qualified type | ok | `NamedRecordNamespaced` |
| Index of a returned text, or of a text field of a returned record | fixed | `NamedTextIndexWrite` |
| Element of a returned array, by assignment or `var` argument, and a character of a text element | fixed | `NamedArrayElementWrite` |
| Field, `var` argument, built-in method or user procedure on an element of a returned record array | fixed | `NamedRecordArrayElementWrite` |
| The return written inside an assignment value, including the left operand of `and` (`Found := Result.Get(No)`) | fixed | `NamedInitializedInAssignmentValue` |
| The return written inside an argument or the receiver of another call, in a statement or a condition | fixed | `NamedInitializedInNestedArgument` |
| The same nested calls with the return passed by value | ok, reported | HD `NamedNestedCallReadsByValue` |
| The same nested calls behind a short-circuit operator | ok, reported | HD `NamedNestedCallShortCircuit` |
| The return written under another operator next to an `and`/`or` operand (`Result.Get(No) = (A or B)`) | fixed | `NamedInitializedUnderOtherOperator` |
| The return written in the skippable operand under another operator | ok, reported | HD `NamedShortCircuitUnderOtherOperator` |
| The return written in the index of an assignment target | fixed | `NamedInitializedInTargetIndex` |
| The return written in the first label of a `case` | fixed | `NamedInitializedByFirstCaseLabel` |
| The return written in a later `case` label | ok, reported | HD `NamedLaterCaseLabelMayNotRun` |
| The return written in the argument of a bare call on a page | ok | `NamedInitializedInBareCallArgumentPageBareSelf` |
| `with` on the return: bare field and built-in method; the return written in the `with` value, or inside a `with` on another record | fixed | `NamedRecordWithStatement` |
| `with` on another record, or a write on one path of the body only | ok, reported | HD `NamedRecordWithStatementOtherRecord` |
| `exit(<value>)` and bare `FieldError` inside a `with` | fixed | `UnnamedWithStatementExit` |
| Bare `exit` inside a `with` | fixed, reported | HD `UnnamedWithStatementBareExit` |
| A path through a `with` body without a value | ok, reported | HD `UnnamedWithStatementMissingReturn` |
| Index or element written on one path only | ok, reported | HD `NamedArrayElementAssignedOnlyInIf` |
| Index or element only read, passed by value, or used as the index of another variable | ok, reported | HD `NamedIndexOrElementOnlyRead` |
| Current record through `Rec`, bare, `this` in a table (field, `var` argument, built-in method, user procedure) | ok, reported | HD `NamedRecordOwnRecordRecSelf`, `NamedRecordOwnRecordBareSelf`, `NamedRecordOwnRecordThisSelf` |
| The same in a tableextension | ok, reported | HD `NamedRecordOwnRecordRecSelfInTableExtension`, `NamedRecordOwnRecordBareSelfInTableExtension`, `NamedRecordOwnRecordThisSelfInTableExtension` |
| Current record through `Rec`, bare, `this.Rec` on a page | ok, reported | HD `NamedRecordOwnRecordPageRec`, `NamedRecordOwnRecordPageBareSelf`, `NamedRecordOwnRecordPageThisRec` |
| Current record through `this.Rec` on a report request page | ok, reported | HD `NamedRecordOwnRecordRequestPageThisRec` |
| Report data item by name, from a report procedure | ok, reported | HD `NamedRecordDataItemNamed` |
| Xmlport table element by name, from an xmlport procedure | ok, reported | HD `NamedRecordXmlPortElement` |

Not pinned:

- An xmlport request page, which takes the same path as the report request page.
- A write to the current record on a pageextension, or through `Rec` or bare on a request page, which takes the same path as on a page.

## Deliberate non-reports

- Triggers, even with a return type.
- TryFunction methods.
- Abstract interface members, even with a return type: they have no body.
- Paths ending in a clean `Dialog.Error`, `Table.FieldError` or `FieldRef.FieldError` call, or in an incomplete call whose receiver binds to the matching type, or that has no receiver and binds to the matching built-in class (a bare `FieldError` in a table or tableextension).
- Named returns or their fields passed by `var` or used as a receiver: assumed assigned, even when the callee never writes. This includes a call that only reads inside an assignment value or argument (`Empty := Result.IsEmpty()`).
- Named array returns of which only some elements are written, and named text returns of which only one character is written.
- Named record returns initialized only through field or property assignments, or only through view-state calls (`SetRange`, `SetFilter`, `SetCurrentKey`, `SetLoadFields`).
- Named record returns whose only initialization is `Init()` or `Clear()`, although neither changes an untouched record.
- `case` statements without `else` that cover every enum or option value visible in the compilation.

## Known issues

- `Error(ErrorInfo)` is treated as terminating even when `ErrorInfo.Collectible = true` inside an `ErrorBehavior::Collect` scope, where execution continues. Telling the two apart needs data flow on the `ErrorInfo` value and the enclosing call context, which the invocation-level classifier does not have.
- `LoopKind.Repeat` handling depends on SDK loop metadata availability across versions; behaviour is conservative for optional-loop execution.
- `case` line body extraction uses a reflective fallback to remain compatible across SDK versions.

## SDK facts

- `IWithStatement` is public from the SDK 12 floor on. A bare member in the body of a `with` binds with the `with` value as its `Instance`, so the named-return check needs no `with` handling of its own.
- The AL SDK wraps a case's else clause in `IStatementList` (`BoundStatementList`), not `IBlockStatement`, so both shapes must be traversed.
- `CompilationUtilities.GetEnumValues` (internal) is the only complete source of enum values: the public enum value lists omit values added by enum extensions. System options expose their values through the public `IContainerSymbol.GetMembers()`.
- The operation interfaces for conditional expressions differ per target framework, so the analyzer switches on `OperationKind` and reads the operands reflectively instead of naming the interface.
- Parenthesized expressions wrap their operand in a separate operation and must be unwrapped before the short-circuit rules apply.
- Bad-call and built-in identity facts (single-candidate bad calls keep the real symbol, built-in classes `Table`/`FieldRef` have `NavTypeKind.None`, bare `Error` is a static built-in on `Dialog`) are in `.claude/rules/symbol-resolution.md`.
- `Result[1]` binds as an `ITextIndexAccess` on a text and as an `IArrayElementReferenceExpression` on an array (both public since the SDK 12 floor). `GetSymbolSafe()` returns null for both, so the variable has to be read from `TextExpression` or `ArrayReference`; the two nest for `Result[1][1]`.
- `Clear(Result)` binds its argument through a conversion to the built-in's `var` parameter, as does a temporary record passed to a non-temporary `var Record`; unwrapping the argument is what makes both count as assignment.

## Runtime facts (verified on BC 29)

- A record return keeps filters and the current key only when the caller uses the call result directly (`GetLines(No).GetFilters()`) and the procedure sets them on the named return. `exit(LocalRec)` and a caller-side `Rec := GetLines(No)` are record assignments and keep only field values.
- `Rec.CopyFilters(GetLines(No))` and `Rec.Copy(GetLines(No))` fail with AL0130 because the argument is `var`.
- The same assignment applies to `temporary` record returns: the caller receives the current row, not the temporary table's rows. Passing filters or temporary data to the caller needs a `var` parameter, or `GetView`/`SetView` for filters.
- None of this changes PC0038's verdict, but it is why the rule must accept the named-return form without `exit` and must never push record returns towards `exit(LocalRec)`.

## Test notes

- Fixtures are gated with `SkipTestIfVersionIsTooLow`: an enum, table or page extension whose target is declared in the same module needs runtime `13.0`; the ternary conditional expression and `this` need `14.0`.
- The interface fixtures are gated with `RequireMinimumVersion("18.0", ...)` in separate `*Interface` test methods: interface method default bodies need runtime 18.0.
- Incomplete `Error`/`FieldError` calls are tested with a second fixture created with `ThrowsWhenInputDocumentContainsError = false`; those test methods are named `*InDocumentWithErrors`.
