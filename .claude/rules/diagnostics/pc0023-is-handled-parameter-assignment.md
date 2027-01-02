---
paths:
  - "src/ALCops.PlatformCop/**/IsHandledParameterAssignment*"
  - "src/ALCops.PlatformCop.Test/Rules/IsHandledParameterAssignment/**"
---

# PC0023: IsHandledParameterAssignment

## Purpose

Detects an event subscriber that assigns its `var IsHandled: Boolean` (or `var Handled: Boolean`) parameter a value that may be false, or passes it on as a `var` argument, without a preceding `if IsHandled then exit;` guard. Other subscribers to the same event may already have set the parameter to `true`; overwriting it with `false` silently re-enables the default behaviour they handled.

Registers `RegisterOperationAction` on `AssignmentStatement` and `InvocationExpression`; main type `IsHandledParameterAssignment`.

**References:** [#449](https://github.com/ALCops/Analyzers/issues/449)

## Design decisions

| Decision | Rationale |
|---|---|
| Parameter names `IsHandled` and `Handled` only | These are the names the Handled pattern uses in the Base and System App; matching any `var Boolean` parameter would flag unrelated flags. |
| Only event subscriber methods, `var` Boolean parameters | The pattern is a contract between publisher and subscribers; in ordinary procedures the parameter has no shared meaning. |
| Guard recognised syntactically as a single `if <param> then exit;` statement before the operation | This is the canonical shape in Microsoft's code; flow analysis of arbitrary conditions was not worth the cost for a design rule. |
| The guard must run on every path to the operation: it precedes the operation, or a statement around it, in the same statement list; a nested `begin..end` and a `with` body count as part of the list around them | A guard inside an earlier branch, case line or loop may not run, so it proves nothing about the operation after it; a guard before the block that holds the operation always runs first. |
| `if IsHandled then exit else ...` is a guard, for its `else` arm and for what follows | Both are reached only when the parameter was `false`, so no other subscriber's `true` can be overwritten there. |
| A guard in the `else` arm of any `if ... then exit` counts for what follows, as in `if SkipAll then exit else if IsHandled then exit;` | The `then` arm leaves the method, so the code after the statement is reached only through the `else` arm, and the guard ran there. |
| `IsHandled := IsHandled or X` (either operand) is accepted | The self-guarded form can never turn a `true` value back to `false`, so it is as safe as the guard. |
| Guard identifiers compared with the AL name rule on the unquoted text | AL identifiers are case-insensitive and may be quoted, so `if ishandled then exit;` and `if "IsHandled" then exit;` are the same guard; an ordinal comparison reported guarded assignments. |

## Deliberate non-reports

- Assigning the constant `true`: it is the intended use of the parameter.
- Parameters of methods that are not event subscribers, parameters that are not `var`, or not `Boolean`.
- Code inside obsolete objects or members.

## Known issues

- Only the single-statement `if IsHandled then exit;` shape is recognised: `then begin exit; end`, compound conditions such as `if IsHandled or X then exit;`, and wrapping the code in `if not IsHandled then begin ... end` are not treated as a guard.
- A guard inside a `repeat..until` body does not count for the `until` condition or the statements after the loop, although the body runs at least once: a `continue` before the guard jumps to the condition, and a `break` leaves the loop. Within the body it counts as usual.
