---
paths:
  - "src/ALCops.ApplicationCop/Analyzers/AppManifestSuppressWarnings*"
  - "src/ALCops.ApplicationCop.Test/Rules/AppManifestSuppressWarnings/**"
---

# AC0041: AppManifestSuppressWarnings

## Purpose

Enforces a team's policy against listing warning IDs in `app.json`'s `suppressWarnings` property.

Registers a compilation action and reports on `suppressWarnings` when the configured policy is enabled.

## Design decisions

| Decision | Rationale |
|---|---|
| Design category, Info severity, disabled by default | The team policy is not universal and is enabled only by opt-in. |
| Do not describe `suppressWarnings` as deprecated | Microsoft documents the property as supported; the policy is about using rulesets to adjust severity. |
| Require `Manifest.DisallowSuppressWarnings = true` in addition to enabling the rule | This keeps the manifest policy explicit and shareable across projects. |
| No CodeFix | The analyzer does not own the user's `app.json`. |

## Deliberate non-reports

- No diagnostic is reported when the setting is false or the property is absent/empty.
- No diagnostic is reported if a manifest cannot be obtained.

## SDK facts

- `NavAppManifest.SuppressWarnings` is available at the SDK floor (nav-sdk-docs reference tables for `NavAppManifest`).

## Test notes

- The diagnostic is enabled explicitly in the test compilation because `isEnabledByDefault` is false.
- Tests provide `app.json` and `alcops.json` through `MemoryFileSystem`.

## Settings

| Setting | Default | Effect |
|---|---|---|
| `Manifest.DisallowSuppressWarnings` | `false` | When true, any non-empty `suppressWarnings` list is reported. |
