table 50100 MyTable
{
    fields
    {
        field(1; "Table ID"; Integer) { }
        field(2; MyRelation; Integer)
        {
            TableRelation = MyTable."Table ID" where("Table ID" = const([|Database|]::MyTable));
        }
        field(3; MyConditionalRelation; Integer)
        {
            TableRelation = if ("Table ID" = const([|Database|]::MyTable)) MyTable."Table ID";
        }
        field(4; MyLookup; Integer)
        {
            FieldClass = FlowField;
            CalcFormula = count(MyTable where("Table ID" = filter([|Database|]::MyTable | [|Database|]::MyTable)));
        }
    }
}

table 50101 database
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}