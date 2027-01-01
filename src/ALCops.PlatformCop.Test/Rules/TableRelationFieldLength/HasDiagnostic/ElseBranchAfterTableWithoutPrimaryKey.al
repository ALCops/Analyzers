table 50100 "My Table"
{
    fields
    {
        field(1; MyField; Code[20]) { }

        field(2; [|"My TableRelation Field"|]; Code[10])
        {
            TableRelation = if (MyField = const('')) "My Blob Table" else "My Other Table";
        }
    }
}

// No field can form a key, so the table has no primary key (AL0464)
table 50101 "My Blob Table"
{
    fields
    {
        field(1; MyField; Blob) { }
    }
}

table 50102 "My Other Table"
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }
}
