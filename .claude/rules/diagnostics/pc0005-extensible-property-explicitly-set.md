---
paths:
  - "src/ALCops.PlatformCop/**/ExtensiblePropertyExplicitlySet*"
  - "src/ALCops.PlatformCop.Test/Rules/ExtensiblePropertyExplicitlySet/**"
---

# PC0005: ExtensiblePropertyExplicitlySet

## Purpose

Reports a table, page or report without an explicit `Extensible` property. The platform default is `true`, and closing an object that another app already extends is a breaking change.

Registers a symbol action on tables, pages and reports.

**References:** [UserControlHost page type](https://learn.microsoft.com/en-us/dynamics365/business-central/dev-itpro/developer/devenv-page-type-usercontrolhost)

## Design decisions

| Decision | Rationale |
|---|---|
| Pages are skipped by page type (`API`, `UserControlHost`), not by whether they compile with the property | Neither page type can be extended. The compiler rejects `Extensible` on a `UserControlHost` page whatever its value, so the report could only be silenced with a pragma. |
| No extension objects | None of them has an `Extensible` property. |

## Deliberate non-reports

- API pages and `UserControlHost` pages.
- Tables whose `Access` is not `Public`: another app cannot extend them.

## Test notes

- `UserControlHost` exists from SDK 15.0.20 on, so its fixture is skipped below that version. On an older SDK, `HasDiagnostic/PageObject` proves that the missing page type is not taken for `Card`.
