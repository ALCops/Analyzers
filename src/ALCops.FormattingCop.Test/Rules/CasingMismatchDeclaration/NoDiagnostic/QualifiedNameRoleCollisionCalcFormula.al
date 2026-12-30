namespace Item;

// `Item.Type` is the table in namespace Item, `Item.type` the field of table Item.
table 50000 MyTable
{
    fields
    {
        field(1; MyKey; Code[20]) { }
        field(2; MyField; Boolean)
        {
            FieldClass = FlowField;
            CalcFormula = exist([|Item|].[|Type|]);
        }
        field(3; MyOtherField; Code[20])
        {
            FieldClass = FlowField;
            CalcFormula = lookup([|Item|].[|type|]);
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

table 50002 Type
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }
}
