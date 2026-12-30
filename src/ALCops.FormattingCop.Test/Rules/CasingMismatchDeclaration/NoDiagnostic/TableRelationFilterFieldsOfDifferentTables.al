table 50100 First
{
    fields
    {
        field(1; Code; Code[20]) { }
    }
}

table 50101 Second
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
        field(1; MyKey; Code[20]) { }
        field(2; MyField; Code[20])
        {
            TableRelation = First where([|Code|] = field(MyKey));
        }
        field(3; MyOtherField; Code[20])
        {
            TableRelation = Second where([|code|] = field(MyKey));
        }
        field(4; MyThirdField; Code[20])
        {
            TableRelation = Second where(Code = field(MyKey));
        }
    }
}
