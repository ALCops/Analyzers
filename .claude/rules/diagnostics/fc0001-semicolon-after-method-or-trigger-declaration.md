---
paths:
  - "src/ALCops.FormattingCop/Analyzers/SemicolonAfterMethodOrTriggerDeclaration.cs"
  - "src/ALCops.FormattingCop/CodeFixes/RemoveDeclarationSemicolon.cs"
  - "src/ALCops.FormattingCop.Test/Rules/SemicolonAfterMethodOrTriggerDeclaration/**"
---

# FC0001: SemicolonAfterMethodOrTriggerDeclaration

## Purpose

Detects an unnecessary semicolon between a procedure or trigger signature and its body. The semicolon after the body's `end` is not part of the rule.

Registers `RegisterSyntaxNodeAction` on method and trigger declarations; main type `SemicolonAfterMethodOrTriggerDeclaration`.

## Design decisions

| Decision | Rationale |
|---|---|
| Report only on the signature's semicolon and only when a body exists | A declaration without a body, such as an abstract interface member, needs its semicolon. Reporting on the token isolates the optional punctuation without including the signature or the body. |

## CodeFix: RemoveDeclarationSemicolonCodeFix

| Decision | Rationale |
|---|---|
| Validate that the span matches the semicolon of a declaration with a body | The same token kind also occurs at the end of bodies, in parameter lists, and on bodyless declarations; those semicolons are not targets. |
| Edit the token span rather than rewriting the declaration | Editing only the semicolon preserves comments, whitespace, directives, and inactive branches without reattaching trivia. Replace it with a space only if removal would join words, such as the return type and `begin` in `Integer;begin`. |
| Use `WellKnownFixAllProviders.BatchFixer` | Each diagnostic edits a distinct one-character span, so the batch merge does not need to coordinate rewrites of a shared declaration or list. |
