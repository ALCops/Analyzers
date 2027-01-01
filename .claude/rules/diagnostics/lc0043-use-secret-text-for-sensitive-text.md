---
paths:
  - "src/ALCops.LinterCop/**/UseSecretTextForSensitiveText*"
  - "src/ALCops.LinterCop.Test/Rules/UseSecretTextForSensitiveText/**"
---

# LC0043: UseSecretTextForSensitiveText

## Purpose

Flags a credential passed as plain text where the platform accepts a `SecretText`: the value of `IsolatedStorage.Get`, `Set` and `SetEncrypted`, and the value of an `Authorization` header on `HttpHeaders`, `HttpClient` and the System Application's `Rest Client` codeunit. A `Text` value is readable in the AL debugger, a `SecretText` is not.

Registers `RegisterOperationAction` on `InvocationExpression`; each target has its own `Analyze*` method in `UseSecretTextForSensitiveText`.

**References:** [Protecting sensitive values with the SecretText data type](https://learn.microsoft.com/dynamics365/business-central/dev-itpro/developer/devenv-secret-text)

## Design decisions

| Decision | Rationale |
|---|---|
| The rule runs from runtime 12.0, its `IsolatedStorage` part from 13.0 | `SecretText` exists from 12.0, but the `IsolatedStorage` overloads that take it only from 13.0; before that there is nothing to change to |
| The value of `IsolatedStorage.Get` is the argument bound to the `var` parameter, not a position | The overloads put optional arguments (`DataScope`, and the isolation level from runtime 18.0) between the key and the value, and the value is the only `var` parameter in each of them |
| The value of `Set` and `SetEncrypted` is the second argument | Every overload has the value there, with the optional `DataScope` behind it |
| `Rest Client` is matched by namespace, codeunit name and method name | It is an ordinary codeunit, so a user codeunit with the same name must not match |
| No object-kind gate, so extension objects are covered | The rule looks at calls, which every object with code can contain |

## Deliberate non-reports

- `IsolatedStorage.Get` with an argument list that matches no overload, such as `Get(MyKey, 1)` or `Get(MyKey, MyText, DataScope::Module)`: it does not compile, and without a bound parameter nothing tells which argument is the value.
- A header name that is not a string literal or a `Label`: the rule does not follow the value of a variable or a call.
- Obsolete code (`IsObsolete()`).

## SDK facts

- `IArgument.Parameter` is null for every argument of a call whose overload resolution fails, also for the arguments that are right. The target is then the single candidate, or, for a method with overloads, an error method without parameters that keeps the name and the containing type of the callee, so the `IsolatedStorage` gate still passes (verified against SDK 12.0 and 30.0).

## Test notes

- The `IsolatedStorage` fixtures are gated on 13.0, the first runtime with the `SecretText` overloads.
- The `InDocumentWithErrors` tests use fixtures that do not compile, and assert `NoException` first because the marker assertions do not surface an analyzer exception.
