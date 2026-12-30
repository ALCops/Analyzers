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
| No CodeFix | The analyzer does not own the user's `app.json`. |

## Deliberate non-reports

- No diagnostic is reported when `application` or `appVersion` is unavailable, or the major versions match.
- No diagnostic is reported for apps that have no `application` property. Applications that specify only a Base Application dependency are not checked.
- No diagnostic is reported if a manifest cannot be obtained.

## SDK facts

- `NavAppManifest.AppVersion` and `NavAppManifest.Application` are `System.Version` values in the BC Development Tools SDK.

## Test notes

- The diagnostic is enabled explicitly in the test compilation because `isEnabledByDefault` is false.
- Tests provide `app.json` through `MemoryFileSystem`.
