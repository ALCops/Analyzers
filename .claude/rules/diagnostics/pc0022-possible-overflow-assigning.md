---
paths:
  - "src/ALCops.PlatformCop/**/PossibleOverflowAssigning*"
  - "src/ALCops.PlatformCop.Test/Rules/PossibleOverflowAssigning/**"
---

# PC0022: PossibleOverflowAssigning

## Purpose

Reports values that may not fit their target where the outcome depends on the runtime value: text without a sufficient declared length (labels, computed text) reaching a shorter Text or Code target, and a BigInteger argument for an Integer primary key field in `Record.Get`. It extends CodeCop AA0139, which covers direct assignments only.

Registers `RegisterOperationAction` on `AssignmentStatement`, `ExitStatement` and `InvocationExpression`; main type `PossibleOverflowAssigning`.

**References:** [Discussion #711](https://github.com/ALCops/Analyzers/discussions/711)

## Design decisions

| Decision | Rationale |
|---|---|
| BigInteger to an Integer key in `Record.Get` is PC0022 (Warning), not PC0013 (Error) | Whether the value fits is only known at runtime, like unbounded text to `Code[10]`. PC0013 is for mismatches that are certain from the declarations, such as `Text[100]` to `Code[10]`. The compiler takes the same position: it has an implicit BigInteger to Integer conversion, and reports the narrowing as a Warning (AL0662, AL0663) in property expressions. |
| Numeric narrowing is limited to `Record.Get` | Microsoft widens table fields from Integer to BigInteger while the keys they refer to stay Integer, so these lookups are where the narrowing appears without the developer choosing it. Covering every numeric assignment was rejected as a much larger rule. |
| The type check runs before the length comparison | An Integer field has no text length, so the length path skips it. |
| A parenthesized value is reported like the bare value, also inside a concatenation; a parenthesized filter string or length argument (`CopyStr(MyText, 1, (10))`) is read like the bare one | Parentheses change neither a value nor its length. AA0139 does not look through them, so this is wider than Microsoft's rule. |
| `StrLen` of a text with a declared length, as the length of `CopyStr`, `PadStr` or `Substring`, counts as that declared length, parenthesized or not. Integer literals subtracted from `StrLen` or `MaxStrLen` lower that length, also in a chain | `StrLen` never returns more than the declared length of its argument, so `CopyStr(MyText, 1, StrLen(MyText10))` fits a `Code[10]`. Only the subtraction of an integer literal is read: it is the usual way to drop trailing characters or to leave room for an ellipsis (`CopyStr(MyText, 1, MaxStrLen(MyField) - 3) + '...'`), and a literal has no sign, so the value never goes up. Other operators and operands stay unbounded (`LengthFromStrLenWithOperator`, `LengthFromMaxStrLenWithOperator`). |
| The declared length of the source text caps the result of `CopyStr` and `Substring`, whatever the length argument is and also without one; it does not cap `PadStr` | `CopyStr(MyText5, 1, MyLength)` never returns more than 5 characters, while `PadStr` fills up to the length. The cap reads the declared length only, not a calculated one: `Format` is calculated as 0 and would silence the report. |
| An unbounded operand keeps a whole concatenation unbounded, so `'A' + MyText` is reported | Unbounded counts as `int.MaxValue`, so the lengths are added as `long` and limited to `int.MaxValue`. AA0139 adds them as `int`, where the sum wraps to a negative or small length and the value goes unreported, so this is wider than Microsoft's rule (`GetMethodConcatenationWithUnboundedText`, `ConcatenationWithSeveralUnboundedOperands`). |
| `StrLen` of an unbounded text and every other Integer call as the length count as unbounded and are reported when the source text does not cap the result; `MaxStrLen` is read as a length | The value of `Math.Min(10, StrLen(MyText))` or a helper function, also one named `StrLen`, is known at runtime only. AA0139 stays silent here because it sizes the wrong call, so this is wider than Microsoft's rule. Evaluating such calls was rejected: a caller that knows the limit can pass a literal or `MaxStrLen`. |

### Receiver-form verdicts

"RecordAccess" prefixes every analyzer fixture unless the full name is given; all are in `HasDiagnostic/`. Each one pins `Get`, `Validate`, `SetFilter` and a field assignment through the form, with a field of the same receiver as the value of `Validate` and `SetFilter`. The CopyStr column names fixtures in `HasFixCopyStr/`. The MaxLength fix edits the label declaration and does not read the receiver; `HasFixMaxLength/` pins it for a named variable, `Rec`, bare self and `this`.

| Form and context | Analyzer | Fixture | CopyStr fix | Fixture |
|---|---|---|---|---|
| Named variable | ok | `NamedVariable` | ok | `ValidateStatement`, `SetFilterNamedVariable` |
| Namespaced fully qualified variable | ok | `NamespacedQualifiedRecordVariable` | see Not pinned | |
| Element of a record array | ok | `ArrayElementNamedVariable` | ok | `ValidateArrayElementNamedVariable` |
| `with` statement | ok | `WithStatement` | see Not pinned | |
| `Rec` in a table | ok | `RecSelf` | ok | `ValidateRecSelf`, `SetFilterRecSelf`, `AssignmentRecSelf` |
| Bare self in a table | ok | `BareSelf` | ok | `ValidateBareSelf`, `SetFilterBareSelf`, `AssignmentBareSelf` |
| Bare self in a field trigger of a table | ok | in full: `BareSelfInFieldTrigger` (`Get` only) | see Not pinned | |
| `this` in a table | ok | `ThisSelf` | ok | `ValidateThisSelf`, `SetFilterThisSelf`, `AssignmentThisSelf` |
| Field argument written with its record (`X.Validate(X.Field, ...)`) | see Not pinned | | fixed for named, `Rec`, `this`; ok for a bare call | `ValidateQualifiedFieldNamedVariable`, `ValidateQualifiedFieldRecSelf`, `ValidateQualifiedFieldThisSelf`, `ValidateQualifiedFieldBareSelf` |
| `Rec`, bare self in a tableextension, base and extension field | ok | `RecSelfInTableExtension`, `BareSelfInTableExtension` | ok | `ValidateRecSelfInTableExtension`, `ValidateBareSelfInTableExtension`, `ValidateExtensionFieldRecSelfInTableExtension`, `ValidateExtensionFieldBareSelfInTableExtension` |
| `this` in a tableextension, base field | ok | `ThisSelfInTableExtension` | ok | `ValidateThisSelfInTableExtension` |
| `this` in a tableextension, extension field | n/a (AL0847, also as the field argument of `this.Validate`) | | n/a | |
| `Rec` in a `TableNo` codeunit `OnRun` | ok | `OnRunRec` | fixed (qualified field argument) | `ValidateOnRunRec` |
| Bare self in a `TableNo` codeunit `OnRun` | ok | `OnRunBareSelf` | see Not pinned | |
| `Rec`, bare self, `this.Rec` on a page | ok | `PageRec`, `PageBareSelf`, `PageThisRec` | ok | `ValidatePageRec`, `ValidatePageBareSelf`, `ValidatePageThisRec` |
| `Rec`, bare self on a pageextension | ok | `PageExtensionRec`, `PageExtensionBareSelf` | see Not pinned | |
| `this.Rec` on a pageextension | n/a (AL0847) | | n/a | |
| `Rec`, bare self, `this.Rec` on a report request page | ok | `RequestPageRec`, `RequestPageBareSelf`, `RequestPageThisRec` | see Not pinned | |
| Reportextension request page | n/a for `Rec` and bare field (AL0161, AL0118); a record variable takes the named variable path | | n/a | |
| Report data item trigger, named and bare | ok | `ReportDataItemNamed`, `ReportDataItemBareSelf` | see Not pinned | |
| Data item trigger in a reportextension, named and bare | ok | `ReportExtensionDataItemNamed`, `ReportExtensionDataItemBareSelf` | see Not pinned | |
| Xmlport table element, named | ok | `XmlportElementNamed` | see Not pinned | |
| Xmlport table element, bare call | n/a (AL0118) | | n/a | |
| Query column in `SetFilter`: query variable, bare call and `CurrQuery` | ok | `SetFilterQueryColumn`, `SetFilterQueryColumnBareSelf` (full names) | see Not pinned | |
| `FieldRef.SetFilter` | fixed, by design not reported | `SetFilterFieldRefFilterVariable` (full name, `NoDiagnostic/`) | n/a | |

Values that fit stay silent through `Rec`, bare self and `this`: `RecordAccessFittingValueRecSelf`, `RecordAccessFittingValueBareSelf`, `RecordAccessFittingValueThisSelf` (`NoDiagnostic/`).

**Not pinned:**

- Analyzer: the `Rec` of an xmlport request page (same `SourceTable` global as the report request page). The qualified field argument has no `HasDiagnostic/` fixture; the `HasFixCopyStr` test asserts the diagnostic at the marker before it applies the fix.
- CopyStr fix: a namespaced variable, `with`, bare self in a field trigger, `OnRun`, pageextension, request page, data item, xmlport element and query column. The fix copies the receiver as written, so these take the paths pinned above.

## Deliberate non-reports

- BigInteger to Integer in assignments, `exit`, `SetRange`, `SetFilter` and `Validate`.
- Decimal to Integer, everywhere including `Get`.
- Duration to Integer, and every other numeric narrowing besides BigInteger to Integer, in `Get`. PC0013 does not report them either. Only the BigInteger widening is a documented Microsoft migration path that Base App code relies on.
- BigInteger to an Option or Enum key in `Get`.
- A constant BigInteger argument within the Integer range (`10000L`): the value is known to fit. A constant outside the range is reported.
- Integer to a BigInteger key: widening always fits.
- `FieldRef.SetFilter`: its first argument is the filter expression, not a field, so there is no field length to compare with (`SetFilterFieldRefFilterVariable`).
- `CopyStr`, `PadStr` or `Substring` with `StrLen` of a text as the length, when the declared length of that text fits the target. Pinned in both folders for a named variable, parameter, return value, field and `Rec`, bare self and `this` in a table (`LengthFromStrLen*`); the length comes from the type of the argument, so the receiver is not read.
- `CopyStr` or `Substring` of a source text whose declared length fits the target, with or without a length argument (`LengthCappedBySourceText`, `SourceTextWithoutLengthArgument`).
- `IncStr` is sized as the declared length of its argument, matching AA0139, although the result is one character longer when the trailing number is all nines (`ITEM999999` becomes `ITEM1000000`), and the increment overload can add more. Reporting that case would flag every idiomatic `X := IncStr(X)` into a field of the same length, which is how the Base Application increments document numbers, batch names and template codes, number series included. The `CopyStr` fix would then truncate the number silently, which is worse than the loud runtime overflow; a `StrLen` guard with an explicit error is a design decision the developer has to take.

## Known issues

- Room reserved for a suffix of variable length is reported although it fits: in `CopyStr(MyText, 1, MaxStrLen(MyField) - StrLen(MySuffix)) + MySuffix` the subtracted value is not a literal, so the `CopyStr` counts as unbounded (`LengthFromMaxStrLenWithOperator`).
- A range check around the call does not silence the numeric report, because the rule does no flow analysis. Assigning to an Integer variable after the check does.

## SDK facts

- `PadStr` throws on a negative length and `BinaryOperationKind.IntegerSubtract` covers Integer and BigInteger operands (Microsoft Learn, `Text.PadStr`; verified against SDK 12.0.13.24028, `Expression.DeriveBinaryOperationKind`).
- `BigInteger` to `Integer` classifies as `ConversionKind.ImplicitNumericToSmaller` (verified against SDK 12.0.13.24028 in `../nav-sdk-source`, `Conversions.cs`, `ImplicitNumericToSmallerConversions`).
- `Record.Get` declares its key parameter as `Joker`, so the bound argument conversion is a Joker conversion and never `ImplicitNumericToSmaller`; the rule compares the operand type with the key field type instead of reading the conversion (verified against SDK 12.0.13.24028, `TableClassTypeSymbol.cs`).
- AL0662 and AL0663 are reported for property expressions only; they are absent at SDK 17.0.33.55542 and present at 18.0.41.39415 (`ErrorCode.cs`, `BoundPropertyExpressionFactory.cs`).
- AA0139 sizes `IncStr`, `DelChr`, `DelStr`, `ConvertStr`, `LowerCase` and `UpperCase` as the declared length of their first argument (`Rule139DoNotAssignToStringWithSmallerCapacity.cs` in `../nav-sdk-source`); this rule copies that table.
- `ITableTypeSymbol.PrimaryKey` is null when the compiler finds neither a declared key nor a field that can form one, such as `fields { }` (AL0366); the analyzer still runs on such a document (verified against SDK 12.0.13.24028, `TableTypeSymbol.GetPrimaryKey`).
- AA0139 overwrites the outer call with the call that computes the length, so `CopyStr(MyText, 1, StrLen(MyOtherText))` is sized from `StrLen` and stays silent there. This rule sizes the outer call, whose return type is unbounded, and reports it when `MyOtherText` has no declared length (`GetMethodLengthFromCall`, `GetMethodParenthesizedLengthFromCall`; `Rule139DoNotAssignToStringWithSmallerCapacity.cs`).
- A text built-in returns the same `String` type its text parameter takes, so a nested call (`UpperCase(DelChr(MyCode, '<>'))`) is not wrapped in a conversion, while a variable or field is. `TryGetLength` reads the declared length from the conversion only, so the nested call is sized by its own calculation (`NestedTextBuiltIns`, `ValidateNestedTextBuiltInsInConcatenation`).
- `StrLen`, `CopyStr` and `PadStr` are static built-ins and `Substring` is an instance built-in of the `Text` class, so the source text of `Substring` is the `Instance` of the call and not an argument (verified against SDK 12.0.13.24028, `TextClassTypeSymbol.cs`).
- `FieldRef.SetFilter(String, Value, ...)` shares its name with the `Table` and `Query` built-ins but takes no field (verified against SDK 12.0.13.24028, `FieldRefClassTypeSymbol.cs`).
- Parentheses bind as an `IParenthesizedExpression` that passes on the type and constant value of its operand (verified against SDK 12.0.13.24028, `Binder.BindParenthesizedExpression`).
- A literal with the `L` suffix is typed BigInteger whatever its value, and its constant value is a boxed `long` (verified against SDK 12.0.13.24028, `Lexer.cs`, `NavTypeExtensions.cs`, `Binder.BindLiteralConstant`).

## Test notes

- Version gates: 13.0 for the tableextension, pageextension and reportextension fixtures (target declared in the same file), 14.0 for every fixture that uses `this`.
- `GetMethodTableWithoutFields` does not compile and runs in `NoDiagnosticInDocumentWithErrors`, which also asserts that the analyzer does not throw.
- The `HasFix*` tests assert the diagnostic at the markers first, because `TestCodeFix` would create it when the analyzer reports none.

## CodeFix: PossibleOverflowAssigningApplyCopyStrCodeFixProvider

| Decision | Rationale |
|---|---|
| Not registered when the diagnostic carries the `NumericNarrowing` property | `CopyStr` works on text and AL has no counterpart that narrows a number; the remedy is a range check, which needs a developer decision for the out-of-range case. |
| `NumericNarrowing` and `KeyValue` are presence markers checked with a shared constant, not `CodeFixProperties` types | There is no value to parse, so the dual-defined record would add only ceremony. |
| Not registered for `Get` | The arguments are key values, so none of them names the field whose length `MaxStrLen` needs, and a truncated key silently looks up another record. Reading the length from the primary key was rejected for that second reason. |
| The value's direct container decides the shape, not the nearest ancestor of a kind | `Found := MyTable.Get(Value)` has an assignment above the value that is not its target. |
| `MaxStrLen` gets the field with the receiver as written, or the first argument unchanged when it already names its record | Keeps the author's receiver form. Comments, directives and line breaks are left out of the copy, also between its tokens, and stay at the original, so they are neither lost nor duplicated; a copied line comment would swallow the rest of the generated call. |
| `BatchFixer`, also for two values of one `SetFilter` call | Each fix replaces one argument, so the edits do not overlap (`HasFixAll/SetFilterTwoPlaceholders`). |
| `Get` is recognised by the `KeyValue` property the analyzer sets, not by the method name in the syntax | The analyzer has the bound method, while the identifier text keeps the quotes of `MyTable."Validate"(...)` and would lose the fix (`ValidateQuotedMethodName`, `SetFilterQuotedMethodName`). |

## CodeFix: PossibleOverflowAssigningAppendMaxLengthToLabelCodeFix

| Decision | Rationale |
|---|---|
| Registered only when the analyzer passes `TargetLength` and `HasMaxLengthProperty` = `true` | `MaxLength` applies to labels only, so numeric and other text reports never get this fix. |
