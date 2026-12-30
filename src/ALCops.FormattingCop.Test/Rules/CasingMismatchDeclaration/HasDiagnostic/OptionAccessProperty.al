namespace MyNs;

enum 50100 MyEnum
{
    value(0; Open) { }
    value(1; Released) { }
}

table 50100 MyTable
{
    fields
    {
        field(1; "Table ID"; Integer) { }
        field(2; Status; Enum MyEnum) { }
        field(3; MyRelation; Integer)
        {
            TableRelation = MyTable."Table ID" where("Table ID" = const([|database|]::[|mytable|]), Status = const([|myenum|]::[|released|]));
        }
        field(4; MyLookup; Integer)
        {
            FieldClass = FlowField;
            CalcFormula = count(MyTable where("Table ID" = const(Database::[|myns|].[|MYTABLE|]), Status = filter(MyEnum::[|open|] | [|MYENUM|]::Released)));
        }
    }
}

page 50100 MyPage
{
    SourceTable = MyTable;
    SourceTableView = where(Status = const([|myenum|]::[|released|]));

    layout
    {
        area(Content)
        {
            field(MyControl; Rec."Table ID")
            {
                Visible = Rec.Status = Rec.[|status|]::[|released|];
            }
            field(MyExpression; Rec.Status = Rec.[|STATUS|]::[|open|]) { }
        }
    }
}