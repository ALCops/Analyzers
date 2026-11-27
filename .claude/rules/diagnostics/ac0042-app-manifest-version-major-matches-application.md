---
paths:
  - "src/ALCops.ApplicationCop/Analyzers/AppManifestVersionMajorMatchesApplication*"
  - "src/ALCops.ApplicationCop.Test/Rules/AppManifestVersionMajorMatchesApplication/**"
---

# AC0042: AppManifestVersionMajorMatchesApplication

## Purpose

Checks whether the app package's major version matches the major version of the `application` it targets.

Registers a compilation action and reports on `version` in `app.json`.

## Design decisions

| Decision | Rationale |
|---|---|
| Design category, Info severity, disabled by default | Some teams assign app versions through CI/CD; this convention is opt-in. |
| Require `Manifest.VersionMajorMatchesApplication = true` | The match is a team policy and should not be inferred for all apps. |
| No CodeFix | The analyzer does not own the user's `app.json`. |

## Deliberate non-reports

- No diagnostic is reported when the setting is false, either version is unavailable, or the major versions match.
- No diagnostic is reported if a manifest cannot be obtained.

## SDK facts

- `NavAppManifest.AppVersion` and `Application` are available at the SDK floor (nav-sdk-docs reference tables for `NavAppManifest`).

## Test notes

- The diagnostic is enabled explicitly in the test compilation because `isEnabledByDefault` is false.
- Tests provide `app.json` and `alcops.json` through `MemoryFileSystem`.

## Settings

| Setting | Default | Effect |
|---|---|---|
| `Manifest.VersionMajorMatchesApplication` | `false` | When true, report if the app and application major versions differ. |
