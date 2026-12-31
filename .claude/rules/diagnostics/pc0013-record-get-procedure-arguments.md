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
| The receiver table comes from `GetReceiverTableType` | It covers every receiver form with one check, and leaves out the same-named built-ins of `List`, `Dictionary`, `JsonObject`, `RecordRef` and `IsolatedStorage`. |
| An option member argument (`"Document Type"::Order`) is matched on its table (symbol) and field (name), not on the variable it is read from | The member is a constant of the field's type, so `MyTable.Get(Rec."Document Type"::Order, ...)` is as correct as naming the same variable twice. All receiver forms of the field resolve to the same table symbol. |
| No object-kind gate, so extension objects are covered | The rule looks at calls, which every object with code can contain. |

### Receiver-form verdicts

"Ok" means that the form is handled and the named fixtures pin it. The method column is the receiver of `Get` (`HasDiagnostic`, prefix `Get` unless named in full); the option column is the receiver of the field in an option member argument (`NoDiagnostic`, prefix `OptionArgument` unless named in full).

| Form | `Get` receiver | Fixture | Option argument | Fixture |
|---|---|---|---|---|
| Named variable | ok | `RecordGetLocalVariable`, `RecordGetGlobalVariable`, `RecordGetParameter`, `RecordGetReturnValue` | ok | `RecordGetOptionMemberAccessMatchesPrimaryKey`; temporary and array variables: `OtherVariable` |
| `Rec` in table | ok | `RecSelf` | ok | `RecSelf` |
| Bare self in table | ok | `BareSelf` | ok | `BareSelf` |
| `this` in table | ok | `ThisSelf` | ok | `ThisSelf` |
| `Rec` in tableextension | ok | `RecSelfInTableExtension` | ok | `RecSelfInTableExtension` |
| Bare self in tableextension | ok | `BareSelfInTableExtension` | ok | `BareSelfInTableExtension` |
| `this` in tableextension | ok | `ThisSelfInTableExtension` | ok | `ThisSelfInTableExtension` |
| `Rec` or bare field passed to a named variable of the same table | n/a | | ok | `SelfForNamedVariable`, `SelfForNamedVariableInTableExtension` |
| `Rec` in `TableNo` codeunit `OnRun` | ok | `TableNoOnRunRec` | ok | `TableNoOnRunRec` |
| Bare in `TableNo` codeunit `OnRun` | ok | `TableNoOnRunBare` | ok | `TableNoOnRunBare` |
| `Rec` on page, pageextension, request page | ok | `PageRec`, `PageExtensionRec`, `RequestPageRec` | ok | same names |
| Bare on page, pageextension, request page | ok | `PageBare`, `PageExtensionBare`, `RequestPageBare` | ok | same names |
| `this.Rec` on page, request page | ok | `PageThisRec`, `RequestPageThisRec` | ok | same names |
| `this.Rec` in pageextension | n/a | does not compile (AL0847) | n/a | |
| `Rec` on xmlport request page | ok | `XmlPortRequestPageRec`; bare and `this.Rec` take the report request page path, not pinned | ok | `XmlPortRequestPageRec` |
| Named variable on reportextension request page | ok | `RequestPageNamedVariableInReportExtension` | ok | same name |
| `Rec` and bare on reportextension request page | n/a | do not compile (AL0161, AL0118) | n/a | |
| Report data item, named | ok | `DataItemNamed`, `RecordGetReportDataItem` | ok | `DataItemNamed` |
| Report data item, bare and nested bare | ok | `DataItemBare`, `DataItemNestedBare` | ok | same names |
| Data item of the target report and added data item in reportextension, named and bare | ok | `DataItemInReportExtension` | ok | same name |
| Query data item | n/a | a query has no data item triggers | n/a | |
| Xmlport table element, named | ok | `XmlPortElementNamed`, `RecordGetXmlPortTableElement` | ok | `XmlPortElementNamed` |
| Xmlport table element, bare | n/a | does not compile (AL0118) | n/a | |
| Call without parentheses (`Get;`), named, `Rec` and bare | ok | `WithoutParentheses` | n/a | |
| Namespaced fully qualified type | ok | `NamespacedNamedVariable` | ok | `NamespacedNamedVariable` |
| Table without a `keys` section | ok | `ImplicitPrimaryKey` | n/a | |

An option member of the wrong field is reported in every self form: `OptionArgumentOtherField{RecSelf,BareSelf,ThisSelf}` in a table and a tableextension, `OptionArgumentExtensionField{RecSelf,BareSelf}` for a field the tableextension declares (`this` does not compile there, AL0847), and `OptionArgumentCrossTableSelf` for a field of another table.

## Deliberate non-reports

- BigInteger to an Integer key: accepted here, reported by PC0022.
- A BigInteger constant outside the Integer range (`MyTable.Get(3000000000L)`): a PC0022 Warning like the non-constant case, not a PC0013 Error, although it never fits. PC0013 compares declared types and does not evaluate values; one constant special case would split that contract.
- Decimal to Integer and Duration to Integer: accepted, because those source types have no entry in `ImplicitConversions` and a type without an entry is compatible with every key type. PC0022 does not report them either.
- A single `RecordId` argument, and `Get()` or `Get('')` on a singleton (setup) table.
- User procedures named `Get`, also when a table declares its own overload.
- Obsolete code (`IsObsolete()`).

## SDK facts

- The compiler has implicit numeric narrowing conversions from BigInteger, Duration and Decimal to Integer (`ConversionKind.ImplicitNumericToSmaller`; verified against SDK 12.0.13.24028 in `../nav-sdk-source`, `Conversions.cs`, `ImplicitNumericToSmallerConversions`).
- `Record.Get` declares its key parameter as `Joker`, so the compiler does not check the argument types against the primary key (verified against SDK 12.0.13.24028, `TableClassTypeSymbol.cs`).
- A parenthesized argument binds as an `IParenthesizedExpression`, so the option member check unwraps parentheses as well as conversions (`UnwrapConversions`).

## Test notes

- `this` and `this.Rec` fixtures are gated on runtime 14.0, in `HasDiagnostic` and `NoDiagnostic`.
- Fixtures with a tableextension, pageextension or reportextension of a same-module object are gated on 13.0; the tableextension `this` fixtures fall under the 14.0 gate.
- The `HasDiagnostic/Get...` receiver fixtures pass the wrong number of arguments, so they never reach the option member check; the `OptionArgument...` fixtures cover it.
