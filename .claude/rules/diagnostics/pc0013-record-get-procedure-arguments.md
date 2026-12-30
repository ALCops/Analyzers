---
paths:
  - "src/ALCops.PlatformCop/**/RecordGetProcedureArguments*"
  - "src/ALCops.PlatformCop.Test/Rules/RecordGetProcedureArguments/**"
---

# PC0013: RecordGetProcedureArguments

## Purpose

Reports `Record.Get` calls whose arguments do not match the primary key in number or type. A missing trailing argument silently becomes the default value and looks up the wrong record; an incompatible type fails at runtime.

Registers `RegisterOperationAction` on `InvocationExpression`; main type `RecordGetProcedureArguments`.

**References:** [Discussion #711](https://github.com/ALCops/Analyzers/discussions/711), [Record.Get method](https://learn.microsoft.com/dynamics365/business-central/dev-itpro/developer/methods-auto/record/record-get-method)

## Design decisions

| Decision | Rationale |
|---|---|
| Severity Error, for mismatches that are certain from the declarations: argument count, Enum type, incompatible type, declared text length | The call is wrong whatever the runtime values are. |
| Value-dependent narrowing is left to PC0022 (PossibleOverflowAssigning, Warning) | Whether a BigInteger fits an Integer key, or an unbounded Text fits a Code key, is only known at runtime. Reporting it as an Error was rejected because Microsoft widens Integer fields to BigInteger from runtime 18 and passes them to Integer keys in the Base Application. |

## Deliberate non-reports

- BigInteger to an Integer key: accepted here, reported by PC0022.
- A BigInteger constant outside the Integer range (`MyTable.Get(3000000000L)`): a PC0022 Warning like the non-constant case, not a PC0013 Error, although it never fits. PC0013 compares declared types and does not evaluate values; one constant special case would split that contract.
- Decimal to Integer and Duration to Integer: accepted, because those source types have no entry in `ImplicitConversions` and a type without an entry is compatible with every key type. PC0022 does not report them either.
- A single `RecordId` argument, and `Get()` or `Get('')` on a singleton (setup) table.

## SDK facts

- The compiler has implicit numeric narrowing conversions from BigInteger, Duration and Decimal to Integer (`ConversionKind.ImplicitNumericToSmaller`; verified against SDK 12.0.13.24028 in `../nav-sdk-source`, `Conversions.cs`, `ImplicitNumericToSmallerConversions`).
- `Record.Get` declares its key parameter as `Joker`, so the compiler does not check the argument types against the primary key (verified against SDK 12.0.13.24028, `TableClassTypeSymbol.cs`).
