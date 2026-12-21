---
paths:
  - "src/ALCops.ApplicationCop/Analyzers/AppManifestRequiredFeatures*"
  - "src/ALCops.ApplicationCop.Test/Rules/AppManifestRequiredFeatures/**"
---

# AC0040: AppManifestRequiredFeatures

## Purpose

Reports each configured compiler feature that is not enabled in `app.json`.

Registers a compilation action and reports on the `features` property.

## Design decisions

| Decision | Rationale |
|---|---|
| Design category, Info severity, disabled by default | Teams opt into organization-specific compiler settings through their ruleset and shared `alcops.json`. |
| Configure app.json feature names, not SDK enum member names | The manifest vocabulary differs for names such as `TranslationFile` and `GenerateCaptions`; the analyzer maps these to loaded compiler features. |
| Ignore features unknown to the loaded SDK | A newer feature name must not cause a false missing-feature diagnostic when analyzing with an older compiler. |
| No CodeFix | The analyzer does not own the user's `app.json`. |

## Deliberate non-reports

- No diagnostic is reported when `RequiredFeatures` is absent or empty.
- A feature name not represented by the loaded compiler is ignored.
- No diagnostic is reported if a manifest cannot be obtained.

## Known issues

- The settings schema's allowed feature names reflect the documented manifest vocabulary and must be updated when Microsoft adds a new feature.

## SDK facts

- `NavAppManifest.CompilerFeatures` is available at the SDK floor. The field is a flag value; individual names are resolved against the loaded SDK rather than hard-coded enum ordinals (nav-sdk-docs reference tables for `NavAppManifest` and `CompilerFeatures`).

## Test notes

- The diagnostic is enabled explicitly in the test compilation because `isEnabledByDefault` is false.
- Tests cover direct feature names, manifest-to-SDK aliases, and a feature name absent from the loaded SDK.

## Settings

| Setting | Default | Effect |
|---|---|---|
| `Manifest.RequiredFeatures` | unset | App.json feature names that must be enabled. |
