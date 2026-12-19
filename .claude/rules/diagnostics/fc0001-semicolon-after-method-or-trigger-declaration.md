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
| Keep the text edit on the semicolon's line | Trimming adjacent whitespace (or deleting the whole line when it contains only the semicolon) avoids trailing spaces and blank lines without rewriting comments, directives, or inactive branches. Keep a separator if the edit would join words, as in `Integer;begin`. |
| Use `WellKnownFixAllProviders.BatchFixer` | Each diagnostic makes an independent text edit without rewriting a shared declaration or list. |
