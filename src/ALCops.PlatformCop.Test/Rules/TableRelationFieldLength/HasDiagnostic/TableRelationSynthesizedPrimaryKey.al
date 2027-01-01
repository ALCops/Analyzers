table 50100 "My Table"
{
    fields
    {
        field(1; MyField; Code[20]) { }

        field(2; [|"My TableRelation Field"|]; Code[10])
        {
            TableRelation = "My Other Table";
        }
    }
}

// Without a keys section the compiler synthesizes the primary key over MyField
table 50101 "My Other Table"
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }
}
