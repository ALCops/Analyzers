---
paths:
  - "src/ALCops.ApplicationCop/Analyzers/AppManifestResourceExposurePolicy*"
  - "src/ALCops.ApplicationCop.Test/Rules/AppManifestResourceExposurePolicy/**"
---

# AC0039: AppManifestResourceExposurePolicy

## Purpose

Checks that `resourceExposurePolicy` is explicit and, when configured, that its selected flags match team expectations.

Registers a compilation action and reports on `resourceExposurePolicy` in `app.json`.

## Design decisions

| Decision | Rationale |
|---|---|
| Design category, Info severity, disabled by default | This is an opt-in consistency convention rather than a universal correctness rule. |
| Report an absent policy even without expected flag values | The opt-in check makes team intent explicit. An absent policy defaults all four flags to false, which is the most restrictive state, so absence is not described as an exposure. |
| Compare only configured flags and name each differing flag | Partial settings let a team standardize only selected flags without assigning defaults to omitted expectations. |
| No CodeFix | The analyzer does not own the user's `app.json`. |

## Deliberate non-reports

- A present policy is not compared when no flag values are configured.
- No diagnostic is reported if a manifest cannot be obtained.

## SDK facts

- The four policy booleans and `NavAppManifest.ResourceExposurePolicy` are available at the SDK floor in `Microsoft.Dynamics.Nav.CodeAnalysis.Packaging.NavAppManifest.ResourceExposurePolicy` in the BC Development Tools.
- When `resourceExposurePolicy` is absent, the manifest parser returns `null`; the documented defaults for all four flags are false.

## Test notes

- The diagnostic is enabled explicitly in the test compilation because `isEnabledByDefault` is false.
- Tests provide `app.json` and `alcops.json` through `MemoryFileSystem`.

## Settings

| Setting | Default | Effect |
|---|---|---|
| `Manifest.ResourceExposurePolicy` | unset | Optional expected values for `AllowDebugging`, `AllowDownloadingSource`, `IncludeSourceInSymbolFile`, and `ApplyToDevExtension`. Unset flags are not compared. |
