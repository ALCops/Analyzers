---
paths:
  - "src/ALCops.LinterCop/**/UnnecessaryRecordParameterInMethodCall*"
  - "src/ALCops.LinterCop.Test/Rules/UnnecessaryRecordParameterInMethodCall/**"
---

# LC0096: UnnecessaryRecordParameterInMethodCall

## Purpose

Detects redundant record parameters passed to methods where the same record variable is already the invocation instance. Covers two patterns:

1. **External call**: `MyRecord.MyProcedure(MyRecord)` from any context
2. **Internal call**: `MyProcedure(Rec)` or `this.MyProcedure(Rec)` inside tables, pages, and their extensions; in tables and tableextensions `this` as the argument counts as `Rec`

Registers `OperationAction` on `OperationKind.InvocationExpression`; main type `UnnecessaryRecordParameterInMethodCall`.

**References:**
- [BusinessCentral.LinterCop LC0094](https://github.com/StefanMaron/BusinessCentral.LinterCop/wiki/LC0094) (original rule)
- [BC.LinterCop PR #1132](https://github.com/StefanMaron/BusinessCentral.LinterCop/pull/1132)

## Design decisions

| Decision | Rationale |
|---|---|
| LinterCop LC0096 (not the original LC0094); Category Usage, Severity Warning | LC0094 was already taken by AllowInCustomizationsRedundancy; a readability smell, not a runtime error. |
| Scope: tables, pages and their extensions; on pages only `local` target methods are flagged | These are the objects with an implicit `Rec`. Public/internal page methods accepting the source record are intentional API design for decoupling and testability, whereas a table *is* the record. |
| Current module only, via `ContainingModule` object equality rather than a `ModuleName` string comparison | Avoids flagging calls into dependency methods the developer cannot refactor. |
| `this.MyProcedure(...)` takes the internal-call path, like the bare call | On a page `this` is the page, so the receiver type says nothing about the record; the object-kind and `local`-only decisions must apply to both spellings of the same call. |
| `this` and the synthesized `Rec` global are the same record only when `this` has a record type | In a table or tableextension they are one instance bound to different symbols, so symbol equality alone misses the mixed forms; on a page or codeunit `this` is the object. |
| `Rec` matched by `IsSynthesized` + `SemanticFacts.IsSameName`, not by text | Matches only the compiler-generated `Rec` (not user globals named `Rec`) and discriminates it from the equally synthesized `xRec`. |
| A local procedure called with both `Rec` and other record instances is still flagged ([#323](https://github.com/ALCops/Analyzers/issues/323)) | Confirmed by the original rule author. The documented resolution inverts the delegation (implementation in the parameterless procedure, the old overload calls `Param.DoSomething()` on its parameter, keeping `var` aliasing) and needs the procedure to be at least `internal`, because a `local` procedure cannot be invoked on another record instance (AL0161); the overload that copies `Rec` to a local stays documented only for a procedure that must remain `local` with a by-value parameter, since a `var` callee would mutate the copy instead of `Rec`. |
| No special handling for implicit `with` | Implicit `with` only adds `Rec.` as a lookup prefix; it never injects `Rec` as an argument, so `MyProcedure(Rec)` always requires an explicit mention. |
| No CodeFix that removes the argument | It needs the callee signature change, every other caller (invisible for public procedures with dependents, where the removal is an AS0024 breaking change), the `var` versus by-value distinction (by-value is a copy) and a callee body rewrite ([#519](https://github.com/ALCops/Analyzers/issues/519)). |
| No CodeFix that adds the parameterless overload and marks the old one `[Obsolete]` | The host can apply such a multi-document action, but it only reaches an intermediate state: the end state (one procedure without the parameter) remains a manual body refactor, so the inverted delegation is documented as the manual route instead. |

### Receiver-form verdicts

| Form and context | Verdict | Fixture |
|---|---|---|
| Named variable | ok | `ExternalRecordMethodCall`, `MultipleArguments` |
| Record array element, `MyTables[1].Proc(MyTables[1])` | known limitation | `RecordArrayElement` |
| `this.Variable` for a global, compared with the bare name | ok | `ThisGlobalVariable` |
| Namespaced, fully qualified `Record` type | ok | `NamespacedNamedVariable` |
| `Rec.Proc(Rec)` in table | ok | `RecSelf`; as a setter call `RecSelfPropertySyntax` |
| `Proc(Rec)` in table | ok | `InternalTableMethodCall` |
| `this.Proc(this)` in table | fixed | `ExternalThisSelfMethodCall` |
| `this.Proc(Rec)`, `Rec.Proc(this)`, `Proc(this)` in table | fixed | `ThisSelfWithRecArgument`, `RecSelfWithThisArgument`, `BareSelfWithThisArgument` |
| `Rec.Proc(Rec)`, `Proc(Rec)` in tableextension | ok | `RecSelfInTableExtension`, `InternalTableExtensionMethodCall` |
| `this` as receiver, argument or both in tableextension | fixed | `ThisSelfInTableExtension`, `ThisSelfWithRecArgumentInTableExtension`, `RecSelfWithThisArgumentInTableExtension`, `BareSelfWithThisArgumentInTableExtension` |
| `Rec` and bare source-table procedure in `TableNo` codeunit `OnRun` | ok | `TableNoOnRunRec`, `TableNoOnRunBare` |
| The codeunit's own procedure in `OnRun`, bare and `this` | by design | `TableNoOnRunCodeunitMethodWithRec`, `TableNoOnRunCodeunitMethodThisSelfWithRec` |
| `Rec`, `this.Rec` and bare source-table procedure on page | ok | `PageRec`, `PageThisRec`, `PageBare` |
| Page's own `local` procedure, bare | ok | `InternalPageMethodCall`, `InternalPageExtensionMethodCall` |
| Page's own `local` procedure through `this` | fixed | `PageThisSelf`, `PageThisSelfWithThisRecArgument`, `PageExtensionThisSelf` |
| Page's own non-`local` procedure, bare and `this` | by design | `PublicPageMethodWithRec`, `PublicPageMethodThisSelf` |
| `this` (the page) as argument to the page's own `local` procedure | by design | `PageThisArgument` |
| `Rec` and bare source-table procedure in pageextension | ok | `PageExtensionRec`, `PageExtensionBare` |
| `this.Rec` in pageextension | n/a | does not compile (AL0847) |
| `Rec`, `this.Rec` and bare source-table procedure on request page | ok | `RequestPageRec`, `RequestPageThisRec`, `RequestPageBare`; an xmlport request page takes the same path, not pinned |
| Request page's own `local` procedure, bare and `this` | by design | `RequestPageLocalMethodWithRec`, `RequestPageThisSelfLocalMethodWithRec` |
| `Rec` and bare on reportextension request page | n/a | do not compile (AL0161, AL0118) |
| Report data item, named, bare and nested bare | ok | `DataItemNamed`, `DataItemBare`, `DataItemNestedBare` |
| Data item of the target report and added data item in reportextension | ok | `DataItemInReportExtension` |
| Query data item | n/a | a query has no data item triggers |
| Xmlport table element, named | fixed | `XmlPortElementNamed` |
| Xmlport table element, bare | n/a | does not compile (AL0118) |

## Deliberate non-reports

- Event publishers: passing `Rec` to events is idiomatic AL and event signatures are public contracts.
- Built-in methods.
- Methods defined in other modules, with no opt-in cross-module mode ([#519](https://github.com/ALCops/Analyzers/issues/519)): the developer cannot change the dependency's signature, and the only call-site change left is de-aliasing through a second variable, which is a `var`-parameter aliasing concern rather than this rule's. The review of the original LinterCop rule (see References) hit exactly these Base App false positives (about 1,500 `X.Proc(X)` call sites in Microsoft's code).
- `xRec` as the argument (`Rec.AssistEdit(xRec)`, `DoSomething(xRec)`): passing the previous record version is a deliberate BC idiom (262 call sites in Microsoft's code), and whether the callee needs `xRec` semantics is intent the analyzer cannot derive. `xRec.Proc(xRec)` is still reported because the instance and argument are the same symbol.
- `RecordRef` arguments: a RecordRef cannot be the receiver of a user procedure, and relating `Proc(RecRef)` to `Rec` after `RecRef.GetTable(Rec)` would need dataflow tracing even though a RecordRef is its own buffer, not `Rec`.
- Public/internal page methods (see design decisions).
- A codeunit's own procedure called with `Rec` from `OnRun`: `Rec` is a local of that trigger, so the callee cannot reach it without the parameter.
- A request page's own procedures, `local` ones included: the internal-call scope is tables, pages and their extensions.
- `this` in a codeunit or page as the argument: it is the object, not a record.
- Obsolete symbols (standard ALCops convention).

## Known issues

- `MyTables[1].MyProc(MyTables[1])` on an `array[n] of Record` is a false negative: the element access is an `IArrayElementReferenceExpression`, for which `GetSymbolSafe()` returns null, so the external-call path exits before it compares anything. Reporting it means comparing the symbol of `ArrayReference` and requiring equal constant `Indexes`; a variable index is not enough to prove the same element. Pinned by `NoDiagnostic/RecordArrayElement.al`.
- `DATABASE::MyTable` as an argument relies on `GetSymbolSafe()` (see `.claude/rules/symbol-resolution.md`); covered by the `DatabaseObjectReference` NoDiagnostic fixture.

## SDK facts

- `OperationExtensions.GetSymbol()` has no `OperationKind` case for `BoundThisReference`, so `this` never resolves to a symbol through it; the analyzer recognises it by operation kind and record type.
- `GetSymbol()` has no case for `XmlPortDataItemAccess` either, so an xmlport table element resolves to null through `GetSymbolSafe()`. `IXmlPortNodeAccess.XmlPortNodeSymbol` is public from the 12.0 floor on and identifies the element.

## Test notes

- `PageThisArgument` passes `this` to a `Variant` parameter: the compiler rejects `this` for a `Page MyPage` parameter (AL0133).
- Version gates: 13.0 for fixtures whose extension target is declared in the same file, 14.0 for every fixture that uses `this` (including the extension ones).
- The cross-module non-report needs the callee in a second workspace project, so `NoDiagnosticWithDependencyProject` uses `AnalyzerTestFixtureConfig.DependencyProjects` and asserts `NoException` before the marker check; a single-document fixture cannot place the callee in another module.
