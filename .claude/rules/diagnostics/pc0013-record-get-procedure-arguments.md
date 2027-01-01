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
| An option member read from a field of another table is reported, also when both option lists are identical (`MyTable.Get(MyOtherTable."Object Type"::Report, 1)`) | The documented contract is the key field's own members. Two option fields share only ordinal values, so equal lists are a coincidence that a change to either field breaks without a compile error. |
| No object-kind gate, so extension objects are covered | The rule looks at calls, which every object with code can contain. |

### Receiver-form verdicts

"Ok" and "fixed" both mean that the form is handled and the named fixtures pin it. The columns are the receiver of `Get` (`HasDiagnostic`, prefix `Get`), the receiver of the field in an option member argument of the matching key field (`NoDiagnostic`, prefix `OptionArgument`), and the same argument with a member of the wrong field, which must be reported (`HasDiagnostic`, prefix `OptionArgumentOtherField`). "Same" repeats the fixture names of the `Get` column under that prefix; names in full carry no prefix.

| Form | Verdict | `Get` receiver | Option of the key field | Option of the wrong field |
|---|---|---|---|---|
| Named variable | ok | in full: `RecordGetLocalVariable`, `RecordGetGlobalVariable`, `RecordGetParameter`, `RecordGetReturnValue` | in full: `RecordGetOptionMemberAccessMatchesPrimaryKey`; temporary and array variables: `OtherVariable` | in full: `RecordGetOptionMemberAccessMismatchPrimaryKey` |
| `Rec`, bare self, `this` in table | ok | `RecSelf`, `BareSelf`, `ThisSelf` | same | same |
| Bare self in a field trigger of a table | ok | in full: `BareSelfInFieldTrigger` | not pinned | not pinned |
| `Rec`, bare self, `this` in tableextension | ok | `RecSelfInTableExtension`, `BareSelfInTableExtension`, `ThisSelfInTableExtension` | same | same |
| Field the tableextension declares, `Rec` and bare (`this` does not compile, AL0847) | ok | n/a | n/a, never a key field | in full: `OptionArgumentExtensionFieldRecSelf`, `OptionArgumentExtensionFieldBareSelf` |
| `Rec` or bare field passed to a named variable of the same table | ok | n/a | `SelfForNamedVariable`, `SelfForNamedVariableInTableExtension` | same names as the key field column |
| `Rec` or bare field of another table | ok | n/a | n/a | in full: `OptionArgumentCrossTableSelf` |
| Parenthesized member (`(Field::Member)`) or field (`(Field)::Member`) | fixed | n/a | `Parenthesized`, `ParenthesizedInstance` | same names as the key field column |
| `Rec` and bare in `TableNo` codeunit `OnRun` | ok | `TableNoOnRunRec`, `TableNoOnRunBare` | same | same |
| `Rec` on page, pageextension, request page | ok | `PageRec`, `PageExtensionRec`, `RequestPageRec` | same | same |
| Bare on page, pageextension, request page | ok | `PageBare`, `PageExtensionBare`, `RequestPageBare` | same | same |
| `this.Rec` on page, request page | ok | `PageThisRec`, `RequestPageThisRec` | same | same |
| `this.Rec` in pageextension | n/a, does not compile (AL0847) | | | |
| `Rec`, bare and `this.Rec` on xmlport request page | ok | `XmlPortRequestPageRec`, `XmlPortRequestPageBareSelf`, `XmlPortRequestPageThisRec` | same | same |
| Named variable on reportextension request page | ok | `RequestPageNamedVariableInReportExtension` | same | same |
| `Rec` and bare on reportextension request page | n/a, do not compile (AL0161, AL0118) | | | |
| Report data item, named, bare and nested bare | ok | `DataItemNamed`, `DataItemBare`, `DataItemNestedBare` | same | same |
| Data item of the target report and added data item in reportextension, named and bare | ok | `DataItemInReportExtension` | same | same |
| Query data item | n/a, a query has no data item triggers | | | |
| Xmlport table element, named | ok | `XmlPortElementNamed` | same | same |
| Xmlport table element, bare | n/a, does not compile (AL0118) | | | |
| Call without parentheses (`Get;`), named, `Rec` and bare | ok | `WithoutParentheses` | n/a | n/a |
| Namespaced fully qualified type | ok | `NamespacedNamedVariable` | same | same |
| Table without a `keys` section | ok | `ImplicitPrimaryKey` | n/a | n/a |

## Deliberate non-reports

- BigInteger to an Integer key: accepted here, reported by PC0022.
- A BigInteger constant outside the Integer range (`MyTable.Get(3000000000L)`): a PC0022 Warning like the non-constant case, not a PC0013 Error, although it never fits. PC0013 compares declared types and does not evaluate values; one constant special case would split that contract.
- Decimal to Integer and Duration to Integer: accepted, because those source types have no entry in `ImplicitConversions` and a type without an entry is compatible with every key type. PC0022 does not report them either.
- A single `RecordId` argument, and `Get()` or `Get('')` on a singleton (setup) table.
- A table without a primary key (no `keys` section and no field that can be a key): it does not compile, and there is nothing to compare the arguments with.
- User procedures named `Get`, also when a table declares its own overload.
- Obsolete code (`IsObsolete()`).

## Known issues

- `IsSingletonTable` accepts every table whose primary key is a single Code field, whatever the field is called, so `Get()` and `Get('')` on an ordinary master table (`Customer.Get()`) are not reported. That is broader than the setup tables the exemption is meant for.
- The message for an option member of the wrong field reads `Argument at position 1 has an invalid type; expected 'Option', found 'Integer'`. The type of an option member resolves to Integer, and the developer passed no Integer, so the text hides the mistake. A better message would name the expected key field and the field that was used.

## SDK facts

- The compiler has implicit numeric narrowing conversions from BigInteger, Duration and Decimal to Integer (`ConversionKind.ImplicitNumericToSmaller`; verified against SDK 12.0.13.24028 in `../nav-sdk-source`, `Conversions.cs`, `ImplicitNumericToSmallerConversions`).
- `Record.Get` declares its key parameter as `Joker`, so the compiler does not check the argument types against the primary key (verified against SDK 12.0.13.24028, `TableClassTypeSymbol.cs`).
- Parentheses bind as an `IParenthesizedExpression`, both around an argument (`(Field::Member)`) and around the field of an option member (`(Field)::Member`, in `IOptionAccess.Instance`), so the option member check unwraps both (`UnwrapConversions`).
- `ITableTypeSymbol.PrimaryKey` is null when the table declares no key and has no field with a valid key type (`TableTypeSymbol.GetPrimaryKey`, the same in SDK 12.0.13.24028 and 18.1.43.24897).

## Test notes

- `GetTableWithoutPrimaryKey` does not compile (AL0366), so it runs in `NoDiagnosticInDocumentWithErrors`. That test also asserts `NoException`: an analyzer that throws reports nothing, and the marker assertion alone would pass.
- `this` and `this.Rec` fixtures are gated on runtime 14.0, in `HasDiagnostic` and `NoDiagnostic`.
- The two `ParenthesizedInstance` fixtures are gated on runtime 14.0 as well: a parenthesized field before `::` (`(Field)::Member`) is a syntax error (AL0104) on older compilers, so the form cannot be pinned there.
- Fixtures with a tableextension, pageextension or reportextension of a same-module object are gated on 13.0; the tableextension `this` fixtures fall under the 14.0 gate.
- The `HasDiagnostic/Get...` receiver fixtures pass the wrong number of arguments, so they never reach the option member check; the `OptionArgument...` fixtures cover it. A `NoDiagnostic/OptionArgument...` fixture alone also passes when that check never runs, because the type check sees the member as an Integer, which it accepts for an Option key; the `OptionArgumentOtherField...` counterpart proves that it runs.
