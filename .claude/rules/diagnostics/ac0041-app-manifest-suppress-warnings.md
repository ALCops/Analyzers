---
paths:
  - "src/ALCops.ApplicationCop/Analyzers/AppManifestSuppressWarnings*"
  - "src/ALCops.ApplicationCop.Test/Rules/AppManifestSuppressWarnings/**"
---

# AC0041: AppManifestSuppressWarnings

## Purpose

Enforces a team's policy against listing warning IDs in `app.json`'s `suppressWarnings` property.

Registers a compilation action and reports on `suppressWarnings` when the rule is enabled.

## Design decisions

| Decision | Rationale |
|---|---|
| Design category, Info severity, disabled by default | The team policy is not universal and is enabled only by opt-in. |
| Do not describe `suppressWarnings` as deprecated | Microsoft documents the property as supported; the policy is about using rulesets to adjust severity. |
| No CodeFix | The analyzer does not own the user's `app.json`. |

## Deliberate non-reports

- No diagnostic is reported when the property is absent or empty.
- No diagnostic is reported if a manifest cannot be obtained.

## Known issues

- A project can self-suppress AC0041 by listing `AC0041` in `suppressWarnings`; the compiler turns that entry into a `Suppress` diagnostic option. Reviewers and teams should watch for AC0041 in `app.json` when relying on this rule.

## SDK facts

- `NavAppManifest.SuppressWarnings` is available at the SDK floor in the Microsoft Dynamics 365 Business Central Development Tools SDK.

## Test notes

- The diagnostic is enabled explicitly in the test compilation because `isEnabledByDefault` is false.
- Tests provide `app.json` through `MemoryFileSystem`.
