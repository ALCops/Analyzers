---
paths:
  - "src/ALCops.LinterCop/**/PageStyleStringLiteral*"
  - "src/ALCops.LinterCop.Test/Rules/PageStyleStringLiteral/**"
---

# LC0086: PageStyleStringLiteral

## Purpose

Detects string literals that match `PageStyle` enum value names (e.g., `'Unfavorable'`, `'Standard'`, `'Attention'`) and suggests using the `PageStyle` datatype instead. String literals used for page styling lack IntelliSense, are prone to typos, and won't produce compile-time errors if misspelled.

Registers `SyntaxNodeAction` on `SyntaxKind.StringLiteralValue`; main type `PageStyleStringLiteral`.

**References:**
- [GitHub Issue #183](https://github.com/ALCops/Analyzers/issues/183) (false positive report)
- [GitHub Issue #522](https://github.com/ALCops/Analyzers/issues/522) (roadmap: flow analysis, CodeFix, cross-object tracing; deny contexts for arguments, comparisons, case labels and properties)
- [MS Docs: PageStyle Option](https://learn.microsoft.com/en-us/dynamics365/business-central/dev-itpro/developer/methods-auto/pagestyle/pagestyle-option)
- [BC.LinterCop LC0086 Wiki](https://github.com/StefanMaron/BusinessCentral.LinterCop/wiki/LC0086)
- [BC.LinterCop Discussion #805](https://github.com/StefanMaron/BusinessCentral.LinterCop/discussions/805)

## Design decisions

| Decision | Rationale |
|---|---|
| Same ID as BC.LinterCop; Category Design, Severity Warning | Migration compatibility; an actionable architectural smell (string vs typed enum), not a correctness issue. |
| Deny-list approach: scan every string literal and suppress known-safe contexts, instead of flow analysis from `StyleExpr` | Tracing `StyleExpr = myVar` back to `myVar := 'Standard'` across triggers, methods and objects has PC0030-level complexity; BC.LinterCop does not do it either. Flow analysis and cross-object tracing were considered and declined. |
| One policy for every `PageStyle` value; no separate tier for ambiguous words (`None`, `Standard`, `Strong`), no variable-name or method-name heuristics | A developer must be able to predict from the syntax alone whether a literal is reported. A name heuristic or a per-value tier makes the same line flip with a rename. |
| Deny every method argument, comparison operand, case label and property value, not only the Record/RecordRef/FieldRef subset | In the Base App the matching literals in these positions are test expectations (`Assert.AreEqual('Strong', ...)`), HTTP header values (`'x-ms-file-attributes', 'None'`), telemetry text, filter values and field descriptions (`Description = 'Standard'`). A literal passed into or compared against something is data the caller does not style itself; a style value reaches `StyleExpr` through an assignment or an `exit`. |
| Case-sensitive (`StringComparer.Ordinal`) matching: only PascalCase spellings are flagged | `'STANDARD'` and `'standard'` are data constants, not style values ([#183](https://github.com/ALCops/Analyzers/issues/183)). |
| Local `Lazy<ImmutableDictionary>` built from `Enum.GetNames(typeof(StyleKind))` instead of `EnumProvider.StyleKind.CanonicalNames` | Every `CanonicalNames` dictionary in `EnumProvider` is `OrdinalIgnoreCase` by design and must not be used here. |
| Syntax-only deny checks run before the one semantic check (`IsWritingToTableField`) | The style-name lookup filters almost every literal; the ancestor and parent-kind checks are cheaper than `GetSymbolInfo`. |
| No CodeFix | Replacing `'Unfavorable'` with `Format(PageStyle::Unfavorable)` keeps the string variable; the real fix is retyping the variable to `PageStyle`, which touches its declaration and every reader. Declined. |
| Version gate `Fall2024OrGreater` | The `PageStyle` datatype did not exist before BC25. |

### Receiver-form verdicts

The receiver matters only for the table-field check (`IsWritingToTableField`). A literal in the argument list of a record method or a user procedure is denied by its syntax position, whatever the receiver; the `MethodArgument*` fixtures cover `SetRange` and a table procedure together, while the pre-existing named-variable fixtures cover `SetRange`/`SetFilter` (`RecordMethodInvocation`) and codeunit or local procedures (`MethodArgument`) separately.

| Form and context | Write to a field of the table | Write to a field declared in a tableextension | Method argument |
|---|---|---|---|
| Named variable | ok, `AssignToTableField`, `AssignToTableFieldLocal` | fixed, `TableExtensionFieldWriteNamedVariable` | ok, `RecordMethodInvocation`, `MethodArgument` |
| `Rec` in a table | ok, `TableFieldWriteRecSelf` | n/a, the table does not see the field | ok, `MethodArgumentRecSelf` |
| Bare self in a table | ok, `TableFieldWriteBareSelf` | n/a, same reason | ok, `SetRangeArgumentBareSelf`, `MethodArgumentBareSelf` |
| `this` in a table | ok, `TableFieldWriteThisSelf` | n/a, same reason | ok, `SetRangeArgumentThisSelf`, `MethodArgumentThisSelf` |
| `Rec` in a tableextension | ok, `TableFieldWriteRecSelfInTableExtension` | fixed, `TableExtensionFieldWriteRecSelf` | ok, `MethodArgumentInTableExtension` |
| Bare self in a tableextension | ok, `TableFieldWriteBareSelfInTableExtension` | fixed, `TableExtensionFieldWriteBareSelf` | ok, `MethodArgumentInTableExtension` |
| `this` in a tableextension | ok, `TableFieldWriteThisSelfInTableExtension` | n/a, does not compile (AL0847) | ok, `MethodArgumentInTableExtension` |
| `Rec` in `OnRun` of a `TableNo` codeunit | ok, `TableFieldWriteOnRunRec` | fixed, `TableExtensionFieldWriteOnRunRec` | ok, `MethodArgumentOnRunRec` |
| Bare self in `OnRun` | ok, `TableFieldWriteOnRunBareSelf` | fixed, same path, not pinned | ok, `MethodArgumentOnRunBareSelf` |
| Page: `Rec` | ok, `AssignToTableFieldRec` | fixed, `TableExtensionFieldWritePageRec` | ok, `MethodArgumentPageRec` |
| Page: bare self | ok, `TableFieldWritePageBareSelf` | fixed, same path, not pinned | ok, `MethodArgumentPageBareSelf` |
| Page: `this.Rec` | ok, `TableFieldWritePageThisRec` | fixed, same path, not pinned | ok, `MethodArgumentPageThisRec` |
| Pageextension: `Rec`, bare (`this.Rec` does not compile, AL0847) | ok, `TableFieldWritePageExtensionRec` | fixed, same path, not pinned | ok, `MethodArgumentPageExtensionRec` |
| Report request page: `Rec`, bare, `this.Rec` | ok, `TableFieldWriteRequestPageRec` | fixed, same path, not pinned | ok, `MethodArgumentRequestPageRec` |
| Xmlport request page: `Rec`, bare, `this.Rec` | ok, `TableFieldWriteXmlportRequestPageRec` | fixed, same path, not pinned | ok, `MethodArgumentXmlportRequestPageRec` |
| Report data item: named, bare | ok, `TableFieldWriteReportDataItem` | fixed, `TableExtensionFieldWriteReportDataItem` | ok, `MethodArgumentReportDataItem` |
| Reportextension: target data item, added data item, record variable on the request page (`Rec` and bare do not compile there) | ok, `TableFieldWriteReportExtension` | fixed, same path, not pinned | same path, not pinned |
| Query data item | n/a, a query data item has no triggers | n/a | n/a |
| Xmlport table element: named (bare does not compile, AL0118) | ok, `TableFieldWriteXmlportElement` | fixed, `TableExtensionFieldWriteXmlportElement` | ok, `MethodArgumentXmlportElement` |
| Namespaced, fully qualified variable | ok, `TableFieldWriteNamespaced` | fixed, same path, not pinned | ok, `MethodArgumentNamespaced` |

The verdicts hold for a compound assignment (`+=`) too, because the field check reads the target of either statement and ignores the operator. Pinned for the forms that bind differently: `TableFieldCompoundAssignmentNamedVariable`, `TableFieldCompoundAssignmentRecSelf`, `TableFieldCompoundAssignmentBareSelf`, `TableFieldCompoundAssignmentThisSelf`, `TableFieldCompoundAssignmentInTableExtension` (fields of the table and of the extension), `TableFieldCompoundAssignmentOnRun`, `TableFieldCompoundAssignmentPage`, `TableFieldCompoundAssignmentPageExtension`, `TableFieldCompoundAssignmentReportDataItem` and `TableFieldCompoundAssignmentNamespaced`. The same statement on a variable stays reported (`CompoundAssignmentToVariable`).

Reported in every form: a setter call in assignment syntax (`SetterCallPropertySyntaxBareSelf`, `SetterCallPropertySyntaxNamedVariable`, `SetterCallPropertySyntaxThisSelf`; see Known issues) and an assignment to an object's global variable through `this` (`GlobalVariableWriteThisSelf`).

## Deliberate non-reports

- Every property value (`Caption`, `OptionCaption`, `Description`, `ToolTip`, a direct `StyleExpr = 'Standard'`, ...): user-facing text or data; for `StyleExpr` the fix is the property value type, not the literal.
- Arguments of any method call, built-in or user-defined (`SetRange(Field, 'None')`, `StrSubstNo('%1', 'Standard')`, `Assert.AreEqual('Strong', ...)`), and attribute arguments (`[EventSubscriber(..., 'Strong', ...)]`).
- Case labels, including ranges (`'None':`, `'A'..'Z':`). A literal in the case line's statement is still reported.
- Operands of `=`, `<>`, `<`, `<=`, `>`, `>=` and elements of an `in [...]` list, including parenthesized operands, ranges and the branches of a ternary (`MyText = (IsOverdue ? 'Unfavorable' : 'Standard')`).
- Literals inside Enum and EnumValue symbols: identifiers and captions, not style expressions.
- Unlocked labels and unlocked report labels: translatable text (the text of locked ones is flagged).
- Other literals of any label or report label, such as `Comment = 'Standard'`: notes for translators, not the label's value.
- Multilanguage text without a `Locked` option: `TextConst ENU = '...'` and the legacy `label(Name; ENU = '...')` report label.
- Assignments to table fields (`MyRecord.MyField := 'Standard'` and `MyRecord.MyField += 'Standard'`, in every receiver form, for fields of the table and of its tableextensions): data writes, not styling.
- Non-PascalCase spellings (`'STANDARD'`, `'standard'`) and obsolete symbols.

Still reported: plain or compound assignment to a non-field variable (including array elements and the branches of a ternary on the right-hand side), `exit('...')`, and the text of locked labels and locked report labels.

## Known issues

- A locked label like `Label 'Standard', Locked = true` that genuinely stores data is still flagged. Per BC.LinterCop discussion #805 these are rare enough that `#pragma warning disable LC0086` is the accepted resolution.
- A style passed through a helper parameter (`SetStyle('Unfavorable')`) is no longer reported, because every argument is denied. Accepted: telling a style parameter from a data parameter needs the name heuristics or cross-method tracing this rule declines.
- A one-parameter procedure called in assignment syntax (`SetStyle := 'Standard'`, `MyHelper.SetStyle := 'Standard'`, `this.SetStyle := 'Standard'`) is reported, while `SetStyle('Standard')` is not. The literal has no `ArgumentList`, so by syntax it is an assignment to a non-field target. The current behaviour is pinned.

## SDK facts

- No `PropertyValueSyntax` subclass contains statements or blocks, so a `Property` ancestor never swallows code in a trigger body; label variable declarations sit under `VariableDeclaration`, not `Property`. `Caption = 'x', Locked = true` is a `LabelPropertyValueSyntax` under the `PropertySyntax`. Verified against SDK 30.0 in `../nav-sdk-source` (`Microsoft.Dynamics.Nav.CodeAnalysis.Syntax/*PropertyValueSyntax.cs`).
- `ReportLabelSyntax.Label` is a `LabelSyntax` of kind `Label` (`ObjectParser.ParseReportLabel`), so the label check covers report labels without a separate kind. `LabelSyntax.LabelText` (present at `ns2.0 12.0`) is the label's own text; `Comment`, `MaxLength` and `Locked` sit in `LabelSyntax.Properties`.
- `TextConstDataTypeSyntax.Multilanguage`, the legacy `ReportLabelMultilanguage` report label and multilanguage property values all parse through `ParseCommaSeparatedIdentifierEqualsStringList` (language code = text pairs, no `Locked` option), so one `CommaSeparatedIdentifierEqualsStringList` ancestor check covers TextConst and the legacy label. Both forms still compile in the test harness. Attribute arguments sit in an `AttributeArgumentList`, not an `ArgumentList`.
- Call arguments sit in an `ArgumentList`; `exit(...)` is an `ExitStatementSyntax` with its own parenthesis tokens and no `ArgumentList`, and `in [...]` uses a `BracketedArgumentList`.
- A code literal is wrapped in a `LiteralExpression`, and any parentheses around it in a `ParenthesizedExpression`; a case range is a `RangeExpression` (a `BinaryExpressionSyntax`). `CaseLineSyntax.Expressions` are its direct children, while its `Statement` wraps any literal in a statement node, so a `CaseLine` parent identifies a case value.
- `SyntaxKind.ConditionalExpression` (the ternary) first appears in the 14.0 SDK (`v14.0.16.22338-prerelease`; absent at the `ns2.0 12.0` floor), so `EnumProvider` resolves it to `SyntaxKind.None` on older SDKs and the check guards with `!= default`. `ConditionalExpressionSyntax` cannot be referenced on netstandard2.1; the condition is told apart from the branches by `SpanStart`, because the condition is the first child and starts where the ternary starts.

- `IFieldSymbol` is implemented only for fields of tables and tableextensions (`FieldSymbol` and its subclasses, same at the 12.0 floor), so the symbol alone identifies a table field. `ContainingType` is the declaring object: `NavTypeKind.Record` for a table, `NavTypeKind.TableExtension` for a tableextension.
- A compound assignment parses to `CompoundAssignmentStatementSyntax`, a sibling of `AssignmentStatementSyntax` with its own `SyntaxKind` and no shared base below `StatementSyntax`, so a syntax check for the plain kind never sees it (same at the 12.0 floor). `+=` is the only compound operator that compiles with a text operand; `-=`, `*=` and `/=` are AL0175.
- `GetSymbolInfo` returns no symbol for the target of a setter call in assignment syntax (`symbol-resolution.md`, Property-style setter calls), so such a target never counts as a field.
- In a tableextension, `this` cannot reach a field or variable the extension itself declares (AL0847), while its procedures compile as `this.MyProc()` and `this.MyProc := Value`; the call without parentheses (`this.MyProc;`) is AL0847 again. `Binder.BindMemberOfType` runs `ReportDiagnosticsIfNotInSameContainer` on the `ExpressionSymbol` of the bound member, which is null for the method group of an invoked call and of a setter target, but set once a call without parentheses is bound as an invocation. Confirmed by compiling each form on SDK 18.0.41 (net10.0) and 16.0.27 (net8.0).

## Test notes

- Fixtures are gated with `RequireMinimumVersion("14.0")` (no `PageStyle` datatype below that). That method-level gate also covers the `this` fixtures (14.0) and the extension fixtures whose target is declared in the same file (13.0), so they carry no gate of their own.
- No compiling fixture puts a string literal directly in a ternary's condition: the condition must be Boolean, so a text literal or a style-producing ternary there is a compile error. The condition side is pinned indirectly: a literal compared inside the condition is denied as a comparison operand while the branches are still reported.
