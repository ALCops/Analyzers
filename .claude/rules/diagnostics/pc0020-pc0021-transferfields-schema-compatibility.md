---
paths:
  - "src/ALCops.PlatformCop/**/TransferFields*"
  - "src/ALCops.PlatformCop.Test/Rules/TransferFieldsNameMismatch/**"
  - "src/ALCops.PlatformCop.Test/Rules/TransferFieldsTypeMismatch/**"
---

# PC0020 / PC0021: TransferFieldsSchemaCompatibility

## Purpose

One analyzer reports two diagnostics: PC0020 `TransferFieldsTypeMismatch` (same field ID, incompatible types between source and target table) and PC0021 `TransferFieldsNameMismatch` (same field ID, different field names).

Registers `RegisterOperationAction` on `InvocationExpression` and `RegisterSymbolAction` on `TableExtension`; main type `TransferFieldsSchemaCompatibility`.

## Design decisions

| Decision | Rationale |
|---|---|
| Two analysis paths: the invocation path compares the tables of each `TransferFields` call, the relation path compares extension-added fields of curated table pairs (`TransferFieldsRelations.TableRelations`, e.g. Customer → Contact) | The relation path catches extension fields that collide on well-known BaseApp transfers even when the call site is not in the analyzed module |
| Invocation path reports field-level diagnostics only when the call's (source, target) pair is not a curated relation in that direction (source = argument record, target = receiver), plus one summary diagnostic at the invocation site | Curated pairs are already reported field-by-field on the extension fields themselves by the relation path. The lookup is by pair, not by either table alone: a table that appears somewhere in the list says nothing about an unrelated call |
| On a curated pair whose two tables are both Microsoft's, mismatches where both fields are Microsoft-owned are dropped before reporting (no summary, no field-level diagnostic). A field declared in the analyzed module is never Microsoft-owned; a dependency tableextension field is Microsoft-owned only when that extension is Microsoft's | Microsoft ships and supports these transfers with fields that differ by name or type (Purchase Header ↔ Purchase Header Archive field 151, Tracking Specification ↔ Reservation Entry fields 31 and 900; the 5043 difference is between FlowFields, which the rule ignores); the developer cannot rename Base App fields, and a pragma on the call would also hide collisions on their own extension fields ([#418](https://github.com/ALCops/Analyzers/issues/418)). Both sides must be Microsoft-owned: once one side was added by the developer or a third party the collision is new and outside Microsoft's support. This deliberately differs from the field pragma, which is an explicit user suppression and works from either side |
| Ownership test is `ISymbol.IsMicrosoftObject()` (Common): namespace root `Microsoft` or `System`, else module publisher `Microsoft` | Both namespace roots are reserved for Microsoft (AS0008/PTE0021) and the namespace is already read for the relation lookup; the publisher fallback covers pre-namespace Base App versions. Tables that only share a curated name in a non-Microsoft module are not the Base App tables and stay reported |
| Skip via `IsRemoved()` (Removed/Moved), not `IsObsolete()` | `ObsoleteState = Pending` tables and fields still participate at runtime and must keep firing |
| No `IsObsolete()` check on the object or procedure that contains the call | Both documentation pages declare `ignoreObsolete = false`: a transfer in obsolete code still runs until the code is removed, and a type mismatch in it is a runtime error. Pinned by `HasDiagnostic/InvocationInObsoleteProcedure` for both IDs |
| Removed fields, calls where either table is removed, and removed relation-path extensions (or extensions of a removed base table) are excluded | Removed fields do not participate in `TransferFields` at runtime ([#148](https://github.com/ALCops/Analyzers/issues/148)); upgrade code transfers from removed tables and a removed target makes the call dead code ([#435](https://github.com/ALCops/Analyzers/issues/435)) |
| Field-level `#pragma warning disable` on either side suppresses the pair | Checked against both fields' syntax directives, so silencing one side is enough. A directive between two fields is leading trivia of the second one, so before a field the last directive that applies to the ID decides: the `restore` that closes the previous field's span does not suppress the next field (`Invocation_PragmaRestoredBeforeField`). As in the compiler's `PragmaWarningStateMap`, a directive without IDs applies to every ID (`Invocation_PragmaDisableWithoutId`, `Invocation_PragmaRestoreWithoutId`) and a directive in an inactive `#if` branch is ignored (`Invocation_PragmaRestoreInInactiveBranch`, `Invocation_PragmaDisableInInactiveBranch`). So is a directive whose keyword is neither `disable` nor `restore`, such as `#pragma warning enable`: the parser stores it as a missing `disable` token with an empty ID list, which would otherwise read as a bare `disable` (`Invocation_PragmaMalformed`) |
| Enum→Integer, Code→Text and Integer→BigInteger/Decimal are compatible | Safe implicit conversions performed by the platform |
| `InitPrimaryKeyFields: false` excludes PK fields; a constant `true` `SkipFieldsNotMatchingType` skips the analysis | Mirrors what the runtime transfers for those arguments |
| A non-constant `InitPrimaryKeyFields` counts as `false`: a primary key mismatch is not reported for `ToRec.TransferFields(FromRec, InitPK)` | The value is unknown at compile time, and with `false` the primary key fields are not transferred; reporting would be a guess. All other fields are still compared. Pinned by `NoDiagnostic/InvocationWithInitPrimaryKeyFieldsNonConstant` |
| PC0021 strips mandatory affixes before comparing names, but only for TableExtension fields declared in the current module | AppSource `mandatoryPrefix`/`mandatorySuffix`/`mandatoryAffixes` force extension field names to differ from the paired field ([#436](https://github.com/ALCops/Analyzers/issues/436)). Own tables carry the affix on the object, not the fields, and dependency extensions have unknown affixes |
| Affix matching mirrors the platform (`OrdinalIgnoreCase`, any affix at either end, no word boundary) | Case-sensitive or word-boundary matching was rejected: it diverges from the platform's `VerifyAffixIsUsed` and false-positives on legitimately glued affixes |
| Field-level diagnostics and the current-module test require `compilation.ContainsSyntaxTree(location.SourceTree)`, not a file-path match | A project-referenced app's fields are source symbols whose trees belong to that app's compilation; tree identity is the same check the SDK applies before accepting a diagnostic location, while a path can coincide across projects and the report then throws (`AD0001`) |
| Affix list cached per `Compilation` via `ConditionalWeakTable` | The SDK's `GetMandatoryNameAffixes(Compilation)` re-reads AppSourceCop.json on every call |

### Receiver-form verdicts

The rule resolves two records per call: the target from the receiver and the source from the first argument. "Ok" means the form is reported and the named `HasDiagnostic` fixture pins it. Every fixture exists for both PC0020 and PC0021.

| Form | Target (receiver) | Source (argument) |
|---|---|---|
| Named variable (local, global, parameter) | ok: `InvocationWithVarLocals`, `InvocationWithVarGlobals`, `InvocationWithVarParam`; `NoDiagnostic/InvocationNamedVariableInMismatchingTable` (the receiver decides, not the calling table) | ok: same fixtures |
| `Rec` in a table | ok: `InvocationRecWithTable` | ok: `InvocationSourceRecInTable` |
| `xRec` in a table | ok: `InvocationRecWithTablexRec` | ok: `InvocationSourceXRecInTable` |
| Bare self in a table | ok: `InvocationBareSelfInTable` | n/a, an argument is never bare |
| Bare self in a field trigger of a table | ok: `BareSelfInFieldTrigger` | n/a, an argument is never bare |
| `this` in a table | ok: `InvocationThisSelfInTable` | n/a, does not compile (AL0130) |
| `Rec` in a tableextension | ok: `InvocationRecSelfInTableExtension` | ok: `InvocationSourceRecInTableExtension` |
| Bare self in a tableextension | ok: `InvocationBareSelfInTableExtension` | n/a |
| `this` in a tableextension | ok: `InvocationThisSelfInTableExtension` | n/a, does not compile (AL0130) |
| `Rec` in `trigger OnRun` of a codeunit with `TableNo` | ok: `InvocationRecWithCodeunit` | ok: `InvocationSourceOnRunRec` |
| Bare self in that `OnRun` | ok: `InvocationOnRunBareSelf` | n/a |
| `Rec` on a page | ok: `InvocationRecWithPage` | ok: `InvocationSourcePageRec` |
| Bare self on a page | ok: `InvocationPageBareSelf` | n/a |
| `this.Rec` on a page | ok: `InvocationPageThisRec` | ok: `InvocationSourcePageThisRec` |
| `Rec` and bare self on a pageextension | ok: `InvocationPageExtensionRec`, `InvocationPageExtensionBareSelf`; `this.Rec` does not compile (AL0847) | ok: `InvocationSourcePageExtensionRec` |
| `Rec` on a report request page | ok: `InvocationRequestPageRec` | ok: `InvocationSourceRequestPageRec` |
| Bare self and `this.Rec` on a report request page | ok: `InvocationRequestPageBareSelf`, `InvocationRequestPageThisRec` | `this.Rec`: same path as the page, not pinned |
| `Rec` on an xmlport request page | ok: `InvocationXmlPortRequestPageRec`; bare self and `this.Rec` take the report request page path, not pinned | same path, not pinned |
| Report body using the request page's `Rec` | ok: `InvocationReportBodyRequestPageRec` | same path, not pinned |
| Named variable on a reportextension request page | ok: `InvocationReportExtensionRequestPageNamedVariable`; `Rec` and bare self do not compile (AL0161, AL0118) | ok: same fixture |
| Report data item, named | ok: `InvocationReportDataItemNamed` | ok: `InvocationSourceReportDataItem` |
| Report data item, bare self | ok: `InvocationReportDataItemBareSelf`; nested, the innermost data item decides: `InvocationReportDataItemNestedBareSelf` (also under `NoDiagnostic`) | n/a |
| Data item of the target report in a reportextension | ok: `InvocationReportExtensionDataItemNamed`, `InvocationReportExtensionDataItemBareSelf` | same path, not pinned |
| Query data item | n/a, a query data item has no triggers | n/a |
| Xmlport table element, named | ok: `InvocationXmlPortElementNamed`; a bare call does not compile (AL0118) | ok: `InvocationSourceXmlPortElement` |
| Namespaced, fully qualified `Record` type | ok: `InvocationNamespaced` | ok: same fixture |
| Array element | ok: `InvocationArrayElement` | ok: same fixture |
| Record returned by a procedure | ok: `InvocationWithReturnValue` | n/a, does not compile (AL0130) |
| Assignment syntax (`ToRec.TransferFields := FromRec`) | n/a, does not compile (AL0126) | n/a |

The relation path starts from a tableextension declaration and has no receiver.

## Deliberate non-reports

- Removed or moved fields, tables and extensions: they do not take part in `TransferFields` at runtime.
- Field pairs suppressed by a field-level pragma on either side.
- Type pairs the platform converts implicitly (Enum→Integer, Code→Text, Integer→BigInteger/Decimal).
- PK fields when `InitPrimaryKeyFields` is `false` or not a constant; any pair when `SkipFieldsNotMatchingType` is a constant `true`.
- PC0021: names that differ only by a mandatory affix on a same-module extension field.
- Microsoft-owned field pairs on a curated pair of Microsoft tables. Not suppressed: a pair that is curated only in the reverse direction, and non-Microsoft tables that carry a curated name.

## Known issues

- A field pragma works across the pair only for the field that directly follows the `disable` line. In a disabled span over several fields, the later fields carry no directive of their own: the compiler hides the diagnostic on those fields, but the paired field and the `TransferFields` call are still reported.
- Platform-parity affix matching can over-strip coincidental substrings (`Customer` with affix `MER` → `Custo`); when the paired same-ID field's core genuinely collides, PC0021 stays silent. Accepted as a narrow false negative for SDK parity ([#436](https://github.com/ALCops/Analyzers/issues/436)).
- Relation-path coverage only applies to the curated `TransferFieldsRelations.TableRelations` list, which carries BC version ranges (`MinVersion`/`MaxVersion`). Those ranges are stored but never read: a relation counts as curated on every BC version.
- The suppression of a Microsoft dependency tableextension's field on a curated pair cannot be covered by a fixture (it needs a second module); it is verified by reasoning only.
- A third-party dependency's tableextension field that collides on a curated Microsoft pair is still reported in every app that calls `TransferFields` on that pair, although the consuming app cannot change it.

## SDK facts

- The compiler suppresses obsolete diagnostics inside `Subtype = Upgrade`/`Install` codeunits (`Binder.IsUpgradeOrInstallCode`), which is why upgrade code referencing removed tables compiles and reaches this analyzer.
- Outside upgrade/install code, in-module references to removed tables are compile errors (`WRN_ERR_ObsoleteStateObsolete` reported as error).
- `GetMandatoryNameAffixes(Compilation)` bypasses the SDK's module-spec config cache and re-reads AppSourceCop.json each call.
- The first parameter of `TransferFields` is `var`, so the source is always an assignable record: `this`, a procedure's return value, a parenthesized expression and a ternary are AL0130 (`Binder.CheckIsVariable`). The source argument therefore needs no parenthesis unwrapping.
- Affix semantics come from `RuleIdentifiersMustHaveValidAffixes.VerifyAffixIsUsed`: any configured affix, either end, `StringComparison.OrdinalIgnoreCase`, no word boundary.
- `ReportDiagnostic` rejects a source location whose tree is not in the analyzed compilation: `DiagnosticAnalysisContextHelpers.VerifyDiagnosticLocationInCompilation` throws `ArgumentException` when `location.IsInSource && !compilation.ContainsSyntaxTree(location.SourceTree)`. The executor turns that into `AD0001`, which is why the membership test must be the same tree-identity check.

## Test notes

- Invocation-path fixtures for removed tables must be upgrade codeunits (see SDK facts).
- Affix fixtures (`Affix_*`) inject an `AppSourceCop.json` via `MemoryFileSystem`; this requires `Microsoft.Dynamics.Nav.Analyzers.Common.dll` as a `Private=True` reference in the test csproj (ALCops.Common references it with `Private=False`).
- Fixtures that extend a table, page or report declared in the same file are gated on runtime 13.0, and fixtures that use `this` (including `this.Rec`) on 14.0.
- Microsoft ownership is exercised two ways: a `namespace Microsoft.*` fixture for BC24+ tables, and namespace-less tables under a fixture whose `ProjectInfoCustomizer` sets the module publisher to `Microsoft` (`WithProjectDefinition`); the harness default publisher is `Default Publisher`. One AL file is one module with one namespace, so a fixture cannot mix a Microsoft table with a non-Microsoft extension; own-module extension fields are keyed on the declaring module instead.
- `HasDiagnosticWithDependencyProject` declares the source table in a `DependencyProjects` app named `Test`: RoslynTestKit names its document `TestDocument0`, the same as the test document, so a path-based membership check would report on the foreign tree. Expected: the own extension field and the invocation summary only.
