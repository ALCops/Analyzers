---
paths:
  - "src/ALCops.ApplicationCop/**/DuplicatePropertyBetweenActionAndRunObject*"
  - "src/ALCops.ApplicationCop.Test/Rules/DuplicatePropertyBetweenActionAndRunObject/**"
---

# AC0036: DuplicatePropertyBetweenActionAndRunObject

## Purpose

Reports an action's `Caption`, `ToolTip`, `AboutTitle` or `AboutText` when its page or report `RunObject` target declares the same value. The action inherits the target's value when it sets none of its own, so the copy is redundant and puts a second trans-unit for the same text into the XLIFF file.

Registers `RegisterSymbolAction` on `Action` and `Change` (modify blocks); main type `DuplicatePropertyBetweenActionAndRunObject`.

## Design decisions

| Decision | Rationale |
|---|---|
| Whole rule gated on runtime 18.0 (`Fall2026OrGreater`) | Chosen over per-property gating and over no gate: runtime 18.0 introduced page `ToolTip` inheritance, and one gate keeps the rule aligned with that release. It hides `Caption` and About* duplicates on apps below 18.0, which is accepted. |
| Severity Info, enabled by default | The BC w1 29 Base App has about 2,590 `Caption` duplicates; Info surfaces them without ever breaking a CI build. |
| Label attributes (`Locked`, `Comment`, `MaxLength`) are ignored | Only the value decides what the runtime shows; comparing attributes would hide duplicates that differ in a translator comment. |
| Ordinal, case-sensitive comparison of `ValueText` | A value that differs only in case is a different trans-unit and a different caption, so it is not a copy. |
| Empty values are never reported | An empty override such as `ToolTip = ''` deliberately suppresses the inherited value; it is not a copy, even when the target is empty too. |
| `modify` blocks in page extensions are reported only when the base action sets neither the property nor its ML variant | When the base action sets its own value, the modify replaces that value; removing the modify would bring back the base value, not the target's. |
| Page customizations are excluded | Customizations are not translated, so a copy there adds no trans-unit; their action `Caption` and `ToolTip` are not even customization-modifiable. |
| A report's About* values come from its request page, found through the public `GetMembers()` | `IReportTypeSymbol` exposes no public request page; the emitter also reads report About* from the request page. |
| The target's obsolete state is ignored | The emitter writes the `RunObject*TranslationKey` attributes whatever the target's state, so the action inherits from an obsolete target too and the copy is just as redundant. AC0011 ignores the target's state for the same reason. Only an obsolete action, containing object or base action is a reason to stay silent. |
| `Caption` is skipped with the `GenerateCaptions` feature, all four properties with `AllTranslationItems` | Once the copy is removed, the compiler generates the missing property next to the `RunObject` key: a `Caption` with the action's name, or an empty `ToolTip`, `AboutTitle` or `AboutText`. The compiler does not tell which of the two the client shows, so the copy is not known to be redundant and removing it may change the visible text. Conservative, and it mirrors AC0011, which requires an own caption there. `AllTranslationItems` only has this effect together with a translation file feature, which `ShouldGenerateAllTranslationItems` includes. |
| CodeFix removes the reported property | The value the runtime shows stays the same, because the action falls back to its target; see the CodeFix section. |

## Deliberate non-reports

- Groups, areas, `actionref`s, custom actions, system actions and file-upload actions: only `ActionKind.Action` has a `RunObject` fallback.
- `RunObject` targets other than pages and reports (codeunits, xmlports, queries): they have no caption fallback.
- Obsolete actions, obsolete modify blocks and obsolete base actions, including those in an obsolete page.
- `Caption` in apps with the `GenerateCaptions` feature, and all four properties in apps with `AllTranslationItems` and a translation file feature. A `modify` block follows the features of the app that contains it, although the compiler generates nothing for the block itself; accepted to keep one check.
- An action property with an empty value, whatever the target declares.
- A target that does not declare the property, or declares only its ML variant: there is nothing to duplicate.
- An action that sets only the ML variant: the compiler rejects `Caption` together with `CaptionML` (AL0428), so ML values are never compared.
- `modify` of a page control: the base page's actions are searched by name, and AL rejects a control and an action with the same name on one page (AL0155), so a control modify finds no action.

## Known issues

- An action in a referenced app's report target reads About* from the request page, which `ReferenceReportTypeSymbol.GetMembers()` omits, so About* duplicates against a report consumed as a symbol package are not reported. A report from another project in the same workspace binds as a source symbol and is reported. The test harness only offers workspace dependency projects, so the symbol-package case has no fixture.
- A `modify` of an action from a referenced symbol package is never reported, because that action's `RunObject` value is a string, not an object symbol (see SDK facts). The most common kind of `modify` block, on a Base Application action, is therefore not reported; one is reported only when the base app is a source project in the workspace.
- The generated-properties guard reads the compiler features of the app that contains the `modify` block, while the base action's metadata is built with the base app's features. When the base app uses a feature that the extension does not, a `modify` that copies the target's value is reported and the fix removes it: `Caption` when the base app uses `GenerateCaptions`, and all four properties (`Caption`, `ToolTip`, `AboutTitle`, `AboutText`) when it uses `AllTranslationItems` with a translation file feature. Accepted: it needs the base app as a source project in the same workspace, and `CompareProperties` reads only the extension's compilation options.
- A `modify` of an action that another page extension added is not reported: `IPageBaseTypeSymbol.FlattenedActions` of the base page lists only the page's own actions.
- The base-action guard looks at the base action only. When two page extensions modify the same property of the same action, the one that equals the target's value is reported although removing it would reveal the other extension's value, not the target's; accepted because it needs two extensions on one action property.

## SDK facts

- The emitter writes `RunObject*TranslationKey` attributes for an `ActionKind.Action` with a page or report `RunObject`, mapping `Caption`, `AboutTitle`, `AboutText` and `ToolTip` to the target; for a report target, About* map to `ReportTypeSymbol.RequestPage` (`Microsoft.Dynamics.Nav.CodeAnalysis.Emit/PageBaseMetadataEmitter.cs` lines 20-26 and 286-327, verified against `../nav-sdk-source` net10.0 at `v30.0.44.47290-prerelease`).
- `PageBaseMetadataEmitter.WriteAction` calls `ObjectMetadataEmitter.EnsurePresenceOfAllLabelProperties` right after `WriteRunObjectTranslationKey`. It adds only `Caption` under `ShouldGenerateCaption()` and every missing translatable property under `ShouldGenerateAllTranslationItems()`; `LanguageFileUtilities.ConstructSourceStringForSyntheticProperty` gives `Caption` the symbol name and the other three an empty string.
- `IActionSymbol.Target` is not the `RunObject` target: `SourceActionSymbol` only resolves it for `actionref` syntax.
- For a source action, `GetProperty(RunObject).Value` is the bound `ApplicationObjectTypeSymbol` (`BoundApplicationObjectReferencePropertyValue`, `Binder.cs` around line 7915); for an action from a referenced app, `ReferencePropertySymbol.Value` is the stored string, so `GetRunObjectTarget` returns null. `RunObject` is declared in the action property table with the parser name `QualifiedObjectReference`, and `ReferenceSymbolHelper.ResolvePropertyValue` resolves only `ObjectReference` and `CommaSeparatedObjectNameReferences` to object symbols; it returns the string for every other parser name.
- Source label `ValueText` is the label text without quotes; `ReferencePropertySymbol.ValueText` is the string stored in `SymbolReference.json`, which also holds the bare text.
- `ReferenceReportTypeSymbol.GetMembers()` contains methods, labels, global variables, data items and columns, but not the request page; a source report's `GetMembers()` includes its `RequestPageTypeSymbol`.
- The report property table has `TOOLTIP` but no `TOOLTIPML`.
- `RUNOBJECT` in `ObjectParser.GetPageActionProperties` carries neither extension nor customization modifiability, so a `modify` block cannot change the target. `CAPTION` and `TOOLTIP` there are extension-modifiable only; `ABOUTTITLE` and `ABOUTTEXT` are both extension- and customization-modifiable.
- `VersionChecker` reads the runtime from the syntax tree's `ParseOptions` and falls back to `RuntimeVersion.CurrentRelease` when none is set.

## Test notes

- Every test method calls `RequireMinimumVersion("18.0", ...)`: the harness cannot set the app runtime, so it compiles at the SDK's current release, and the 18.0 gate makes the analyzer inert on the 12.0 and 16.0 SDK legs.
- `NoDiagnosticBelowRuntimeGate` sets `ParseOptions` to runtime 17.0 to prove the gate; its fixture must not use a page-object `ToolTip`, which needs 18.0.
- The `ActionGroup` and `ActionRef` NoDiagnostic fixtures mark a property the rule never compares: a group has no `RunObject` and an `actionref` has no label property, so no stronger fixture can be built for them.
- `NoFixStillReported` runs every `NoFix` fixture through the analyzer, because `NoCodeFix` synthesises a diagnostic at the marker when none is reported and would pass on a fixture that never triggers AC0036.
- `FixedCodeCompiles` compiles every `expected.al`, because the code fix harness only compares them as text; it is what caught the AL0403 on an emptied `modify` block.

## CodeFix: DuplicatePropertyBetweenActionAndRunObjectCodeFixProvider

| Decision | Rationale |
|---|---|
| `RemoveNode` with `KeepNoTrivia` | A property's full span is its indentation, its text and its end of line, so the removal deletes exactly its line, first after `{` and last before `}` included. A `//` comment line above the property is leading trivia and goes with it. A same-line `//` comment after `;` goes too, but the lexer ends trailing trivia right after a line comment, so that line break leads the next token and the fix leaves an empty line; accepted as cosmetic. |
| No fix when the removed node `ContainsDirectives` | `KeepNoTrivia` drops every directive in the removed trivia. A directive line is leading trivia of the next token, so this also skips a property directly below a directive that belongs to the preceding sibling (the `#endif` of an inactive `#if`, or the `#pragma warning restore` of a suppressed neighbour). A directive around the following sibling is that sibling's trivia, so it survives and the fix applies. Known limitation. |
| A `modify` block whose every property is removed is removed as a whole | The compiler rejects a `modify` without properties or triggers (AL0403), so leaving it empty would not compile. A block with a trigger or another property stays. An emptied `actions` section of the page extension stays; it compiles. |
| Custom `FixAllProvider` (one `RemoveNodes` pass per document) | Each per-diagnostic fix decides on its own whether its `modify` block becomes empty, so the batch fixer would keep a block emptied by two separate fixes and produce AL0403. The single pass sees every property being removed. The batch fixer itself merges adjacent property deletions correctly: `PropertyListSyntax.Properties` is a plain `SyntaxList`, so the deletions are touching, non-overlapping text changes. |
| One constant equivalence key | Every fix is the same kind of deletion; Fix All covers all four properties. |
| No analyzer data needed | The reported `PropertySyntax` carries everything the fix needs. |
| The `Caption` fix raises no AC0011 | AC0011 accepts a caption inherited through `RunObject` from runtime 15.0, and this rule only runs from runtime 18.0, so the action stays clean after the removal. In apps with the `GenerateCaptions` or `AllTranslationItems` feature AC0011 does report an action without its own caption, but there this rule does not report `Caption`, so the fix is never offered. |
