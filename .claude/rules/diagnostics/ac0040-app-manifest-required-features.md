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
| Configure app.json feature names, not SDK enum member names | `CompilerFeaturesExtensions.GetCompilerFeature` applies the compiler's own manifest vocabulary and case-insensitive name mapping. |
| Ignore features unknown to the loaded SDK | A newer feature name must not cause a false missing-feature diagnostic when analyzing with an older compiler. |
| No CodeFix | The analyzer does not own the user's `app.json`. |

## Deliberate non-reports

- No diagnostic is reported when `RequiredFeatures` is absent or empty.
- A feature name not represented by the loaded compiler is ignored.
- No diagnostic is reported if a manifest cannot be obtained.

## Known issues

- Runtime-gated features can require a newer app runtime than the app currently targets. For example, `FullNamespaceScope` is available from runtime 17.1 and `TranslationsWithNamespaces` from runtime 18.0. A shared `Extends` base may cause AC0040 on an older-runtime app; enabling the feature can then trigger the compiler's manifest compatibility check.
- The settings schema's allowed feature names reflect the documented manifest vocabulary and must be updated when Microsoft adds a new feature.

## SDK facts

- `NavAppManifest.CompilerFeatures` is available at the SDK floor. `CompilerFeaturesExtensions.GetCompilerFeature` is public at the 12.0 floor and is the parser the compiler uses for `app.json` `features`; it upper-cases names and returns `CompilerFeatures.None` for names unknown to the loaded compiler.

## Test notes

- The diagnostic is enabled explicitly in the test compilation because `isEnabledByDefault` is false.
- Tests cover direct feature names, manifest-to-SDK aliases, and a feature name absent from the loaded SDK.

## Settings

| Setting | Default | Effect |
|---|---|---|
| `Manifest.RequiredFeatures` | unset | App.json feature names that must be enabled. |
