---
paths:
  - "src/*.Test/**"
---

# Testing Guide for ALCops Analyzers

Tests use **NUnit 4.1.0** with **ALCops.RoslynTestKit** (version in `Directory.Packages.props`) to test AL code analyzers for Business Central. All test projects target **net10.0**; CI additionally runs them against the netstandard2.1 and net8.0 analyzer binaries via `NavTargetFramework`. Each of the 6 analyzer/test project pairs follows the namespace pattern `ALCops.{Cop}.Test`.

For running tests and the step-by-step flow for a new rule: use `/new-analyzer` / see CLAUDE.md for `dotnet test` filters.

## Directory Layout per Rule

Each rule has its own directory under `Rules/` in the test project:

```
src/ALCops.{Cop}.Test/
├── AssemblyInfo.cs                          # [assembly: Parallelizable(ParallelScope.All)]
├── ALCops.{Cop}.Test.csproj
└── Rules/
    └── {RuleName}/
        ├── {RuleName}.cs                    # Test class (same name as directory)
        ├── HasDiagnostic/
        │   ├── SomeViolation.al             # AL code that SHOULD trigger the diagnostic
        │   └── AnotherViolation.al
        ├── NoDiagnostic/
        │   ├── CorrectUsage.al              # AL code that should NOT trigger the diagnostic
        │   └── AnotherCorrectUsage.al
        └── HasFix/                          # Only when a CodeFixProvider exists
            └── {TestCaseName}/
                ├── current.al               # Code before the fix
                └── expected.al              # Code after the fix
        └── HasFixAll/                       # Every CodeFixProvider: Document and Project scope cases
            └── {TestCaseName}/
                ├── current.al               # Code with multiple [|...|] markers
                └── expected.al              # Code after batch fix
```

## Test Class Template

Template for a new test class: `.claude/skills/new-analyzer/references/test-class-template.md` (used by `/new-analyzer`). Existing test classes follow it exactly; copy a sibling when in doubt.

## Diagnostic Marker Syntax in .al Files

Markers use `[|...|]` to delimit the exact span where a diagnostic is expected (or verified absent).

HasDiagnostic files: markers indicate expected diagnostic locations.

```al
codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyTable;
    begin
        if [|MyTable.Count() > 1|] then;
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
    }
}
```

Multiple markers per file are valid:

```al
codeunit 50101 "My Codeunit"
{
    var
        MyCodeunit: Codeunit [|50100|];
        MyPage: Page [|50100|];
}
```

NoDiagnostic files: markers indicate locations verified clean.

```al
codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyTable;
    begin
        if [|MyTable.Count() = 2|] then;
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
    }
}
```

HasFix files use current/expected pairs:

- `HasFix/{TestCaseName}/current.al` has `[|...|]` markers showing where the diagnostic occurs.
- `HasFix/{TestCaseName}/expected.al` has the corrected code with no markers.

## Assertion Methods

| Method | Purpose |
|---|---|
| `_fixture.HasDiagnosticAtAllMarkers(code, diagnosticId)` | Assert diagnostic reported at every `[|...|]` marker |
| `_fixture.NoDiagnosticAtAllMarkers(code, diagnosticId)` | Assert NO diagnostic at any `[|...|]` marker |
| `fixture.TestCodeFix(currentCode, expectedCode, diagnosticDescriptor)` | Assert single code fix transforms current into expected |
| `fixture.TestFixAll(currentCode, expectedCode, diagnosticId, codeFixIndex, equivalenceKey, scope, hostVerification)` | Assert `FixAllProvider` transforms current into expected across ALL `[|...|]` markers in one pass. Optional `scope` (`FixAllScope`, default `Document`; `Project`/`Workspace` re-run the analyzers over the whole compilation like the editor's "Fix All in Project"). Optional `hostVerification` (`FixAllHostVerification`, default `TextEdits` also replays the editor's text-edit diff against the original documents; `None` opts out; `TextEditsOnReparsedText` forces the syntax-tree diff fallback) |

## What the harness does not catch

- **Analyzer exceptions.** `HasDiagnosticAtAllMarkers` and `NoDiagnosticAtAllMarkers` filter the reported diagnostics by the requested ID. An analyzer that throws produces the SDK's `AD0001` instead, which the filter discards, so `NoDiagnostic` passes and `HasDiagnostic` fails with "no diagnostic at marker" rather than with the exception. A rule that crashed on every compilation of older SDKs once stayed green in CI for months this way. When a rule behaves unexpectedly, assert the absence of exceptions with `fixture.NoException(code)`; it takes raw AL, so strip the `[|` and `|]` markers first or the parse errors trip `ThrowsWhenInputDocumentContainsError`.
- **Empty markers.** `[||]` at the start of a file asserts nothing: `NoDiagnosticAtAllMarkers` checks only the marked span, so the analyzer may fire anywhere else and the test still passes. In a `NoDiagnostic` fixture wrap the exact span the rule would report (copy the span convention from the rule's `HasDiagnostic` fixtures), and confirm a new regression fixture fails before the analyzer change.
- **Marker matching is `IntersectsWith`.** A marker anywhere inside the reported node satisfies the assertion, so a marker that is too wide or too narrow still passes. Keep markers on the node the analyzer targets.
- **Fix fixtures the analyzer never reports.** `TestCodeFix` creates the diagnostic at the marker itself when the analyzer reports none, so a `HasFix` fixture can pass for a shape that never gets a diagnostic. Verify new fix fixtures with `HasDiagnosticAtAllMarkers` or a one-off run of the analyzer over them. `TestFixAll` does count the reported diagnostics.

## The host without Microsoft.Dynamics.Nav.Analyzers.Common

The AL hosts resolve `Microsoft.Dynamics.Nav.Analyzers.Common` only when one of Microsoft's cops is configured (`common-library.md`). The ApplicationCop, LinterCop and PlatformCop test projects copy that assembly next to the tests (`Private=True`, for the helpers that still need it), and the BCApps scan probes the Dev Tools folder for it, so neither can show a rule that fails without it. Two tests cover the gap, except for indirect use: a cop rule that calls `MandatoryAffixes.GetAffixes` or `GetPermissionSetDocuments` references only Common, so it passes both tests and still fails in such a host. Check new callers of those helpers by eye.

- `AnalyzersCommonDependencyIsConfined` (`src/ALCops.Common.Test/Conventions/`, linked into every test project) reads the metadata of the assembly under test and compares the types it uses from `Microsoft.Dynamics.Nav.Analyzers.Common` with a fixed list. It needs no host and covers code that no test executes.
- `ManifestHelperTests` runs in `ALCops.Common.Test`, which does not reference the assembly, so a call into it throws the same `FileNotFoundException` as in the host. Do not add the reference to that project; a test there fails when the assembly can be loaded.

## Testing Code Fixes

`HasFix` / `HasFixAll` test methods and their `current.al` / `expected.al` layout: `.claude/skills/new-codefix/references/hasfix-tests.md` (used by `/new-codefix`). Key rule: `TestCodeFix` takes the `DiagnosticDescriptor` object, `TestFixAll` takes the ID string.

From RoslynTestKit 1.7.0, `TestCodeFix` and `NoCodeFix` pass every fixable diagnostic on the located span to the `CodeFixContext` (descending severity, the located one first on ties), as the editor host does, so a provider that ignores `Diagnostics[1..]` fails its HasFix test.

From RoslynTestKit 1.7.1, `TestFixAll(..., scope: FixAllScope.Project)` tests "Fix All in Project" on a multi-document `/*EOD*/` fixture (see below). The markers of all documents are counted together against the diagnostics of the whole test project, and `expected.al` carries every segment. Every FixAll result is verified twice: by applying it to the workspace and by replaying the text edits the editor host would send. What the harness cannot model is drift between the editor's buffer and the server's workspace snapshot (unsaved edits, an earlier fix the server has not seen yet), so a green FixAll test does not prove the result in VS Code.

### Multi-document fixtures

A fixture can hold several documents of one project, separated by a line containing exactly `/*EOD*/`. The first segment is the document under test; the others are extra project files, for example an object declared in another namespace that a fix resolves from the compilation. `expected.al` carries the same segments, because the harness appends the other documents after the fixed one when comparing. Each segment is trimmed, so put no blank lines around the separator and end the file without a trailing newline.

### Directive fixtures (mandatory for fixes that remove, move or rebuild nodes)

Such a fix ships a fixture for each of these around the edited node (or, where the node cannot carry one, around its closest sibling):

1. an active `#if not CLEAN25 ... #endif`;
2. an inactive `#if CLEAN25 ... #endif` (disabled text);
3. a `#pragma warning disable ... restore` pair;
4. a `#region ... #endregion` pair.

Each one is a `HasFix` case whose `expected.al` keeps every directive line, a `NoFix` case (`fixture.NoCodeFix(code, descriptor)`, LC0095 layout) when the fix bails out, or a `NoDiagnostic` case when the analyzer itself declines (FC0004). Tests define no preprocessor symbols, so `#if CLEAN25` is disabled text and `#if not CLEAN25` keeps its contents as real nodes; the two exercise different trees. Confirm a directive `HasFix` case fails when `expected.al` omits one directive line, or it may pass for the wrong reason. The policy behind this is in `codefix-development.md` (Compiler directives and disabled text).

## Version-Conditional Test Skipping

### Skipping an entire test method (net8.0-only rules)

When a rule is entirely net8.0-only (e.g., it depends on SDK APIs absent in netstandard2.1), use `RequireMinimumVersion` at the top of each test method. This skips ALL test cases when the loaded SDK version is too low, with no arrays to maintain:

```csharp
[Test]
[TestCase("LocalLabel")]
[TestCase("GlobalLabel")]
[TestCase("TableFieldCaption")]
public async Task HasDiagnostic(string testCase)
{
    RequireMinimumVersion("16.0",
        "LC0091 requires net8.0 SDK APIs (ExtensionObjectFoldingUtilities, GetLabelTextConstLanguageSymbolId)");

    var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
        .ConfigureAwait(false);

    _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.{DiagnosticIdConstant});
}
```

Version 16.0 corresponds to the net8.0 SDK. Adding new `[TestCase]` attributes requires no other changes.

### Skipping specific test cases

When only SOME test cases require a minimum version (e.g., a specific AL syntax feature), use `SkipTestIfVersionIsTooLow` with an explicit list of affected test cases:

```csharp
[Test]
[TestCase("ConditionalExpressionNested")]
[TestCase("RegularCase")]
public async Task HasDiagnostic(string testCase)
{
    SkipTestIfVersionIsTooLow(
        ["ConditionalExpressionNested"],  // only these test cases are skipped
        testCase,                          // current test case
        "14.0",                            // minimum version
        "This test requires .NET 8 or higher due to Conditional Expressions.");  // reason (optional)

    var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
        .ConfigureAwait(false);

    _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.{DiagnosticIdConstant});
}
```

**Prefer `RequireMinimumVersion` over `SkipTestIfVersionIsTooLow`** when all test cases in a method share the same version requirement. The array-based approach requires maintaining duplicate lists that must stay in sync with `[TestCase]` attributes.

### Why `#if` pragmas don't work in test projects

Test projects always compile as `net10.0`, so `NETSTANDARD2_1` is never defined. The version difference is a runtime property of which SDK DLL gets loaded (CI tests against the netstandard2.1, net8.0 and net10.0 analyzer binaries), so it must be a runtime check.

### Running the tests against the other SDK binaries locally

`dotnet test` runs the net10.0 SDK only. To reproduce a CI failure on another analyzer binary, build the cop as CI does and point the test project at that output:

```bash
dotnet build src/ALCops.{Cop}/ALCops.{Cop}.csproj -c Release -p:ContinuousIntegrationBuild=true --no-incremental
GITHUB_ACTIONS=true dotnet test src/ALCops.{Cop}.Test -c Release -p:NavTargetFramework=net8.0 --filter "FullyQualifiedName~{RuleName}"
```

Under `GITHUB_ACTIONS=true` the test project references the cop's `bin/Release/{tfm}` DLLs by `HintPath`. The net8.0 run works locally; the netstandard2.1 run fails locally with a `MissingMethodException` inside RoslynTestKit (the test project loads the net10.0 CodeAnalysis assembly), which is pre-existing and not a rule failure. CI test results are downloadable with `gh run download <runId>` as `test-results-<sdk>/TestResults_<sdk>.trx`; a failure reported at `Line:0 Col:0` is a diagnostic on a symbol without a source location, such as the module symbol.

### The 17.0.x SDKs cannot read JSON through System.Text.Json in a test

The released 17.0.x SDKs target net8.0 but reference System.Text.Json 10. That assembly ships next to the compiler, so the hosts have it; the test host has only the version of the net8.0 runtime. SDK code that uses it fails there and nowhere else: an analysis view definition gives AL0999, and the `Directory.App.Props.json` reader adds a "could not load" diagnostic to its list and returns no props.

- A fixture that needs such a file to compile is gated with `RequireMinimumVersion("17.10", ...)`, as in `HasDiagnosticWithAnalysisViewDefinition` (FormattingCop).
- When older SDKs can run the test, do not gate by version, which would skip them too: `ManifestHelperTests` ignores the test only when the System.Text.Json version the SDK references cannot be loaded.

## Testing Analyzers with File System Dependencies

Analyzers that access `Compilation.FileSystem` (e.g., to read XLIFF translation files) need a virtual file system during tests. Use `MemoryFileSystem` (SDK built-in) injected via `AnalyzerTestFixtureConfig.FileSystem` (requires RoslynTestKit 1.1.0+):

```csharp
using Microsoft.Dynamics.Nav.CodeAnalysis;

private static readonly byte[] EmptyXliffContent = System.Text.Encoding.UTF8.GetBytes(
    """
    <?xml version="1.0" encoding="utf-8"?>
    <xliff version="1.2" xmlns="urn:oasis:names:tc:xliff:document:1.2">
      <file datatype="xml" source-language="en-US" target-language="da-DK" original="TestApp">
        <body><group id="body"></group></body>
      </file>
    </xliff>
    """);

private static AnalyzerTestFixture CreateFixtureWithEmptyXliff()
{
    var files = new Dictionary<string, byte[]>
    {
        { "Translations/TestApp.da-DK.xlf", EmptyXliffContent }
    };
    var fileSystem = new MemoryFileSystem(files);

    return RoslynFixtureFactory.Create<Analyzers.MyAnalyzer>(
        new AnalyzerTestFixtureConfig
        {
            FileSystem = fileSystem
        });
}
```

Key details about `MemoryFileSystem`:
- Keys use **forward slashes** (e.g., `"Translations/TestApp.da-DK.xlf"`)
- `GetDirectoryPath()` always returns `""` (empty string)
- Accepts `Dictionary<string, byte[]>` in constructor

## Multi-project workspaces

A rule that follows symbols into another app's source (callee bodies, declaring syntax) needs a test where that app is a project in the same workspace, not a symbol package: `AnalyzerTestFixtureConfig.DependencyProjects` (RoslynTestKit 1.6.0+) adds each `DependencyProject(name, code)` as a project that the test project references. Dependency compile errors are not reported, and `ProjectInfoCustomizer` applies to the test project only. Assert `NoException` alongside the diagnostic assertion, because the failure mode is an exception on the foreign syntax tree (`symbol-resolution.md`).

## Custom Compilation Options

For tests that need non-default compilation settings (e.g., OnPrem target):

```csharp
[TestCase("HttpClientHandler")]
public async Task NoDiagnosticWithTargetOnPrem(string testCase)
{
    var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
        .ConfigureAwait(false);

    var fixture = RoslynFixtureFactory.Create<Analyzers.{AnalyzerClassName}>(
        new AnalyzerTestFixtureConfig
        {
            CompilationOptions = new CompilationOptions(target: CompilationTarget.OnPrem)
        });

    fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.{DiagnosticIdConstant});
}
```

This requires `using Microsoft.Dynamics.Nav.CodeAnalysis;` for `CompilationOptions` and `CompilationTarget`.

## Testing rules that are `isEnabledByDefault: false`

Rules declared with `isEnabledByDefault: false` never run in tests unless a ruleset explicitly enables them. Inject a co-located ruleset JSON fixture via `AnalyzerTestFixtureConfig.RuleSetPath` (requires RoslynTestKit 1.4.0+, which loads the ruleset and applies it to the compilation's diagnostic options).

Add a `{RuleName}.ruleset.json` next to the test class in its `Rules/{RuleName}/` folder:

```json
{
  "name": "Enable AC0013",
  "description": "Enables AC0013 for tests.",
  "rules": [ { "id": "AC0013", "action": "Info" } ]
}
```

Set `action` to the rule's default severity (`Info`, `Warning`, etc.) to enable it. Then wire it in `Setup` (compute `_testCasePath` **before** creating the fixture, since the path feeds `RuleSetPath`):

```csharp
[SetUp]
public void Setup()
{
    _testCasePath = Path.Combine(
        Directory.GetParent(Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
        Path.Combine("Rules", nameof(MyRule)));

    _fixture = RoslynFixtureFactory.Create<Analyzers.MyRule>(
        new AnalyzerTestFixtureConfig
        {
            RuleSetPath = Path.Combine(_testCasePath, $"{nameof(MyRule)}.ruleset.json")
        });
}
```

The ruleset JSON resolves via the same source-tree absolute path as the `.al` fixtures, so no `CopyToOutputDirectory` is required. For code-fix tests, pass `RuleSetPath` on `CodeFixTestFixtureConfig` too.

## Naming Conventions

| Element | Convention | Example |
|---|---|---|
| Test class name | Matches rule directory name | `UseQueryOrFindWithNextInsteadOfCount` |
| Test method (positive) | `HasDiagnostic` | Always this exact name |
| Test method (negative) | `NoDiagnostic` | Always this exact name |
| Test method (code fix) | `HasFix` | Always this exact name |
| Test method (fix all) | `HasFixAll` | Always this exact name |
| Test method (fix all, project scope) | `HasFixAllInProject` | Always this exact name; same `HasFixAll/{TestCaseName}/current.al` + `expected.al` layout |
| Test method (fix all, project scope, re-parsed diff base) | `HasFixAllInProjectOnReparsedText` | Always this exact name; same `HasFixAll/{TestCaseName}/` layout |
| TestCase parameter | PascalCase, describes the scenario | `"RecordCountEqualsOne"` |
| .al fixture file | `{TestCaseName}.al`, matching the TestCase value | `RecordCountEqualsOne.al` |
| HasFix directory | `{TestCaseName}/current.al` + `expected.al` | `GlobalVariable/current.al` |
| HasFixAll directory | `{TestCaseName}/current.al` + `expected.al` | `RemoveTwoParametersFromSingleMethod/current.al` |

## Writing AL Fixture Files

Rules for .al fixtures:

1. Use object IDs in the 50000-50199 range (test object range).
2. Include all dependent objects in the same file (tables, enums, codeunits needed by the test).
3. Keep fixtures minimal: only include code relevant to the rule being tested.
4. Place `[|...|]` markers precisely around the syntax node the analyzer targets.
5. Every `HasDiagnostic` fixture must have at least one marker. Every `NoDiagnostic` fixture must also have markers (on the same kind of syntax node, but in a valid scenario).
6. Receiver-relevant rules (those that detect record method calls, user procedure calls or field access) need the receiver-form fixture set: `{Scenario}NamedVariable`, `{Scenario}RecSelf`, `{Scenario}BareSelf`, `{Scenario}ThisSelf`, the `InTableExtension` variants, `{Scenario}OnRunRec` (a codeunit with `TableNo` writing through `Rec` in `trigger OnRun`), and `{Scenario}PageRec` where the rule can apply to pages or request pages (background in `receiver-forms.md`: bare self binds with a null instance only inside tables and tableextensions, `Rec` is a local rather than a global in `OnRun`). Every `this` fixture must be version-gated with `SkipTestIfVersionIsTooLow([...], testCase, "14.0", "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).")`. A rule that reads table keys also needs one fixture whose table has **no** `keys` section: the compiler synthesizes a primary key that `ITableTypeSymbol.Keys` never lists.
   A rule that resolves user-procedure calls from syntax (`GetSymbolInfo` on identifiers or member accesses) also needs `{Scenario}PropertySyntax` fixtures for the assignment-syntax setter call: bare `Proc := Value`, a named receiver `Obj.Proc := Value`, and `this.Proc := Value` gated at 14.0 (`symbol-resolution.md`, Property-style setter calls).
7. When adding or creating tests, consider both a fixture **without** namespaces and one **with** a `namespace` declaration and a fully qualified object reference (if applicable to the analyzed syntax) — analyzers must support both, and a fixture set that only has the unqualified spelling has hidden namespace-related false negatives before. Use a generic multi-part namespace such as `MyPublisher.MyExtension.MyAppDomain`, and where relevant include fully-qualified object references (`MyPublisher.MyExtension.MyAppDomain.MyTable`). See `Rules/CasingMismatchDeclaration/HasDiagnostic/NamespacedObjectReference.al` in FormattingCop.Test for an example.
8. An extension fixture whose target is declared in the same file needs `SkipTestIfVersionIsTooLow([...], testCase, "13.0", "No support for extensions when the target itself is declared in the same module")`: AL 12 rejects an extension of a same-module object ("Another extension for target '' or the target itself is already declared in this module"). The table, page and report extension gates in `AllowInCustomizationsForOmittedFields.cs`, `CaptionRequired.cs` (ApplicationCop.Test) and `ReportLayoutPropertyLength.cs` (PlatformCop.Test) confirm it; gate every other extension kind the same way and drop the gate only after the fixture passes on the 12.0 leg.
9. A fixture with a parenthesized receiver (`(Rec).MyProcedure()`) needs a 14.0 gate: older compilers reject the shape with syntax error AL0104, which shows up only in the 12.x and 13.x CI legs.

### Fixtures must compile

RoslynTestKit rejects a fixture with compile errors (`RoslynTestKitException: Input document contains errors`). That error means the AL is wrong, not the analyzer; read the AL diagnostic before touching code. Frequent causes:

- Permission entries need object names, never ids (`tabledata 50100 = R` is AL0653); the same object twice in one `Permissions` property is AL0393; `system` entries need real system object names (AL0443).
- A wildcard `tabledata * = RIMD` compiles only inside a `permissionset`.
- A `#endregion` after the property's `;` sits outside the property and is unbalanced from the analyzer's view.
- Referenced tables, enums and codeunits must be declared in the same file.

A fixture that must not compile (a rule that runs on invalid code at editor time) uses a second `AnalyzerTestFixture` created with `ThrowsWhenInputDocumentContainsError = false`; name those test methods `*InDocumentWithErrors`.

Typical fixture structure:

```al
codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyTable;
    begin
        // The marker wraps the exact expression/statement the analyzer flags
        [|SomeCodeThatTriggersTheDiagnostic|];
    end;
}

// Supporting objects defined in the same file
table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
```

A supporting table without a `keys` section is fine, but note that it has an implicit primary key over `MyField`; add an explicit `keys` section when the rule under test must not see that field as a key.

Tests run in parallel across assemblies (`[assembly: Parallelizable(ParallelScope.All)]` in `AssemblyInfo.cs`).

### Concurrent synchronous HTTP tests

When a test deliberately starts many synchronous settings lookups, use dedicated callers (`TaskCreationOptions.LongRunning` with `TaskScheduler.Default`) and a bounded start barrier. Scheduling blocking callers with `Task.Run` can occupy the same worker pool needed by the loopback server and HTTP continuations, producing artificial five-second timeouts on small CI runners. `[NonParallelizable]` only controls NUnit scheduling; it does not isolate those workers. Keep server continuations queued in the regression fixture so inline loopback I/O cannot hide this dependency. Preserve the real timeout and assertions; do not mask starvation with retries, higher thread-pool minimums or longer production timeouts. A looping fake server must stop its `TcpListener` only after the serve loop has exited (cancel the token, await the loop, then `Stop()`): on a stopped listener `AcceptTcpClientAsync` throws `InvalidOperationException` before it checks the cancellation token, which surfaces as a teardown failure in the last test that used the server.

A test that asserts how promptly a cancelled request closes must observe the disconnect on a dedicated thread with a synchronous signal (a blocking `NetworkStream.Read` on a `LongRunning` task that sets a `ManualResetEventSlim`) and wait on that signal, not on a task. The client side of a cancellation is synchronous: `Cancel()` runs the linked-token registrations inline down to `HttpConnection.Dispose`, so the socket is closed before `Cancel()` returns. A task-based observation (`ReadAsync` continuation, then a `RunContinuationsAsynchronously` completion) needs more thread-pool hops than the `Task.Delay` it races, so on a saturated runner the timer wins even though the close happened immediately. Give the blocking read a `ReadTimeout` equal to the server's shutdown budget, because the shutdown token cannot interrupt it.

## Common Mistakes to Avoid

- **Forgetting markers in NoDiagnostic files.** Both HasDiagnostic and NoDiagnostic .al files need `[|...|]` markers. The difference is whether a diagnostic is expected at those locations.
- **Using `DiagnosticDescriptors` instead of `DiagnosticIds` for HasDiagnostic/NoDiagnostic.** `HasDiagnosticAtAllMarkers` and `NoDiagnosticAtAllMarkers` take a string diagnostic ID. `TestCodeFix` takes a `DiagnosticDescriptor` object.
- **Mismatching TestCase name and .al filename.** The `[TestCase("Foo")]` value must exactly match `Foo.al` in the corresponding subdirectory.
- **Missing supporting objects.** If your AL code references a table, enum, or other object, define it in the same .al file.
- **Not using `async Task` for test methods.** All test methods must be `async Task`, not `void` or synchronous.
- **Forgetting `.ConfigureAwait(false)`** on `ReadAllTextAsync` calls.
