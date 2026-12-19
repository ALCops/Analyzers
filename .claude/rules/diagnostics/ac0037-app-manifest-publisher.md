---
paths:
  - "src/ALCops.ApplicationCop/Analyzers/AppManifestPublisher*"
  - "src/ALCops.ApplicationCop.Test/Rules/AppManifestPublisher/**"
---

# AC0037: AppManifestPublisher

## Purpose

Checks the manifest publisher against an optional team-configured regular-expression convention. This lets organizations keep publisher metadata consistent across apps without hard-coding one publisher into ALCops.

Registers a compilation action and reports on `publisher` in `app.json`.

## Design decisions

| Decision | Rationale |
|---|---|
| Design category, Info severity, disabled by default | This is an opt-in portfolio convention, not a universal correctness rule. |
| Reuse `NamingPattern` with `AllowPattern` and `DisallowPattern` | Regex permits both exact values and organization-specific matching without a second pattern model. |
| No missing-publisher check without a configured pattern | `publisher` is mandatory in `app.json`; absence is already a manifest validity error. |
| Keep the rule applicable from BC 12.0 | The manifest members used by the rule are available at the supported SDK floor; `ManifestHelper` handles manifest retrieval compatibility. |
| Call `ManifestHelper.GetManifest` without a local `FileNotFoundException` catch | The SDK helper already returns `null` when there is no file system or `app.json`, as LC0033 relies on. A host that cannot load the reflected assembly would need the guard in `ALCops.Common`'s `ManifestHelper`, so every manifest rule gets it, not in a per-rule wrapper. |
| Message takes the publisher and the reason as separate arguments | The reason completes the sentence (`app.json publisher '{0}' {1}.`) and names the configured setting, so an invalid or timed-out regex reads as a configuration problem instead of a fault in the publisher. |
| No CodeFix | The analyzer does not own the user's `app.json`. |

## Deliberate non-reports

- No diagnostic is reported when neither regex is configured.
- No diagnostic is reported if a manifest cannot be obtained.

## Known issues

- Invalid or timed-out regex settings are reported through this rule, at the `publisher` property, because the configured publisher convention could not be evaluated; the message names the setting that failed.

## SDK facts

- `NavAppManifest.AppPublisher` and `GetDiagnosticLocation(string)` are available at the SDK floor (nav-sdk-docs reference tables for `NavAppManifest`).

## Test notes

- The diagnostic is enabled explicitly in the test compilation because `isEnabledByDefault` is false.
- Tests provide `app.json` and `alcops.json` through `MemoryFileSystem`.
- The `HasDiagnostic` and `NoDiagnostic` fixtures are the same empty codeunit: `[|...|]` markers cannot be placed in `app.json`, so tests assert the full message and the reported `publisher` location explicitly.

## Settings

| Setting | Default | Effect |
|---|---|---|
| `Manifest.Publisher` | unset | Optional `AllowPattern` and `DisallowPattern` requirements for `publisher`. |
