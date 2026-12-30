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

## Deliberate non-reports

- BigInteger to Integer in assignments, `exit`, `SetRange`, `SetFilter` and `Validate`.
- Decimal to Integer, everywhere including `Get`.
- Duration to Integer, and every other numeric narrowing besides BigInteger to Integer, in `Get`. PC0013 does not report them either. Only the BigInteger widening is a documented Microsoft migration path that Base App code relies on.
- BigInteger to an Option or Enum key in `Get`.
- A constant BigInteger argument within the Integer range (`10000L`): the value is known to fit. A constant outside the range is reported.
- Integer to a BigInteger key: widening always fits.
- `IncStr` is sized as the declared length of its argument, matching AA0139, although the result is one character longer when the trailing number is all nines (`ITEM999999` becomes `ITEM1000000`), and the increment overload can add more. Reporting that case would flag every idiomatic `X := IncStr(X)` into a field of the same length, which is how the Base Application increments document numbers, batch names and template codes, number series included. The `CopyStr` fix would then truncate the number silently, which is worse than the loud runtime overflow; a `StrLen` guard with an explicit error is a design decision the developer has to take.

## Known issues

- A range check around the call does not silence the numeric report, because the rule does no flow analysis. Assigning to an Integer variable after the check does.

## SDK facts

- `BigInteger` to `Integer` classifies as `ConversionKind.ImplicitNumericToSmaller` (verified against SDK 12.0.13.24028 in `../nav-sdk-source`, `Conversions.cs`, `ImplicitNumericToSmallerConversions`).
- `Record.Get` declares its key parameter as `Joker`, so the bound argument conversion is a Joker conversion and never `ImplicitNumericToSmaller`; the rule compares the operand type with the key field type instead of reading the conversion (verified against SDK 12.0.13.24028, `TableClassTypeSymbol.cs`).
- AL0662 and AL0663 are reported for property expressions only; they are absent at SDK 17.0.33.55542 and present at 18.0.41.39415 (`ErrorCode.cs`, `BoundPropertyExpressionFactory.cs`).
- AA0139 sizes `IncStr`, `DelChr`, `DelStr`, `ConvertStr`, `LowerCase` and `UpperCase` as the declared length of their first argument (`Rule139DoNotAssignToStringWithSmallerCapacity.cs` in `../nav-sdk-source`); this rule copies that table.
- A literal with the `L` suffix is typed BigInteger whatever its value, and its constant value is a boxed `long` (verified against SDK 12.0.13.24028, `Lexer.cs`, `NavTypeExtensions.cs`, `Binder.BindLiteralConstant`).

## CodeFix: PossibleOverflowAssigningApplyCopyStrCodeFixProvider

| Decision | Rationale |
|---|---|
| Not registered when the diagnostic carries the `NumericNarrowing` property | `CopyStr` works on text and AL has no counterpart that narrows a number; the remedy is a range check, which needs a developer decision for the out-of-range case. |
| The property is a presence marker checked with a shared constant, not a `CodeFixProperties` type | There is no value to parse, so the dual-defined record would add only ceremony. |

## CodeFix: PossibleOverflowAssigningAppendMaxLengthToLabelCodeFix

| Decision | Rationale |
|---|---|
| Registered only when the analyzer passes `TargetLength` and `HasMaxLengthProperty` = `true` | `MaxLength` applies to labels only, so numeric and other text reports never get this fix. |
