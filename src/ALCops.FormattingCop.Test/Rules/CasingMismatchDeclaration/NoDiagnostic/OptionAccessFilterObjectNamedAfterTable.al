namespace MyNs;

table 50100 MyLog
{
    fields
    {
        field(1; "Object ID"; Integer) { }
        field(2; MyLookup; Integer)
        {
            FieldClass = FlowField;
            // The page has the qualified name of a table, which differs in casing.
            CalcFormula = count(MyLog where("Object ID" = const(Page::MyNs.[|Item|])));
        }
        field(3; MyRelation; Integer)
        {
            TableRelation = MyLog."Object ID" where("Object ID" = const(Page::MyNs.[|Item|]));
        }
        field(4; MyTableLookup; Integer)
        {
            FieldClass = FlowField;
            CalcFormula = count(MyLog where("Object ID" = const(Database::MyNs.[|item|])));
        }
    }
}

page 50100 Item { }

table 50101 item
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}