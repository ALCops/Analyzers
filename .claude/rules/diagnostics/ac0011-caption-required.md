---
paths:
  - "src/ALCops.ApplicationCop/**/CaptionRequired*"
  - "src/ALCops.ApplicationCop.Test/Rules/CaptionRequired/**"
---

# AC0011: CaptionRequired

## Purpose

Checks that user-facing symbols define a `Caption` (or `CaptionClass`/`CaptionML`) property: pages, tables, table fields, page controls, actions, enum values, permission sets, and analysis views.

Registers `RegisterSymbolAction` on `Page`, `Query`, `Table`, `Field`, `Action`, `EnumValue`, `Control`, `PermissionSet` and `AnalysisView`; main type `CaptionRequired`.

## Design decisions

| Decision | Rationale |
|---|---|
| `Caption`, `CaptionClass` or `CaptionML` all satisfy the check | Any of the three yields a user-facing caption. |
| Field controls fall back to the `RelatedFieldSymbol` caption, part controls to the `RelatedPartSymbol` caption | A page field or part without its own caption inherits the source field's or part's caption at runtime. |
| An action accepts a `Caption` or `CaptionML` on its page or report `RunObject` target | The action inherits the target's caption at runtime, so asking for a copy on the action would contradict AC0036. Only the presence of the property is checked, as on the action itself. Codeunit, query and xmlport targets give the action no caption, so those actions stay reported, as does an action whose target cannot be resolved. |
| The inherited caption is accepted from runtime 15.0 only (`Spring2025OrGreater`), tested per symbol | The emitter writes the target's caption key from SDK 15.0 on; below that the action's metadata carries no reference to the target's caption. The gate covers this one exception, not the rule, so it is a `VersionChecker` call instead of a `SupportedVersions` override. |
| The obsolete state of the `RunObject` target is ignored | The emitter writes the key whatever the target's state, so the client still shows the caption. Only an obsolete action is skipped. |
| Apps with the `GenerateCaptions` or `AllTranslationItems` feature are still reported | `PageBaseMetadataEmitter.WriteAction` then emits both the `RunObject` caption key and a `Caption` that `ObjectMetadataEmitter.EnsurePresenceOfAllLabelProperties` synthesizes from the action's name. The compiler does not tell which of the two the client shows, so the rule does not assume the inherited one. `AllTranslationItems` only has this effect together with a translation file feature, which `ShouldGenerateAllTranslationItems` includes. The test reads `CompilationOptions.CompilerFeatures`, the same source the emitter uses, not the manifest. |
| Promoted `SplitButton` groups are checked only when they contain repeater-scoped actionrefs | That is the only case in which the runtime displays the group caption. |

### Receiver-form verdicts

The receiver axis is the source expression of a page field control: it decides which table field the control inherits its caption from. Each fixture exists in `HasDiagnostic/` (the bound field has no caption) and in `NoDiagnostic/` (it has one). In the named-variable fixtures on a page with a `SourceTable`, the source table's field has the opposite caption state, so resolving the wrong table fails the test. AC0011 has no CodeFix.

| Form | Page | Page extension | Request page | Request page in a report extension |
|---|---|---|---|---|
| `Rec."Field"` | ok, `FieldCaptionRecSelf` | ok, `FieldCaptionRecSelfInPageExtension` | ok, `FieldCaptionRecSelfInRequestPage` | n/a, does not compile (AL0161) |
| Bare `"Field"` (implicit with) | ok, `FieldCaptionBareSelf` | ok, `FieldCaptionBareSelfInPageExtension` | ok, `FieldCaptionBareSelfInRequestPage` | n/a, does not compile (AL0118) |
| `this.Rec."Field"` (runtime 14.0+) | ok, `FieldCaptionThisRecSelf` | n/a, does not compile (AL0847) | ok, `FieldCaptionThisRecSelfInRequestPage` | n/a, no accessible `Rec` |
| Named record variable | ok, `FieldCaptionNamedVariable` | ok, `FieldCaptionNamedVariableInPageExtension` | ok, `FieldCaptionNamedVariableInRequestPage` | accepted, see Known issues, `FieldCaptionNamedVariableInReportExtension` |
| Named record variable, page without `SourceTable` | accepted like the other forms, see Known issues, `FieldCaptionNamedVariableWithoutSourceTable` | same path, not pinned | same path, not pinned | covered by the row above |
| Report data item | n/a | n/a | ok, below SDK 18.0 see Known issues, `FieldCaptionDataItemInRequestPage` | ok, below SDK 18.0 see Known issues, `FieldCaptionDataItemInReportExtension` (item of the target report), `FieldCaptionAddedDataItemInReportExtension` (item added by the extension) |
| Namespaced, fully qualified | ok, `FieldCaptionNamespacedRecSelf` (`SourceTable`), `FieldCaptionNamespacedNamedVariable` (variable type) | same path, not pinned | same path, not pinned | same path, not pinned |

`this."Field"` does not apply: in a page `this` is the page, so the record is only reached through `this.Rec`. Tables, table extensions, codeunit `OnRun`, data item triggers and xmlport elements have no control with a source expression. An xmlport request page takes the report request page path (same `SourceTable` global) and is not pinned.

## Deliberate non-reports

- `ShowCaption = false` suppresses the check: an explicitly hidden caption needs no value.
- API pages are skipped entirely (`IsInApiPage`): they are not user-facing. No pageextension handling is needed because API pages cannot be extended.
- Field controls in HeadlinePart pages, including those added by a pageextension targeting one, are skipped (`IsInHeadlinePartPage`): the runtime ignores `Caption` there and only honours `Expression`, `Visible`, `ApplicationArea`, `Drilldown` and `DrillDownPageID` ([docs](https://learn.microsoft.com/en-us/dynamics365/business-central/dev-itpro/developer/devenv-create-role-center-headline#in-development), [#293](https://github.com/ALCops/Analyzers/issues/293)). The page object, actions and groups of a HeadlinePart page remain checked.
- Area, Grid, Repeater, UserControl and SystemPart controls have no user-facing caption requirement.
- System tables and fields (Id >= 2000000000) are Microsoft-owned.
- Predefined action category groups (`Category_Process` and friends) get their captions from the platform. The test is Common's `IActionSymbol.IsPredefinedPromotedCategoryGroup()`, shared with LC0092 so both cops skip the same groups.
- Extension objects and page customizations are not checked at object level: the target's caption applies. Fields, controls, actions and enum values they add are still checked through the member kinds.
- Empty enum values conventionally have no caption.
- Non-assignable permission sets are never shown in the assignment UI.

## Known issues

- A field of a record variable on a page without a `SourceTable` is accepted when the table field has a caption, although the compiler does not register a dynamic caption for that control (see SDK facts). The same holds for a record variable's field that a report extension adds to a request page, and, compiled with an SDK below 18.0, for a report data item field on a request page without a `SourceTable` or added by a report extension. Whether the client then shows the field caption has not been verified, so the rule stays silent, as Microsoft's AA0225 does.
- The runtime 15.0 gate also accepts the inherited caption in an app compiled with a 15.0.17 to 15.0.19 prerelease SDK, which does not write the caption key yet, so that action is not reported. Accepted: those prereleases are superseded and no GA SDK is affected.

## SDK facts

- `SourceControlSymbol.RelatedFieldSymbol` is the `FieldSymbol` of the bound source expression whenever that is a `BoundFieldAccess`, whatever its receiver. A method call or a computed expression gives null, so those controls need their own caption.
- `PageEmitHelper.ProcessFieldControl` emits `RegisterDynamicCaptionExpression` for a control with a `CaptionClass`, for a field access on a page whose `RelatedTable` is set (any receiver, not only `Rec`; a page extension uses its target's table), and, from SDK 18.0 on, for a report data item field. The first two conditions are the same at 12.0. For a control added by a report extension `GetContainingPage()` returns null, because `GetExtendedPage` only unwraps page extensions, so the table condition is never met there, whatever `SourceTable` the target request page has.
- `this.Rec` on a page or request page binds as a `BoundGlobal` over the synthesized `Rec` with a `BoundThisReference` receiver, so `this.Rec."Field"` is the same `BoundFieldAccess` as `Rec."Field"`. In a page extension `this` is the target page, which has no accessible `Rec` (AL0847).
- A report extension sees neither the `Rec` nor the implicit fields of the target's request page; its request page controls reach table fields through its own record variables and through the data items of the target or the extension.
- `PageBaseMetadataEmitter.WriteRunObjectTranslationKey` writes `RunObjectCaptionTranslationKey` for an `ActionKind.Action` with a page or report `RunObject`, without looking at the target's obsolete state. The key first appears in SDK 15.0.20 (prerelease); it is absent at 14.3.20 and in the 15.0.17 to 15.0.19 prereleases, and present in every 15.0 GA release.
- For a source action, `GetProperty(RunObject).Value` is the bound object symbol; for an action from a referenced app it is not guaranteed to be one, so the cast must stay null-safe.
- A target that declares only `CaptionML` still has a `Caption` translation entry for that key to point to: `ObjectMetadataEmitter.WriteSecondLevelTranslationKey` builds the key from the target symbol and `PropertyKind.Caption`, not from a declared property, and the XLIFF writers (`TextDataVisitor`, `LabelWriterVisitor`) map `CaptionML` to `Caption` through `PropertyKindExtensions.MLToLabelPropertyKind`.
- A page read from a symbol package (`ReferencePageTypeSymbol`) answers `GetProperty(Caption)` with a `ReferencePropertySymbol` built from the package's symbol reference, so the presence test works on it unchanged.
- No SDK version ships a `VersionCompatibility.Spring2025OrGreater` field; `VersionProvider` resolves it by parsing `15.0`.

## Test notes

- The fixtures that accept a `RunObject` caption are skipped below SDK 15.0: the harness compiles at the SDK's current release, so an older SDK sits below the gate and reports the action.
- `HasDiagnosticBelowRuntimeGate` sets `ParseOptions` to runtime 14.0 to prove the gate on newer SDKs; it needs an SDK that knows runtime 14.0.
- A target from a symbol package was verified once against the Base Application 29.1 package (page `Customer List`: not reported); it is not part of the suite because the harness has no packages in CI.
- Analysis-view fixtures are gated on 18.0.36 (`PageAnalysisView` requires the net10.0 SDK); the same-module page-extension and report-extension fixtures are gated on 13.0, the `this.Rec` fixtures on 14.0.
