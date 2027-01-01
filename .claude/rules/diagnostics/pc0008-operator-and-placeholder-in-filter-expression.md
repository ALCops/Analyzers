---
paths:
  - "src/ALCops.PlatformCop/**/OperatorAndPlaceholderInFilterExpression*"
  - "src/ALCops.PlatformCop.Test/Rules/OperatorAndPlaceholderInFilterExpression/**"
---

# PC0008: OperatorAndPlaceholderInFilterExpression

## Purpose

Detects a `SetFilter` filter expression that combines a placeholder (`%1`) with one of the operators `*`, `?` or `@`. The runtime does not substitute the placeholder in that case, so the literal text `%1` becomes part of the filter and the query silently returns the wrong records. Ships with `OperatorAndPlaceholderInFilterExpressionCodeFix`.

Registers `OperationAction` on `OperationKind.InvocationExpression`; main type `OperatorAndPlaceholderInFilterExpression`.

**References:** [Record.SetFilter](https://learn.microsoft.com/dynamics365/business-central/dev-itpro/developer/methods-auto/record/record-setfilter-method)

## Design decisions

| Decision | Rationale |
|---|---|
| Matched on the built-in method name, not on the `Table` class | `Query.SetFilter` has the same signature (column, filter, values) as the record method. The receiver is never read, so every receiver form binds the same way. |
| The second argument must be typed `String` | The filter parameter of the record and query method is a `String`. The second argument of `FieldRef.SetFilter` is a substitution value (`Joker`), where an operator and a placeholder are plain data. |
| Only a literal filter expression is read, with or without parentheses around it | A label, constant or concatenation would need value tracking. |
| The literal is read without its trivia (`ToString()`, not `GetText()`) | `SyntaxNode.GetText()` writes leading and trailing trivia, so the delimiters and text of a neighbouring comment would count as filter operators and placeholders. |
| Obsolete code is reported (no `IsObsolete()` check) | The published rule page documents the rule as not ignoring obsolete code: the filter is wrong at runtime either way. |

### Receiver-form verdicts

The CodeFix replaces only the argument list and keeps the receiver as written; a context marked "same path" goes through that code without a fixture of its own. Fixtures are in `HasDiagnostic/` and `HasFix/`.

| Form and context | Analyzer | Fixture | CodeFix |
|---|---|---|---|
| Named variable | ok | `SetFilter` | ok, `SetFilter` |
| `Rec` in table, tableextension | ok | `RecSelf`, `RecSelfInTableExtension` | ok, `RecSelf` (table) |
| Bare in table, tableextension | ok | `BareSelf`, `BareSelfInTableExtension` | fixed, `BareSelf`, `BareSelfWithoutSemicolon` (table) |
| `this` in table, tableextension | ok | `ThisSelf`, `ThisSelfInTableExtension` | ok, `ThisSelf` (table) |
| `this.SetFilter` on a field the tableextension itself declares | n/a, does not compile (AL0847) | none; `Rec` and bare are in the tableextension fixtures | n/a |
| `Rec` and bare in `TableNo` OnRun | ok | `OnRunRec`, `OnRunBareSelf` | ok, `OnRunRec`; bare fixed, `HasFixAll/TwoDocuments` |
| `Rec`, bare and `this.Rec` on a page | ok | `PageRec`, `PageBareSelf`, `PageThisRec` | bare fixed, `PageBareSelf`; others same path |
| `Rec` and bare in a pageextension (`this.Rec` does not compile, AL0847) | ok | `PageExtensionRec`, `PageExtensionBareSelf` | same path |
| `Rec`, bare and `this.Rec` on a report request page | ok | `RequestPageRec`, `RequestPageBareSelf`, `RequestPageThisRec` | same path |
| `Rec` and bare on an xmlport request page | ok | `XmlPortRequestPageRec`, `XmlPortRequestPageBareSelf` | same path |
| Report data item, named and bare | ok | `DataItemNamed`, `DataItemBareSelf` | same path |
| Reportextension, data item of the target and added data item | ok | `ReportExtension` | same path |
| Xmlport element, named (bare does not compile, AL0118) | ok | `XmlPortElement` | same path |
| Query variable | ok | `QueryVariable` | same path |
| Namespaced, fully qualified variable | ok | `Namespaced` | ok, `Namespaced` |
| `FieldRef`, literal passed as substitution value | fixed, no longer reported | `FieldRefValueArgument` (`NoDiagnostic/`) | n/a |
| `FieldRef`, literal passed as filter expression | known limitation | `FieldRefFilterArgument` (`NoDiagnostic/`) | n/a |
| Parenthesized literal, any nesting depth | fixed, now reported | `ParenthesizedLiteral`; valid shapes in `NoDiagnostic/ParenthesizedLiteral` | ok, `ParenthesizedLiteral`, `ParenthesizedLiteralNested`, `ParenthesizedLiteralWithComments` |
| Valid literal next to a comment with filter characters or a placeholder | fixed, no longer reported | `CommentBesideLiteral` (`NoDiagnostic/`) | n/a |
| User-defined `SetFilter` (named, bare, `this`) | by design, not reported | `UserDefinedProcedure`, `UserDefinedProcedureThisSelf` (`NoDiagnostic/`) | n/a |

## Deliberate non-reports

- A literal passed as a substitution value: `SetFilter(MyField, '%1', '*%1*')`.
- User-defined procedures named `SetFilter`: only `MethodKind == BuiltInMethod` invocations are candidates.

## Known issues

- `FieldRef.SetFilter('*%1*', MyValue)` is not reported, although it has the same substitution syntax. Its filter expression is the first argument, and the rule reads the second one only.
- A call without a substitution value (`SetFilter(MyField, '*%1*')`) is reported, although there is nothing to substitute. No fix is offered. `TestPage.Filter.SetFilter` never takes values and falls in the same category.

- The operator and the placeholder are matched across the whole literal, so `'%1|A*'` is reported although the placeholder sits in a term without a wildcard; whether the runtime substitutes per term is unverified (#901).

## Not pinned

- `TestPage.Filter.SetFilter(...)`: reported through the same type gate, no fixture yet.

## SDK facts

- `SyntaxNodeExtensions.GetIdentifierNameSyntax` returns null for a lone identifier, so it cannot name the method of a bare call.
- `SyntaxFactory` has no public `SeparatedList`. `SeparatedSyntaxList.RemoveAt` drops the separator after the node, or the one before it for the last node, and keeps the other separators with their trivia (same at 12.0 and 30.0, `SeparatedSyntaxList.cs`).

## CodeFix: OperatorAndPlaceholderInFilterExpressionCodeFix

| Decision | Rationale |
|---|---|
| Wraps the literal and all values in `StrSubstNo(...)` by moving the existing arguments and separators | Comments and line breaks between the arguments stay. The trivia after the last value moves behind the new closing parenthesis, or a line comment there would comment it out. |
| Locates the call through the argument list around the literal, without checking the method name | The analyzer already bound the method; a name check on syntax fails on bare and quoted method names. |
| Parentheses around the literal are kept, around the new call: `(StrSubstNo('*%1*', MyValue))` | Only the literal is replaced, so every token and comment the author wrote stays. Dropping the parentheses would mean relocating the comments attached to them. |
| Known limitation: wrapping can change the meaning of a value in a term without a wildcard | The whole expression is wrapped, so in `SetFilter(Name, '*%1*\|%2', A, B)` the value `B` is no longer passed as a value but inserted into the filter text, where `&`, `\|` or `..` in it is read as filter syntax. The developer has to review the values. |
| Not offered without a substitution value | `StrSubstNo` would have nothing to substitute. |
| Not offered when a directive sits inside the argument list | The new closing parenthesis could land in one branch of an `#if`. Directives around the statement are untouched. |

## Test notes

- Version gates: 14.0 for every `this` fixture; 13.0 for fixtures that extend a table, page or report declared in the same file.
- `HasFix` and `NoFix` assert the diagnostic at the markers first, because `TestCodeFix` fabricates one when the analyzer reports none.
