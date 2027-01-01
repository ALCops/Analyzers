---
paths:
  - "src/ALCops.LinterCop/Analyzers/AppManifestRuntimeBehind*"
  - "src/ALCops.LinterCop.Test/Rules/AppManifestRuntimeBehind/**"
---

# LC0033: AppManifestRuntimeBehind

## Purpose

Reports an explicit `runtime` in `app.json` that is older than the runtime of the targeted `application` or `platform`. Such an app compiles without the language features its target server supports.

Registers a compilation action and reports on `runtime` in `app.json`.

## Design decisions

| Decision | Rationale |
|---|---|
| The higher of `application` and `platform` is the target | The app needs a server that satisfies both, so the higher one decides which runtime is available. |
| The runtime of a target comes from `RuntimeVersion.SupportedVersions` with a fixed offset of 11 between platform and runtime major | The SDK has no mapping from platform to runtime. A target between two known versions takes the nearest lower runtime. |
| The manifest comes from `ManifestHelper.GetManifest`, without a `catch` | It uses only assemblies that every host loads (`.claude/rules/common-library.md`, Microsoft.Dynamics.Nav.Analyzers.Common) and applies `Directory.App.Props.json`, so a runtime set there is checked too. |
| No `IsObsolete()` guard and no `SkipObsolete` tag | The rule reads the manifest; there is no symbol that could be obsolete. |

## Deliberate non-reports

- No `runtime` in the manifest, or one equal to the current release of the loaded SDK: the SDK fills in its current release when the property is missing, so the two cannot be told apart.
- A manifest with neither `application` nor `platform`, a missing or malformed `app.json`, and a compilation without a file system.

## Known issues

- A target newer than the loaded SDK is compared with the newest runtime that SDK knows, so the suggested runtime can be lower than the target's own.
- A `runtime` that is set only in `Directory.App.Props.json` has no position in `app.json`, so the diagnostic falls back to the manifest's default location, and the message still says the runtime is specified in `app.json`.

## Test notes

- The diagnostic is on `app.json`, where markers cannot be placed, so the tests run `CompilationWithAnalyzers` over a `MemoryFileSystem` and assert the message and the location.
