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
            TableRelation = MyTable."Table ID" where("Table ID" = const([|Database|]::[|MyTable|]), Status = const([|MyEnum|]::[|Released|]));
        }
        field(4; MyLookup; Integer)
        {
            FieldClass = FlowField;
            CalcFormula = count(MyTable where("Table ID" = const(Database::[|MyNs|].[|MyTable|]), Status = filter(MyEnum::[|Open|] | [|MyEnum|]::Released)));
        }
    }
}

page 50100 MyPage
{
    SourceTable = MyTable;
    SourceTableView = where(Status = const([|MyEnum|]::[|Released|]));

    layout
    {
        area(Content)
        {
            field(MyControl; Rec."Table ID")
            {
                Visible = Rec.Status = Rec.[|Status|]::[|Released|];
            }
            field(MyExpression; Rec.Status = Rec.[|Status|]::[|Open|]) { }
        }
    }
}