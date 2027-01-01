---
paths:
  - "src/ALCops.PlatformCop/**/TryFunctionDatabaseWrite*"
  - "src/ALCops.PlatformCop.Test/Rules/TryFunctionDatabaseWrite/**"
---

# PC0040 / PC0041: TryFunctionDatabaseWrite

## Purpose

Reports direct database writes inside a `[TryFunction]`. When the TryFunction fails, its database changes are not rolled back; on-premises, the write can also fail at runtime when `DisableWriteInsideTryFunctions` is enabled.

The analyzer walks the bound operation tree for each TryFunction body. Operation-based invocation analysis also recognizes calls written without parentheses.

**References:**
- [Handling errors using try methods](https://learn.microsoft.com/dynamics365/business-central/dev-itpro/developer/devenv-handling-errors-using-try-methods)
- [Insert, Modify, ModifyAll, Delete, DeleteAll, and Truncate methods](https://learn.microsoft.com/dynamics365/business-central/dev-itpro/developer/methods-auto/record/record-insert--method)
- [Record.AddLink](https://learn.microsoft.com/dynamics365/business-central/dev-itpro/developer/methods-auto/record/record-addlink-method)
- [Record.DeleteLinks](https://learn.microsoft.com/dynamics365/business-central/dev-itpro/developer/methods-auto/record/record-deletelinks-method)
- [Record.Validate](https://learn.microsoft.com/dynamics365/business-central/dev-itpro/developer/methods-auto/record/record-validate-method)

## Design decisions

| Decision | Rationale |
|---|---|
| The direct-write diagnostic is a Warning enabled by default; the potential-write diagnostic is Info and disabled by default | A write in a TryFunction is a runtime-semantics hazard, while potential writes include safe helpers and are too noisy to enable by default. |
| The direct-write message describes the lack of rollback rather than saying the method is prohibited | Writes are blocked by default only on-premises; online, they can succeed and remain committed after a TryFunction returns false. |
| Only record built-ins with a resolved, non-temporary record/table receiver count as direct database writes | Method names such as `Insert` and `Delete` are also used by non-record built-ins, and temporary records do not write to the database. |
| Potential writes remain available as an opt-in diagnostic; no CodeFix or setting | The analyzer does not inspect custom method bodies, so a safe rewrite requires understanding caller intent. |
| Detect TryFunctions from the method declaration's `[TryFunction]` attribute using `MethodDeclarationSyntax.IsTryFunction()` | `IMethodSymbol.IsTryFunction` is missing from the netstandard2.1 SDK, while the shared syntax extension works across all supported TFMs. |
| Direct-write built-ins: Insert, Modify, ModifyAll, Delete, DeleteAll, Rename, Truncate, AddLink, CopyLinks, DeleteLink and DeleteLinks | These methods write table records or the Record Link system table. The shared `RecordMethodClassification` sets are reused for Insert, Modify, ModifyAll, Delete, DeleteAll and Rename. |
| Potential built-ins: Commit, Execute, Print, Run, RunModal, RunRequestPage, SaveAs, SaveAsExcel, SaveAsHtml, SaveAsPdf, SaveAsWord, SaveAsXml and Validate | These can commit existing writes, execute code, or invoke validation logic. `Validate` may execute an `OnValidate` trigger. |
| Every non-built-in method call is potentially database-modifying | The analyzer does not inspect method bodies or follow the call graph; this keeps analysis bounded and lets developers suppress known-safe calls with a pragma. |
| Skip obsolete code and TryFunction declarations without bodies | No actionable behavior is available in obsolete code or a bodyless declaration. |

### Receiver-form verdicts

PC0040 resolves the receiver through `GetReceiverTableType`. PC0041 never reads the receiver: it classifies the bound target method, so a call reports in every form that compiles.

Verdicts: **ok** means the form is handled and the named fixture pins it, under `HasDiagnostic`; **by design** means the rule stays silent on purpose, pinned under `NoDiagnostic`; **known limitation** means the verdict is wrong and the named fixture pins today's behaviour (see Known issues); **reports** means PC0041 reports although the record is temporary, on purpose (see Deliberate non-reports); **n/a** means the form does not exist or does not compile.

| Form | PC0040, record write | PC0041, procedure call or `Validate` |
|---|---|---|
| Named variable | ok, `DirectDatabaseModifications`, `WithoutParentheses` | ok, `CallNamedVariable` (codeunit and record), `PotentialDatabaseModifications` (`Validate`) |
| Namespaced, fully qualified type | ok, `WriteNamespacedNamedVariable` | ok, `CallNamespacedNamedVariable` |
| Global variable through `this` | ok, `WriteThisGlobalVariable` | same path, not pinned |
| Array element, record returned by a procedure | ok, `WriteArrayElement`, `WriteReturnValue` | same path, not pinned |
| Bare call in a `with` block | ok, `WriteWithBlockBareSelf` | same path, not pinned |
| `temporary` variable, variable of a `TableType = Temporary` table | by design, `TemporaryRecord` | reports, `CallTemporaryRecord` |
| `RecordRef` | by design, `WriteRecordRef` | by design, `WriteRecordRef` |
| `Rec`, bare self, `this` in a table | ok, `WriteRecSelf`, `ImplicitRec` (bare), `WriteThisSelf` | ok, `CallRecSelf`, `CallBareSelf`, `CallThisSelf`, `ValidateRecSelf`, `ValidateBareSelf`, `ValidateThisSelf` |
| `Rec`, bare self, `this` in a `TableType = Temporary` table | by design, `WriteTemporaryTableRecSelf`, `WriteTemporaryTableBareSelf`, `WriteTemporaryTableThisSelf` | reports, not pinned |
| `Rec`, bare self, `this` in a tableextension | ok, `WriteRecSelfInTableExtension`, `WriteBareSelfInTableExtension`, `WriteThisSelfInTableExtension` | ok, `CallRecSelfInTableExtension`, `CallBareSelfInTableExtension`, `CallThisSelfInTableExtension` |
| `Rec`, bare self, `this` in a tableextension of a `TableType = Temporary` table | by design, `WriteTemporaryTableRecSelfInTableExtension`, `WriteTemporaryTableBareSelfInTableExtension`, `WriteTemporaryTableThisSelfInTableExtension` | reports, not pinned |
| Bare self in a codeunit, `this` in a codeunit | n/a, the codeunit is not a record | ok, `PotentialDatabaseModifications`, `CallThisSelfInCodeunit` |
| `Rec` and bare self in `trigger OnRun` of a codeunit with `TableNo` | n/a, a trigger cannot be a TryFunction and `Rec` exists only in that trigger | n/a |
| `Rec`, bare self, `this.Rec` on a page | ok, `WritePageRec`, `WritePageBareSelf`, `WritePageThisRec` | ok, `CallPageRec` (`Rec` and bare; the bare call targets the source table's procedure), `CallPageThisRec` |
| The same on a page with `SourceTableTemporary` | by design, `PageTemporarySourceTable`, `WriteTemporaryPageBareSelf`, `WriteTemporaryPageThisRec` | reports, not pinned |
| `Rec`, bare self on a pageextension | ok, `WritePageExtensionRec`, `WritePageExtensionBareSelf`; `this.Rec` is n/a (AL0847) | same path, not pinned |
| `Rec` on a pageextension whose target page has `SourceTableTemporary` | known limitation, still reported, `WriteTemporaryPageExtensionRec` | reports, not pinned |
| `Rec`, bare self, `this.Rec` on a report request page | ok, `WriteRequestPageRec`, `WriteRequestPageBareSelf`, `WriteRequestPageThisRec` | same path, not pinned |
| `Rec` on an xmlport request page | ok, `WriteXmlPortRequestPageRec` | same path, not pinned |
| `Rec`, bare self in the body of a report whose request page has a `SourceTable` | ok, `WriteReportBodyRec`, `WriteReportBodyBareSelf`; `this.Rec` is n/a in a report and an xmlport body (AL0132) | same path, not pinned |
| `Rec` of a request page with `SourceTableTemporary`, on the request page and in the body of the report or xmlport | known limitation, still reported, `WriteTemporaryRequestPageRec`, `WriteTemporaryReportBodyRec`, `WriteTemporaryXmlPortRequestPageRec`, `WriteTemporaryXmlPortBodyRec` | reports, not pinned |
| Report data item by name, and through `this` | ok, `WriteDataItemNamed`, `WriteDataItemThis` | same path, not pinned |
| Target report's data item in a reportextension, by name | ok, `WriteReportExtensionDataItemNamed` | same path, not pinned |
| Report data item with `UseTemporary` | by design, `WriteTemporaryDataItemNamed` | reports, not pinned |
| Bare self in a data item | n/a, only data item triggers have that scope | n/a |
| Xmlport table element by name | ok, `WriteXmlPortElementNamed`; through `this` is n/a (AL0161), bare is n/a (AL0118) | same path, not pinned |
| Xmlport table element with `UseTemporary` | by design, `WriteTemporaryXmlPortElementNamed` | reports, not pinned |
| Query data item | n/a, the data item name is not in scope in a query procedure (AL0118) | n/a |
| Assignment syntax `Proc := Value`, `Obj.Proc := Value`, `this.Proc := Value` | ok for `Modify`, `Delete`, `DeleteAll`, `Truncate` and `DeleteLink`: `WritePropertySyntax`, `WritePropertySyntaxBareSelf`, `WritePropertySyntaxThisSelf`, `WriteTruncatePropertySyntax`; the other write built-ins are n/a (SDK facts) | ok, `CallPropertySyntax`, `CallThisSelfPropertySyntax` |

#### Not pinned

Each takes the same path as a pinned form:

- Bare self on an xmlport request page, and `Rec` or bare self in an xmlport body: as on the report request page and in the report body.
- Bare self in the temporary pageextension, request page and body cases, and `this.Rec` on the temporary request page: they bind to the same synthesized `Rec` as the pinned `Rec` form.
- A data item added by a reportextension: as the target report's data item.

## Deliberate non-reports

- Calls in ordinary methods that are not themselves TryFunctions, and calls in triggers, which cannot be TryFunctions. A bare write and a bare `Validate` in a field trigger of a table are pinned by `BareSelfInFieldTrigger` (`NoDiagnostic/`) for both diagnostics.
- Safe built-in methods not on either classification list.
- Whether a custom or potential method actually modifies the database; no transitive analysis is performed.
- Direct writes (PC0040) on temporary records and on tables with `TableType = Temporary`. PC0041 does not check temporariness: `Validate` and procedure calls on such a record still report, because the trigger or procedure they run can write to other tables. Pinned by `CallTemporaryRecord`.
- Built-ins on non-record receivers, such as `List.Insert`, `TextBuilder.Insert` and `HttpClient.Delete`.
- `RecordRef` writes. Whether a `RecordRef` is temporary is only known at runtime, so the shared receiver resolver cannot safely classify it. The write is not reported as a potential write either. No other receiver form takes this path: every form in the table above that compiles resolves to a table. Pinned by `WriteRecordRef`.

## Known issues

- The potential-write list is a heuristic. Built-in platform methods added in future versions may require review and explicit inclusion.
- A write through the `Rec` of a pageextension or request page with a temporary source table, or of the report or xmlport body that owns such a request page, is reported although it stays in memory: the compiler types that `Rec` as a regular record (SDK facts). Resolving it needs the property of the page behind the synthesized `Rec`, which `GetReceiverTableType` does not expose ([#840](https://github.com/ALCops/Analyzers/issues/840)).
- A write or call inside a conditional expression (`Done := Flag ? MyRecord.Insert() : false`) is reported by neither rule, whatever the receiver form, because the SDK `OperationWalker` does not descend into it. Pinned by `NoDiagnostic/WriteInConditionalExpression`. The walker skips `is` and `as` expressions the same way, not pinned. Tracked by the walker audit ([#642](https://github.com/ALCops/Analyzers/issues/642)).
- Database writes through built-ins without a record receiver, such as `DataTransfer.CopyRows` and `CopyFields` or `IsolatedStorage.Set` and `Delete`, are reported by neither rule: PC0040 requires a record receiver, and these method names are not on the potential-write list ([#865](https://github.com/ALCops/Analyzers/issues/865)).
- Run-trigger calls on temporary records (`TempMyRecord.Insert(true)`, `Modify(true)`, `Delete(true)`, `DeleteAll(true)`, `ModifyAll(..., true)`) are reported by neither rule, although the trigger they run can write real tables: PC0040 exempts the temporary record, and these names are not on the potential-write list ([#866](https://github.com/ALCops/Analyzers/issues/866)).

## SDK facts

- `PageObjectMembers` passes the page's `SourceTableTemporary` to the synthesized `Rec`; `PageExtensionBaseObjectMembers`, `RequestPageObjectMembers`, `ReportObjectMembers` and `XmlPortObjectMembers` pass `isTemporary: false` (the same at the 12.0 floor).
- A `TableType = Temporary` table is not flagged on the record type; the exemption for its self forms comes from `ITableTypeSymbol.IsTemporary()` on the resolved table.
- A record built-in compiles in assignment form when `Binder.BindAssignmentStatement` binds the target to a method with exactly one parameter, and it is then an ordinary invocation. `Modify`, `Delete`, `DeleteAll` and `Truncate` (one optional parameter) and `DeleteLink` (one required parameter) qualify. `Insert` and `DeleteLinks` bind to a parameterless method (AL0129), `CopyLinks` has two one-parameter overloads and fails overload resolution (AL0126), and `ModifyAll`, `Rename`, `AddLink` and `Validate` take more than one parameter (AL0135). The binder logic is the same at the 12.0 floor, where `Truncate` does not exist yet.
- `this` reaches a report's data item (`this.MyDataItem.Insert()`) but not an xmlport's table element (AL0161).

## Test notes

- Fixtures that extend an object declared in the same file are gated on runtime 13.0, and fixtures that use `this` or a conditional expression on 14.0.
- Fixtures that pin a known issue describe today's behaviour, not wanted behaviour; move them to the other folder when the gap is resolved.
