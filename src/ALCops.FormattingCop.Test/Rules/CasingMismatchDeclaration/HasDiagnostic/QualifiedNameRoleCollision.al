namespace Item;

table 50000 MyTable
{
    fields
    {
        field(1; MyField; Enum Item.[|type|]) { }
        field(2; MyOtherField; Code[20])
        {
            TableRelation = Item.[|Type|];
        }
    }
}

table 50001 Item
{
    fields
    {
        field(1; type; Code[20]) { }
    }
}

enum 50000 Type
{
    value(0; None) { }
}
