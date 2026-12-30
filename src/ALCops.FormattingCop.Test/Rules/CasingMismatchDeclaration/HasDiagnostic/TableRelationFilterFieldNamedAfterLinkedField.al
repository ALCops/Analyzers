table 50100 First
{
    fields
    {
        field(1; code; Code[20]) { }
    }
}

table 50102 MyTable
{
    fields
    {
        field(1; Code; Code[20]) { }
        field(2; MyField; Code[20])
        {
            TableRelation = First where([|Code|] = field(Code));
        }
    }
}
