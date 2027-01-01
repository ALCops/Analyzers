---
paths:
  - "src/ALCops.PlatformCop/**/SetRangeWithFilterOperators*"
  - "src/ALCops.PlatformCop.Test/Rules/SetRangeWithFilterOperators/**"
---

# PC0003: SetRangeWithFilterOperators

## Purpose

Flags `SetRange` calls on a record whose value arguments are string literals that contain a filter operator (`<`, `>`, `*`, `&`, `|`, `..`) or a `%1` placeholder. `SetRange` compares with the literal text, so the operators and placeholders have no effect; `SetFilter` is what the developer meant.

Registers `RegisterOperationAction` on `InvocationExpression`; matches the built-in method named `SetRange`.

## Design decisions

| Decision | Rationale |
|---|---|
| The receiver must resolve to a table through `GetReceiverTableType` | It covers every receiver form with one check and leaves out the same-named built-ins of `FieldRef` and `Query` |
| The whole call is the location, reported once per call | The method name and the literal are both part of the mistake, and one rename resolves an operator in either value argument |
| No object-kind gate, so extension objects are covered | The rule looks at calls, which every object with code can contain |

### Receiver-form verdicts

"Ok" and "fixed" both mean that the form is handled and the named fixture pins it. The `HasDiagnostic` fixtures carry the prefix `SetRange` unless named in full.

| Form | Analyzer | Fixture | CodeFix | `HasFix` fixture |
|---|---|---|---|---|
| Named variable | ok | `SetRangeWithFilterOperator` | ok | `ReplaceSetRangeWithSetFilter` |
| `Rec` in table | ok | `RecSelf` | ok | `ReplaceSetRangeWithSetFilterUsingRec` |
| Bare self in table | ok | `BareSelf` | fixed | `BareSelf` |
| Bare self in a field trigger of a table | ok | in full: `BareSelfInFieldTrigger` | same path, not pinned | |
| `this` in table | ok | `ThisSelf` | ok | `ThisSelf` |
| `Rec` in tableextension | ok | `RecSelfInTableExtension` | ok | `RecSelfInTableExtension` |
| Bare self in tableextension | ok | `BareSelfInTableExtension` | fixed | `BareSelfInTableExtension` |
| `this` in tableextension | ok | `ThisSelfInTableExtension` | ok | `ThisSelfInTableExtension` |
| `Rec` in `TableNo` codeunit `OnRun` | ok | `TableNoOnRunRec` | ok | `TableNoOnRunRec` |
| Bare in `TableNo` codeunit `OnRun` | ok | `TableNoOnRunBare` | fixed | `TableNoOnRunBare` |
| `Rec` on page, pageextension, request page | ok | `PageRec`, `PageExtensionRec`, `RequestPageRec` | ok | `PageRec`; others same path, not pinned |
| Bare on page, pageextension, request page | ok | `PageBare`, `PageExtensionBare`, `RequestPageBare` | fixed | `PageBare`; others same path, not pinned |
| `this.Rec` on page, request page | ok | `PageThisRec`, `RequestPageThisRec` | ok | `PageThisRec`; request page same path, not pinned |
| `this.Rec` in pageextension | n/a | does not compile (AL0847) | n/a | |
| `Rec` on xmlport request page | ok | `XmlPortRequestPageRec`; bare and `this.Rec` take the report request page path, not pinned | same path | not pinned |
| Named variable on reportextension request page | ok | `RequestPageNamedVariableInReportExtension` | same path | not pinned |
| `Rec` and bare on reportextension request page | n/a | do not compile (AL0161, AL0118) | n/a | |
| Report data item, named | ok | `DataItemNamed` | ok | `DataItemNamed` |
| Report data item, bare and nested bare | ok | `DataItemBare`, `DataItemNestedBare` | fixed | `DataItemBare` |
| Data item of the target report and added data item in reportextension | ok | `DataItemInReportExtension` | same path (bare: fixed) | not pinned |
| Query data item | n/a | a query has no data item triggers | n/a | |
| Xmlport table element, named | ok | `XmlPortElementNamed` | ok | `XmlPortElementNamed` |
| Xmlport table element, bare | n/a | does not compile (AL0118) | n/a | |
| Namespaced fully qualified type | ok | `NamespacedNamedVariable` | ok | `NamespacedNamedVariable` |
| `FieldRef` and `Query` variables | by design, not reported | `NoDiagnostic/SetRangeFieldRefVariable`, `NoDiagnostic/SetRangeQueryVariable` | n/a | |

## Deliberate non-reports

- `FieldRef.SetRange` and `Query.SetRange`: the rule covers record receivers only, although both types have a `SetFilter` too.
- User procedures named `SetRange`.
- Values that are not a literal at the call (variables, labels, concatenations): the text is not known there.
- Literals whose only filter syntax is `?`, `@` or `=` (`SetRange(Name, 'A?C')`, `SetRange(Name, '@john')`): these characters are common in ordinary data such as questions and e-mail addresses, so the checked set trades recall for precision.
- Obsolete code (`IsObsolete()`).

## Known issues

- A literal in which `&`, `*`, `<`, `>`, `|` or `..` is ordinary data is reported too: `SetRange(Description, 'R&D')` filters on exactly that text, and the fix turns it into a filter expression with another meaning. The literal does not show which of the two the developer meant.

## Test notes

- `HasFixAll/FromToCallUnchanged` pins the single report per call: `TestFixAll` compares the number of diagnostics with the number of markers, which `HasDiagnostic` (`SetRangeFilterOperatorInFromAndTo`) does not.
- `this` and `this.Rec` fixtures are gated on runtime 14.0, in `HasDiagnostic` and `HasFix`.
- Fixtures with a tableextension, pageextension or reportextension of a same-module object are gated on 13.0; the tableextension `this` fixtures fall under the 14.0 gate.
- `UserProcedureNamedSetRange` stays green when only the `BuiltInMethod` check is removed: the argument of a typed parameter is wrapped in a conversion, which the literal check rejects as well.

## CodeFix: SetRangeWithFilterOperatorsCodeFix

| Decision | Rationale |
|---|---|
| Replace only the method name node, not the invocation | The receiver, the arguments and every comment and directive around them stay as written, and all receiver forms share one path. Rebuilding the member access would drop comments next to the dot and the name |
| `WithTriviaFrom` on the new name | In a bare call the name is the first token of the statement and carries its indentation, comments and directives |
| `FindNode` with `getInnermostNodeForTie` | Without a semicolon (before `else` or `end`) the call and its statement have the same span, and the default returns the statement |
| No action for a call with a from and a to value (`SetRange(Field, 'A..B', 'C')`), single fix and Fix All alike | `SetFilter` reads the third argument as the value for `%1`, so the upper bound would silently disappear, and a from value that is not text may not compile. With `'<>%1'` as the second argument the third one is its substitution value, and the rename is what the developer meant |
| No action when the literal has a placeholder without a value (`SetRange(Field, '<>%1')`, `SetRange(Field, '%1\|%2', 'A')`) | The rename would produce a `SetFilter` call with an unfilled placeholder, and only the developer knows the missing value |
| No action when the node is not a call with a plain or member-access name | An action that changes nothing is worse than none |
| `WellKnownFixAllProviders.BatchFixer` | Each diagnostic replaces its own name node; no shared ancestor |
