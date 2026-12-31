---
paths:
  - "src/ALCops.FormattingCop/**/UseParenthesisForFunctionCall*"
  - "src/ALCops.FormattingCop.Test/Rules/UseParenthesisForFunctionCall/**"
---

# FC0003: UseParenthesisForFunctionCall

## Purpose

Detects a call to a built-in method without arguments that is written without parentheses (`Customer.Reset;`, `x := Today;`) and recommends the explicit call form (`Customer.Reset();`). Without the parentheses a method call reads like a field or variable access. A CodeFix adds the parentheses. This is the ALCops counterpart of CodeCop AA0008.

Registers `RegisterOperationAction` on `OperationKind.InvocationExpression`; main type `UseParenthesisForFunctionCall`.

## Design decisions

| Decision | Rationale |
|---|---|
| Built-in methods only (`MethodKind.BuiltInMethod`), zero arguments, last token of the invocation syntax is not `)` | The binder already resolved the call, so the operation tells a parameterless method call apart from a field or variable of the same name. The token test is what distinguishes `Reset` from `Reset()`. |
| Report on the whole invocation syntax (`Customer.Reset`, `Today`) | It is the node the fix replaces and the natural fixable span. |

### Receiver-form verdicts

The analyzer never reads `Instance`: it reports the invocation syntax whatever the receiver is, so every form binds and reports the same way. The fix sees two shapes only, the lone identifier (bare) and the member access (every other form). Code fix cases are pinned in a table and share that path in the other contexts.

| Form and context | Analyzer | Pinned by | CodeFix |
|---|---|---|---|
| Named variable | ok | `RecordCallNamedVariable`, `NoBrackets` | fixed, same path (`TableCaption`) |
| `Rec` in a table | ok | `RecordCallRecSelf` | fixed (`RecordCallRecSelf`, `RecSelf*`) |
| Bare self in a table | ok | `RecordCallBareSelf` | fixed (`RecordCallBareSelf`, `BareSelf*`) |
| `this` in a table | ok | `RecordCallThisSelf` | fixed (`RecordCallThisSelf`, `ThisSelfBeforeLineComment`) |
| `Rec`, bare and `this` in a tableextension | ok | `RecordCall{Rec,Bare,This}SelfInTableExtension` | same path |
| `Rec` and bare in `OnRun` of a `TableNo` codeunit | ok | `RecordCallOnRunRec`, `RecordCallOnRunBare` | same path |
| `Rec`, bare and `this.Rec` on a page | ok | `RecordCallPage{Rec,Bare,ThisRec}` | same path |
| `Rec` and bare in a pageextension | ok | `RecordCallPageExtension{Rec,Bare}` | same path |
| `this.Rec` in a pageextension | n/a, does not compile (AL0847) | | |
| `Rec`, bare and `this.Rec` in a report request page | ok | `RecordCallRequestPage{Rec,Bare,ThisRec}` | same path |
| Request page of an xmlport | same path as the report request page, not pinned | | same path |
| Named variable and target data item in a reportextension request page | ok | `RecordCallReportExtensionRequestPageNamed` | same path |
| `Rec` and bare in a reportextension request page | n/a, does not compile (AL0161 for `Rec`, AL0118 bare) | | |
| Report data item trigger, named, bare and nested bare | ok | `RecordCallDataItem{Named,Bare,NestedBare}` | same path |
| Query data item | n/a, a query data item has no triggers | | |
| Xmlport table element, named | ok | `RecordCallXmlportElementNamed` | same path |
| Xmlport table element, bare | n/a, does not compile (AL0118) | | |
| Namespaced, fully qualified record type | ok | `RecordCallNamespaced` | same path |
| User procedure without parentheses (bare, `Rec`, `this`, named) | by design, not reported | `UserProcedure{BareSelf,RecSelf,ThisSelf,NamedVariable}` | |

## Deliberate non-reports

- An invocation whose parent is an `OptionAccessExpression` (`IsolationLevel::UpdLock`, `TextEncoding::Windows`): the option type name binds like a call but is not one.
- Calls with arguments, which always carry parentheses, and user-defined procedures.

## Known issues

- An editor "Fix All in Project" run was reported to corrupt code: `Customer.Reset()();`, plus `()` inserted one line below at the column where `Reset` ends (`Customer.SetCu()rrentKey`). Neither the Project-scope FixAll tests (workspace apply and host text-edit replay, including the re-parsed diff base) nor a manual run in VS Code reproduce it. An edit computed for one line that lands on the next line at the same column points at drift between the editor buffer and the server's workspace snapshot, not at the fix or the BatchFixer merge, which would shift offsets by multiples of the inserted `()`. The harness cannot model that drift.

## SDK facts

- At Project and Workspace scope the editor host's FixAll uses an eager diagnostic provider. It re-runs the analyzers that support the fixable ids over the whole project compilation, and the fix-all state carries only the fixer's own diagnostic ids. At Document scope it uses the diagnostics already computed for the document. (verified against SDK 30.0.44 in `../nav-sdk-source`, `CodeFixService.cs`)
- The host does not apply a FixAll result to its workspace. It diffs each changed document against the original solution snapshot with `Document.GetTextChangesAsync`, converts each change to a line/character range of the original text, and sends all edits of a file in one batch. (verified against SDK 30.0.44 in `../nav-sdk-source`, `RunCodeActionCommandHandler.cs`)
- CodeCop AA0008 (`Fix0008UseParenthesisForFunctionCallCodeFixProvider`) shares the basis of this fix: `SyntaxFactory.InvocationExpression` around the `MemberAccessExpression`, or around a new `IdentifierName` with the original trivia, merged by `WellKnownFixAllProviders.BatchFixer`. It differs in two points: it wraps the member access with its trailing trivia still attached, so the parentheses land after a trailing comment, and it calls `FindNode(span)` without `getInnermostNodeForTie`, so a call statement without a semicolon resolves to the `ExpressionStatement`. This fix handles both. (verified against SDK 30.0.47 in `../nav-sdk-source`)

## Test notes

- The `#region` fixtures are indented the way the code action cleanup leaves them: the formatter re-indents a `#region` or `#endregion` line next to the edit, and leaves `#if` and `#pragma` at column 0.
- Version gates: 13.0 for the fixtures that extend a table, page or report declared in the same file, 14.0 for every fixture that uses `this`.
- The FixAll fixtures declare `table 50100 Customer` and `table 50101 Vendor` with a `"No."` field so that `SetCurrentKey("No.")` compiles; the harness has no Base App symbols.

## CodeFix: UseParenthesisForFunctionCallCodeFix

| Decision | Rationale |
|---|---|
| `IdentifierName` becomes `InvocationExpression(IdentifierName(value))` with the trivia of the original node; `MemberAccessExpression` becomes `InvocationExpression(memberAccess)` with the trailing trivia moved behind the parentheses; any other node is left unchanged | Each case is one `ReplaceNode`, which keeps the single fix and the BatchFixer merge independent per diagnostic. |
| The invocation is built from the member access without its trailing trivia and takes the trivia of the original node | The trailing trivia belongs to the last token of the member access, so wrapping the node as is would put `()` behind a trailing line comment. Pinned by `{RecSelf,ThisSelf}BeforeLineComment` and `RecSelfBeforeBlockComment`. |
| `FindNode` with `getInnermostNodeForTie: true` | A call statement without a semicolon (before `else` or `end`) has the same span as its `ExpressionStatement`. Resolving the tie to the innermost node returns the call, so such a statement gets the fix. Pinned by `{RecSelf,BareSelf}{BeforeElse,BeforeEnd}`. |
| Directives around the call are kept, no bail-out | A directive before the call is leading trivia of its first token, which the edit keeps; one after the call is leading trivia of the next token, outside the edited node. Pinned by `{RecSelf,BareSelf}{Condition,Statement}In{ActiveIf,InactiveIf,Pragma,Region}`. |
| `WellKnownFixAllProviders.BatchFixer` | The edits of different diagnostics never share an ancestor node, so the default merge is enough. FixAll is pinned by the test class at Document scope (`HasFixAll`) and at Project scope across two documents (`HasFixAllInProject`, `HasFixAllInProjectOnReparsedText`). |
