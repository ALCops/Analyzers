---
paths:
  - "src/ALCops.ApplicationCop/Analyzers/AppManifestContextSensitiveHelpUrl*"
  - "src/ALCops.ApplicationCop.Test/Rules/AppManifestContextSensitiveHelpUrl/**"
---

# AC0038: AppManifestContextSensitiveHelpUrl

## Purpose

Checks whether `contextSensitiveHelpUrl` is present and optionally matches a team-configured regex convention, allowing one shared pattern to support app-specific URL paths.

Registers a compilation action and reports on `contextSensitiveHelpUrl` in `app.json`.

## Design decisions

| Decision | Rationale |
|---|---|
| Design category, Info severity, disabled by default | Teams opt into this portfolio convention through their ruleset. |
| Reuse `NamingPattern` with `AllowPattern` and `DisallowPattern` | Regex supports common URL roots while allowing app-specific paths. |
| Report a missing URL when enabled even without a pattern | The rule itself is the team's opt-in requirement; an optional URL field otherwise has no default expectation. |
| Read the manifest through `ManifestHelper.GetManifest` without a `FileNotFoundException` catch | It returns null when no manifest is available, matching AC0037; host and SDK compatibility belongs in Common's `ManifestHelper`. |
| Message names the offending value, then the reason (`'<url>' does not match the configured AllowPattern`) | The URL and the reason stay separate, so the message never nests quoted fragments. |
| No CodeFix | The analyzer does not own the user's `app.json`. |

## Deliberate non-reports

- A present URL is not checked when no pattern is configured.
- No diagnostic is reported if a manifest cannot be obtained.

## Known issues

- Invalid or timed-out regex settings produce a diagnostic explaining that the configured pattern could not be evaluated.

## SDK facts

- `NavAppManifest.ContextSensitiveHelpUrl` (string, null when absent) and
  `GetDiagnosticLocation(string)` are available at the 12.0 SDK floor
  (`Microsoft.Dynamics.Nav.CodeAnalysis.Packaging.NavAppManifest`).

## Test notes

- The diagnostic is enabled explicitly in the test compilation because `isEnabledByDefault` is false.
- Tests provide `app.json` and `alcops.json` through `MemoryFileSystem`.

## Settings

| Setting | Default | Effect |
|---|---|---|
| `Manifest.ContextSensitiveHelpUrl` | unset | Optional `AllowPattern` and `DisallowPattern` requirements. |
