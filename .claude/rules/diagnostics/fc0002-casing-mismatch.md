---
paths:
  - "src/ALCops.FormattingCop/**/CasingMismatch*"
  - "src/ALCops.FormattingCop.Test/Rules/CasingMismatchBuiltInMethod/**"
  - "src/ALCops.FormattingCop.Test/Rules/CasingMismatchDeclaration/**"
  - "src/ALCops.FormattingCop.Test/Rules/CasingMismatchKeyword/**"
---

# FC0002: CasingMismatch

## Purpose

Reports when the casing of a keyword or identifier reference differs from its canonical form: the declaration for user symbols, the SDK's canonical name for built-in keywords, types, and members. AL is case-insensitive; FC0002 enforces the compiler's own spelling.

Registers `RegisterSymbolAction` on the application object symbol kinds, including every extension kind, page customizations and control add-ins; main types `CasingMismatchKeyword` (keyword tokens) and `CasingMismatchIdentifier` (identifiers, data types, properties, option/object access), sharing one descriptor.

## Design decisions

| Decision | Rationale |
|---|---|
| XmlPort casing is context-dependent, mirroring the SDK exactly (see SDK facts) | The AL compiler itself is inconsistent; FC0002 follows the compiler/IntelliSense rather than one invented spelling. Confirmed by-design in [#432](https://github.com/ALCops/Analyzers/issues/432) and upstream [LinterCop #729](https://github.com/StefanMaron/BusinessCentral.LinterCop/issues/729). |
| Registered on every extension kind including page customizations | A customization body is walked exactly like a page extension body: `IPageCustomizationTypeSymbol` is an `IPageExtensionBaseTypeSymbol`, so its `modify`/`move*` targets and properties resolve through the same paths, and `PageCustomizationObject` is already in the identifier skip list for the object name. |
| Control add-ins are registered, limited to their AL declarations | The object is a property list plus body-less `event`/`procedure` declarations, which walk through the existing keyword, property-name, data-type and object-reference paths ([#623](https://github.com/ALCops/Analyzers/issues/623)). Object, event, procedure and parameter names are declarations, skipped like interface members. |
| `EventDeclaration` is in the identifier skip list | An event name is a declaration, and event declarations open no scope, so a collected name would share its (text, scope) group with any equally spelled identifier in the add-in. The skip is only defensive: enum references resolve in the object-reference list, property values are literals, and an attribute that takes an identifier argument (`EventSubscriber`) is rejected on an event (AL0187), so no fixture can fail without it. |
| The walk starts with the skip list applied to the root object, so an object's own name is never collected | The name is a direct child of the root, which the per-child skip check does not see. Collected, it would share a (text, scope) group with an equally spelled identifier that refers to something else: in `codeunit 50100 scanfailure { TableNo = scanfailure; }` the codeunit was reported against the casing of table `ScanFailure`, and the fix would rename it. `Name` is the only direct identifier child of every registered root; extension targets and implemented interfaces sit under their own reference nodes and are still checked. |
| No `IsObsolete()` check (the formatting-with-CodeFix exception in `analyzer-development.md`) | Casing is formatting: obsolete objects are still edited and formatted, and the fix, including Fix All, only works where a diagnostic is reported. |
| For an `ObjectNameReference`, a symbol of kind `ControlAddIn` is only compared to the target of a `usercontrol` | No other `ObjectNameReference` can refer to a control add-in, so for an enum or interface reference the symbol is the wrong object: `Enum ScanFailure` was reported next to `controladdin scanfailure`, and Fix All rewrote correct code. The data type `ControlAddIn MyAddIn` resolves normally, which is why the guard requires an `ObjectNameReference` parent. |
| Identifiers grouped by (text, method scope) before `GetSymbolInfo` | One semantic call per distinct spelling per scope instead of one per occurrence. |
| A group whose representative has no symbol falls back to `GetMethodInvokedByAssignmentSyntax`, so property-style setter calls (`Proc := Value`, `Obj.Proc := Value`, `this.Proc := Value`) are checked like parenthesised calls | The binder gives the setter's target name no symbol; mechanism and cost in `symbol-resolution.md` (Property-style setter calls). The walker already collects the name in all three forms, so no collection change is needed. |
| Generic type arguments (`List of [...]`, `Dictionary of [...]`) walked by pushing the `GenericNamedDataTypeSyntax` node onto the existing node stack rather than a dedicated pass | `ChildNodes()` yields only the type-argument nodes, so the outer type name is not double-reported and nested generics recurse for free ([#255](https://github.com/ALCops/Analyzers/issues/255)). |
| Object references after subtyped data types (`Record MyTable`, `Interface "IMyInterface"`) resolved via `GetSymbolInfo` on the inner `IdentifierNameSyntax`, not the member model | The SDK derives the `SymbolKind` from the enclosing `SubtypedDataTypeSyntax.TypeName`, so one call returns the referenced object's canonical `Name` for declaration nodes. |
| Object references batched in a dedicated list keyed by `(kind, name)`, not in the identifier list. The kind is the `TypeName` of a subtyped data type, and the prefixed kind of the parent node for an `ObjectNameReference` (enum data types, `implements`, `usercontrol`, permission set lists) and for the `extends` target of an extension object | Sharing the (text, scope) groups would let `Record Customer` and a variable named `Customer` cross-contaminate the canonical text: with `scanfailure: Enum scanfailure` the fix renamed the variable, or the wrongly cased enum reference was missed when the variable was used ([#731](https://github.com/ALCops/Analyzers/issues/731)). The kind is in the key because `Record Foo` and `Codeunit Foo` resolve to different symbols. The prefix keeps an interface's `extends` list (parent kind `Interface`, no symbol) apart from the data type `Interface IFoo`: in one group, unrelated code would decide whether either is checked. |
| The identifier argument of an attribute (`OnScanned` in `EventSubscriber`) stays in the scoped identifier list, although its parent is an `ObjectNameReference` | It names an event, not an object: two subscribers in one codeunit can refer to equally spelled events of different publishers, so the group needs the method scope. |
| A qualified name is compared according to its symbol, not its syntax: an object gives namespace parts plus object name, a member of an object gives namespace parts, object name and member name (a table extension field counts as a member of the extended table); any other symbol is skipped | `A.B` is an object in a namespace or a field in a table, and only the symbol tells which ([#732](https://github.com/ALCops/Analyzers/issues/732)). The reference is compared right-aligned against those parts, with the namespace from `GetContainingNamespaceQualifiedNameWithReflection()` split on `.`, so `T."My Fld"` is compared without the namespace it leaves out. |
| Namespace-qualified subtypes (`Record Ns.Path.MyTable`) keep their own pass and share that comparison | Their groups are keyed by the data type name, which decides the object kind. |
| Qualified names are grouped by (role, text, method scope); the role is the kind of the parent, the kind and first token of the grandparent, and the property name | The position decides which object kind the SDK looks up, so equal text can mean different symbols: `Enum Item.Type` and `TableRelation = Item.Type`, `SourceTable = Ns.Item` and `CardPageId = Ns.item`, `exist(Item.Type)` (a table) and `lookup(Item.type)` (a field), `RunObject = page Ns.Item` and `codeunit Ns.item`. In one group, all of them were compared to the symbol of the last one. |
| No text-based keyword filter before resolution: every identifier group with a symbol is compared to `symbol.Name`, including built-in class receivers (`XMLPORT.Run` -> `Xmlport`, `CODEUNIT.RUN` -> `Codeunit`) and keyword-named user symbols (`Continue`, `Action`, `Type`, `Code`) | Keyword texts used as names are plain identifier tokens, so a text filter never protected a keyword; it only hid user symbols and the receiver form of the built-in classes, which the `::` form already reports ([#135](https://github.com/ALCops/Analyzers/issues/135)). |
| The `continue;` statement is reported against the SDK's `ContinueKeyword` text when its identifier sits directly under an `ExpressionStatement` and binds to no symbol | Mirrors `Binder.MatchesAmbiguousKeyword` (runtime 15.0+). Syntax-only, no `GetOperation`; the kind is read through `EnumProvider` because the member is absent at the netstandard2.1 floor. A variable named `Continue` binds first, so the variable and the statement resolve independently per spelling and method. |
| `Rec` is collected like any identifier | Every synthesis site (table, tableextension, page, page extension/customization, request page, report, xmlport, `TableNo` `OnRun` local) names it literally `Rec`, so `rec`/`REC` are reported against `Rec`; a user parameter named `Rec`/`rec` gets its declared casing. |

## Deliberate non-reports

- `ObjectIdSyntax` subtypes (`Record 18`): IDs have no casing.
- Namespace parts when `GetContainingNamespaceQualifiedNameWithReflection()` returns null; the object and member names are still checked.
- Script, stylesheet and image files referenced by a control add-in: they are never opened, and their path literals are not compared. String property values are skipped, and comma-separated string values hold only string literal tokens, which are neither identifiers nor keywords.
- The `extends` list of an interface. `GetSymbolInfo` returns no symbol for an object name reference under an interface (see SDK facts), so the group is skipped ([#739](https://github.com/ALCops/Analyzers/issues/739)).
- Enum data types, implemented interfaces and the entries of `IncludedPermissionSets`, `ExcludedPermissionSets`, `Customizations` and `ObjectEntitlements`, qualified or not, that share their name with a control add-in. `GetSymbolInfo` returns the add-in instead of the object referred to (see SDK facts), so the declared casing is unknown and a wrongly cased reference stays unreported too.
- The codeunit in `Implementation = IFoo = MyCodeunit`, qualified or not, when it shares its name with an interface. `GetSymbolInfo` returns the interface instead of the codeunit (see SDK facts), so the declared casing is unknown and a wrongly cased reference stays unreported too.

## Known issues

- On SDK 13.0 to 14.x, `lookup(Item.type)` is reported against a table `Type` in a namespace `Item`, although it refers to the field `type` of table `Item`. For `CalcFormula`, `PropertySemanticModel` on those versions looks the name up as a table before it consults the bound field access; from 15.0 the bound node comes first.
- Option members of platform table fields (e.g. `"Object Type"::XMLport`) resolve via the semantic model to the platform's own casing, whatever it is.

## SDK facts

- XmlPort canonical spelling differs by context: `xmlport` as object keyword (`SyntaxFacts`), `XmlPort` as data type (`NavTypeKindExtensions`) and as `ObjectType::XmlPort` member (`SymbolKind` enum), `Xmlport` as static class and `::` left side (bound to `XmlportClassTypeSymbol`, literally named `"Xmlport"`).
- `GetSemanticInfoSymbolInNonMemberContext` derives the `SymbolKind` from the enclosing `SubtypedDataTypeSyntax.TypeName`, so `GetSymbolInfo` on the inner identifier of a subtyped data type resolves the referenced object.
- `GetSymbolInfo` on a `QualifiedNameSyntax` subtype routes through `GetSymbolFromObjectReference`, which has an explicit `QualifiedName` case (`LookupObjectTypeSymbol`).
- `PropertySemanticModel` looks up both sides of an `Implementation` value as an interface first and as a codeunit second.
- A namespace qualifier is always complete: `Binder.BindNamespaceSymbol` resolves its first part from the global namespace, so `Enum Scanning.ScanFailure` inside `namespace MyCompany.Scanning` fails with AL0791.
- `continue` is never a keyword token: `SyntaxFacts.GetALKeywordKind` has no `CONTINUE`, and `continue;` is an `ExpressionStatementSyntax` over an `IdentifierNameSyntax`. The binder rebinds it as `BoundContinueStatement` only when the identifier is unbound and the runtime is Spring2025 or later; `GetSymbolInfo` on it returns no symbol. `SyntaxKind.ContinueKeyword` exists from SDK 16 and is not in `IsKeyword()`.
- The receiver in `Xmlport.Run` binds to `BoundClassType` whose symbol is the `LanguageClassTypeSymbol` (`Xmlport`, `Codeunit`, `Page`, `Report`, `Query`, `Database`, `System`, ...).
- `Rec`/`xRec` are synthesized variable symbols with a null `DeclaringSyntaxReference` and literal names.
- `QuoteIdentifierIfNeeded` quotes only object keywords outside the keyword-allowed-identifier list, so `Continue`, `continue`, `Rec`, `Xmlport` and `Codeunit` come back unquoted and the shared fix needs no special case.
- `ObjectParser.GetControlAddInObjectProperties`: `Scripts`, `StyleSheets` and `Images` parse as `CommaSeparatedStringsPropertyValueSyntax` (a list of childless `StringLiteralValueSyntax`); `StartupScript`, `RecreateScript` and `RefreshScript` as `StringPropertyValueSyntax`; the size properties as integer literals; the stretch and shrink properties as booleans.
- Control add-in parameters cannot be `var` (AL0420) and must have a serializable type (AL0430): `Record` is rejected, so an enum is the only object reference possible in the body.
- `GetSymbolInfo` first tries `GetDeclaredSymbol` on the identifier's parent, so a declaration name resolves to its own symbol. For an `ObjectNameReference` parent (enum data types, implemented interfaces) that call looks up a control add-in by name and wins over the lookup of the object referred to. When there is no such add-in, `GetSemanticInfoSymbolInNonMemberContext` picks the object kind from the parent of the `ObjectNameReference` (`CodeunitObject`, `EnumType`, `PageUserControl`, `EnumDataType`), the same in 12.0 and 30.0. An interface's `extends` list has no case there, so `GetSymbolInfo` returns no symbol for it.
- The `extends` target of an extension object is an `ObjectReference` (`ObjectNameOrIdSyntax`), not an `ObjectNameReference`.

## Test notes

- `QualifiedNameRoleCollisionCalcFormula` is gated at 15.0 because of the `CalcFormula` lookup order on SDK 13.0 to 14.x (see Known issues).
- The `PageCustomization` fixtures (keyword and identifier suites) declare the customized page in the same file, which the compiler only accepts from 13.0; both suites skip them below that version.
- The `ControlAddIn` fixtures carry no script properties: the harness file system has no root directory, so `Scripts` crashes the binder (AL0999), `StartupScript` with a relative path fails with AL0327, and with a URL with AL0465.
- The `ContinueStatement` and `ContinueVariableAndStatementInDifferentScopes` cases are gated at 15.0 because a bare `continue;` only compiles from runtime Spring2025.

## CodeFix: CasingMismatchCodeFix

| Decision | Rationale |
|---|---|
| One provider (`CodeFixes/CasingMismatchKeyword.cs`) registered for the whole FC0002 ID, fixing every diagnostic that carries `CanonicalText` in its properties | Keyword and identifier diagnostics share the same fix shape, so one provider covers both analyzers. |
| Replacement text is `CanonicalText.QuoteIdentifierIfNeededWithReflection()` | Re-quotes names that need quotes (`"MY TABLE"` becomes `"My Table"`) and drops unnecessary quotes (`"IMYINTERFACE"` becomes `IMyInterface`) instead of copying the original quoting. |
