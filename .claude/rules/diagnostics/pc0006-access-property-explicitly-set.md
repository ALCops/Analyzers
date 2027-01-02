---
paths:
  - "src/ALCops.PlatformCop/Analyzers/AccessPropertyExplicitlySet*"
  - "src/ALCops.PlatformCop.Test/Rules/AccessPropertyExplicitlySet/**"
---

# PC0006: AccessPropertyExplicitlySet

## Purpose

Reports an object without an explicit `Access` property. The platform default is `Public`, and lowering the access of an object that another app already uses is a breaking change.

Registers a symbol action on codeunits, enums, interfaces, permission sets, queries and tables.

## Design decisions

| Decision | Rationale |
|---|---|
| Disabled by default | Spelling out the default is a team convention, not a correctness rule. |
| Enums and interfaces only from runtime 7.0, read from `app.json` | Older runtimes reject the property on them, so the report could not be resolved. |
| The manifest comes from `ManifestHelper.GetManifest`, without a `catch` | It uses only assemblies that every host loads (`.claude/rules/common-library.md`, Microsoft.Dynamics.Nav.Analyzers.Common). |
| No extension objects | None of them has an `Access` property. |

## Deliberate non-reports

- Enums and interfaces when the manifest cannot be read: the runtime is unknown, and a report that the developer cannot resolve is worse than none.
- Table fields, which also accept `Access`.

## Known issues

- The runtime check is cached per compilation in a static dictionary with strong references, and nothing removes an entry. Every compilation with an enum or interface that reaches the check stays in memory until the host process ends.

## Test notes

- The rule is disabled by default, so every fixture uses `AccessPropertyExplicitlySet.ruleset.json`. The enum and interface fixtures also inject an `app.json` with the runtime.
