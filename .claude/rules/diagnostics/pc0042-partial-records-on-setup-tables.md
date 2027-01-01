---
paths:
  - "src/ALCops.PlatformCop/**/PartialRecordsOnSetupTables*"
  - "src/ALCops.PlatformCop.Test/Rules/PartialRecordsOnSetupTables/**"
---

# PC0042: PartialRecordsOnSetupTables

## Purpose

Reports `SetLoadFields`/`AddLoadFields`/`SetBaseLoadFields` on a setup or reference table when a read on the same variable follows. The server data cache serves these tables to every caller after one full read, so a partial read saves nothing and adds one SQL statement per distinct field list, again after every eviction. Counterpart of PC0030, which recommends partial records for loops over many rows.

Registers `RegisterCodeBlockAction` on method/trigger bodies; main type `PartialRecordsOnSetupTables` with the `LoadFieldsWalker` operation walker.

**References:**
- [Issue #730](https://github.com/ALCops/Analyzers/issues/730) and its [investigation report](https://github.com/ALCops/Analyzers/issues/730#issuecomment-8231067523) (BC 29.2, BCPerfTool)
- [Issue #531 investigation report](https://github.com/ALCops/Analyzers/issues/531#issuecomment-7080398726): loops gain, single reads do not, and a partial read that is not a full-primary-key lookup bypasses the cache
- [MS Docs: Using Partial Records](https://learn.microsoft.com/en-us/dynamics365/business-central/dev-itpro/developer/devenv-partial-records)
- [Duilio Tacconi: partial records vs NST caching](https://duiliotacconi.com/2026/09/07/partial-record-vs-nst-caching-the-strange-case-of-calculate-low-level-code/)

## Design decisions

| Decision | Rationale |
|---|---|
| Two table groups in Common: `TableHelper.IsSingletonSetupTable` (single Code key named `Primary Key`/`PrimaryKey`, or a parameterless `GetRecordOnce`) and `IsReferenceTable` (single Code key named `Code`/`Name`, or a namespace ending in `.Setup`). `IsSetupOrReferenceTable` stays their union, and an `AutoIncrement` key field vetoes all three | The two groups need different guards: one row can never repay a partial read, several rows can when they are looped over. The union keeps the PC0030 exemption unchanged |
| Singleton: no bail-outs. A `Next` loop or an argument pass does not suppress, and local and global variables are both reported | With one row there is nothing to gain from fewer columns whatever happens next. The Base App keeps the setup record in a global (`GLSetup.SetLoadFields(...); GLSetup.GetRecordOnce();`), so a locals-only rule would miss a common shape |
| `Get`, `GetBySystemId` and `GetRecordOnce` are reported too, not only the reads that bypass the cache | A partial `Get` stays cached but gains nothing on one row (about 6 µs against 3 µs for a full read). N distinct field lists cost N+1 statements per eviction instead of 1 |
| Reference tables: locals only; parameters, globals, `Rec`/`this`/bare self and the synthesized `OnRun` `Rec` are not reported. Also quiet when the variable has a built-in `Next` or is passed as an argument | The table has many rows, so a loop may repay the partial read: that is PC0030 territory (posting setups looped over in the Base App). The callee or another method may hold the loop, and a global can be iterated anywhere. `Codeunit.Run(Codeunit::X, V)` makes the `OnRun` `Rec` the caller's own record, so a partial read there can drive a loop in the caller, as with a parameter. A singleton `OnRun` `Rec` stays reported |
| The `Next` and argument guards look at the whole body, not only at what follows the read | Simpler than ordering them on the path and strictly quieter. An argument to any call counts, built-ins included (`Other.Copy(V)`, `Page.Run(0, V)`), except `Clear` |
| Report on the load-fields call, once per call however many reads follow; two calls before one read give two diagnostics | The call is what the developer removes |
| One ID with two reasons in placeholder `{2}` | Same advice and same fix; only the reason differs per group |
| `SetBaseLoadFields()` counts although it never takes an argument; `SetLoadFields()` and `AddLoadFields()` without arguments do not | `SetBaseLoadFields` always selects a subset (the base table fields). `SetLoadFields()` returns to loading every field |
| `Reset()`, `Clear(var)`, `ClearAll()` or `SetLoadFields()` between the call and the read cancels the pending call; a `var` argument or a table procedure in between does not | Those four start the variable over (`ClearAll` is treated so without a measurement, as the quiet choice). A callee might, but the singleton group has no hand-off guard by design |
| `if` and `case` branches are walked from the same state and merged with a union | A call in one branch must not pair with a read in the exclusive one, while a call in one branch does reach a read after the join. Loops are a single pass without a fixed point |
| `exit` and the flow-terminating built-ins (`Error`, `FieldError`, via Common `FlowTerminatingBuiltIns`) drop the pending calls | No read after them is on the same path, so `if X then begin V.SetLoadFields(A); Error('x'); end; V.Get();` must stay quiet. A collectible `Error(ErrorInfo)` or an `asserterror` can continue; treating them as terminating only makes the rule quieter |
| Receivers are matched by symbol. Inside a table or tableextension the bare form, `Rec` and `this` are normalized to the table symbol | The three forms bind to different symbols for one instance, so symbol equality alone would not pair `Rec.SetLoadFields(...)` with `Get()`. They are object-scope, so they count as globals: singleton only |
| Names inside expressions the SDK walker skips (`is`, `as`, conditional) count as a hand-off | The walker never sees a `Next` or an argument in there; on a reference table that would be a false positive |
| PC0031 may report the same call; neither suppresses the other | The findings are independent (a full-field write after the read, and the table being cached), and both fixes remove the same statement |
| Locked reads (`LockTable()`, `ReadIsolation`) are reported like any other read | The private cache does not change that the table has one or a few rows, and the saving of a narrower column list on a single locked row is below measurement |
| Severity Info, category Performance, enabled by default, not configurable | Each site costs little and Microsoft's own Base App uses the pattern, so it is advice rather than an error |
| Version gate `Spring2021OrGreater`; full netstandard2.1 support | Same as PC0030 and PC0031: `SetLoadFields` arrived with runtime 6.0 |
| Table extensions covered through the receiver type; page and pageextension `Rec` counts as a global | `GetReceiverTableType` resolves a tableextension to its target table |

## Deliberate non-reports

- `RecordRef`: the table is not known statically.
- Cross-method flows: the call in one procedure and the read in another.
- Parameters and named return values: the caller may own the loop or the field selection.
- Reference tables on global variables, `Rec`, `this`, bare self and the synthesized `Rec` of a `TableNo` codeunit `OnRun`, and in loops.
- Temporary records and tables whose `TableType` is not `Normal`: no SQL and no data cache.
- Master data (key named `No.`) and every other table outside the two groups.
- A load-fields call without a following read, or followed only by `Count`/`IsEmpty`.

## Known issues

- A partner table with a single Code key named `Primary Key` that holds many rows is treated as a singleton and reported in loops as well. Accepted: the name is the convention for one-row tables.
- Setup tables outside both recognizers stay quiet, for example a posting setup outside a `.Setup` namespace. Accepted: missed advice only.
- "The setup table has large fields" is not a false positive: Blob and Media content is never loaded with the record, with or without `SetLoadFields`.
- `exit(V)` and `Other := V` are not hand-offs on a reference table, unlike in PC0030: only a `Next` or an argument silences the rule, so a record returned to a caller that iterates it is still reported.
- A reference record that loops over itself inside one of its own table procedures (`V.FindSet(); V.ProcessAll();`) is not recognized as iterated.
- An `exit` or `Error` inside a `while`/`for`/`foreach` body that may run zero times drops the load-fields calls made before the loop (`V.SetLoadFields(x); while Cond do begin DoWork(); exit; end; V.Get();` is not reported). Accepted false negative on an exotic shape.
- A read inside a conditional, `is` or `as` expression never confirms a pending call (`Found := UseIt ? V.Get() : false;`): the SDK `OperationWalker` does not descend into them, tracked by the walker audit ([#642](https://github.com/ALCops/Analyzers/issues/642)). Accepted false negative.
- A page extension on a page with `SourceTableTemporary` sees `Rec` as a regular record, because the SDK drops the temporary flag there (`PageExtensionBaseObjectMembers`).

## Test notes

- Bare calls in a field trigger of a singleton setup table are reported like in a procedure: `BareSelfInFieldTrigger` (`HasDiagnostic/`).
- The `this` and conditional-expression fixtures are gated on runtime 14.0, the tableextension fixtures on 13.0.
- `Message/` holds one unmarked fixture per message variant; the test asserts the full text and that several reads give one diagnostic.
- `HasFix` passes the id string to `TestCodeFix` instead of the descriptor: only the string overloads select the action by title, and the title is part of the assertion.

## CodeFix: PartialRecordsOnSetupTablesCodeFixProvider

| Decision | Rationale |
|---|---|
| Remove the whole load-fields statement | Without it the read loads the full record, which is the advice |
| No fix when the statement is not in a statement list (single statement of an `if`/`else`/`case`/loop) or when the call is part of a larger expression | Removing it would need a rewrite of the parent, or change a value the code uses |
| No fix when the statement `ContainsDirectives`; directives on the next statement are untouched | A directive before the statement is its leading trivia and would be deleted with it. One after it belongs to the next token, so it survives |
| The title names the removed method (`ALCops: Remove AddLoadFields`); the equivalence key does not | The diagnostic covers three methods. With the name in the key, Fix All would fix only the calls of one method. The Fix All group has its own method-neutral title, because it removes the calls of all three |
| `KeepNoTrivia`: the whole statement goes, including a trailing same-line comment and a comment or blank line directly before it | Same as the PC0031 fix; keeping the leading trivia would leave stray indentation before the next statement |
| `WellKnownFixAllProviders.BatchFixer` | Statements sit in a plain `SyntaxList`, where the merger keeps adjacent deletions, so all calls go in one pass (`HasFixAll/ThreeCallsInOneDocument` removes two adjacent ones) |
