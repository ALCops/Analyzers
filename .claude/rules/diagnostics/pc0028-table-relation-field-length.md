---
paths:
  - "src/ALCops.PlatformCop/**/TableRelationFieldLength*"
  - "src/ALCops.PlatformCop.Test/Rules/TableRelationFieldLength/**"
---

# PC0028: TableRelationFieldLength

## Purpose

Detects a field whose `TableRelation` points to a longer field. A value that fits the related field does not fit the referencing one, so selecting it fails at runtime.

Registers a symbol action on `Field`; main type `TableRelationFieldLength`.

## Design decisions

| Decision | Rationale |
|---|---|
| A relation that names only a table is compared with the field of its primary key, read through `PrimaryKey` and not `Keys` | A table without a `keys` section has a synthesized primary key that `Keys` never lists (`receiver-forms.md`), and the relation points to that key like to a declared one (`TableRelationSynthesizedPrimaryKey`) |
| A related table without any primary key counts as having no key field: that branch of the relation is skipped and the `else` branches are still checked | The table does not compile, but the analyzer runs on it in the editor; stopping at that branch would hide a mismatch in a later one (`ElseBranchAfterTableWithoutPrimaryKey`) |
| Extension objects: fields added by a tableextension are checked (`TableRelationLongerInTableExtension`), and a relation may point to such a field (`TableExtRelationLonger`), except when a fully qualified relation names a field from an extension in another namespace than the table (Known issues) | The symbol action fires for every declared field, and a field that the related table does not declare itself is looked up in the tableextensions of the current module |

## Deliberate non-reports

- A relation that names only a table with a composite primary key: no single key field to compare with.
- A relation to a table for which the compiler finds no primary key, because no field can form one (`TableRelationToTableWithoutPrimaryKey`, `TableRelationToTableWithoutPrimaryKeyWithNamespace`).
- Obsolete symbols (standard ALCops convention).

## Known issues

- A `TableRelation` set in the `modify` block of a tableextension is never checked: the block is a `Change` symbol, not a `Field`, and the modified field does not carry the property itself.
- A relation to a field that a tableextension in a referenced app adds is not checked: the lookup reads the objects declared in the current module only.
- A fully qualified relation to a field that a tableextension adds is not checked when the extension is in another namespace than the table: an added field belongs to the namespace of its extension, and the lookup compares that with the namespace of the table written in the relation. The same relation without a namespace is checked.
- A relation that names only a table, qualified with a namespace of one segment (`Setup."My Table"`), is not checked: the two-part name is read as table and field. With the field name added, or with a longer namespace, it is checked.
- The related field name and the namespace in a relation are compared case-sensitively, so a relation that spells either in another casing than its declaration is not checked; the table name is matched in any casing for its primary key and for a field the table declares itself, but case-sensitively for a field that a tableextension adds.
- When two apps declare a table with the same name in different namespaces, the lookup by name takes the first match and ignores `using` directives. A relation written without a namespace can then be compared with the wrong table, which gives a false or a missed report; a fully qualified relation to the other table is only missed, because the namespace of the first match is compared. Within one app the compiler rejects the duplicate name (AL0197).

## SDK facts

- `ITableTypeSymbol.PrimaryKey` is the first declared key, else a key synthesized over the lowest-numbered field of the table that has a key-capable type (Blob is not, Media and MediaSet are), the Normal field class and no `SqlTimestamp`, else null. Null is therefore limited to tables that the compiler rejects with AL0464 (no suitable default key) or AL0366 (no normal field); a table that only omits `keys` never reaches it (verified against SDK 12.0.13.24028 and 30.0.47.38153, `TableTypeSymbol.GetPrimaryKey`, `TableObjectMembers.CheckIfDefaultKeyCanBeDetermined`).

## Test notes

- Fixtures with a related table that has no primary key do not compile and run in the `*InDocumentWithErrors` methods, which also assert that the analyzer does not throw.
