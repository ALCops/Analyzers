table 50100 MyTable
{
    fields
    {
        field(1; "Table ID"; Integer) { }
        field(2; MyRelation; Integer)
        {
            TableRelation = MyTable."Table ID" where("Table ID" = const([|database|]::MyTable));
        }
        field(3; MyConditionalRelation; Integer)
        {
            TableRelation = if ("Table ID" = const([|database|]::MyTable)) MyTable."Table ID";
        }
        field(4; MyLookup; Integer)
        {
            FieldClass = FlowField;
            CalcFormula = count(MyTable where("Table ID" = filter([|database|]::MyTable | [|database|]::MyTable)));
        }
    }
}

table 50101 Database
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}