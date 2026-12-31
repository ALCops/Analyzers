page 50100 MyPage
{
    SourceTable = MyTable;

    trigger OnOpenPage()
    var
        MyValue: Text;
    begin
        Rec.SetFilter(MyField, [|'*%1*'|], MyValue);
        Rec.SetFilter(MyField, [|'@%1'|], MyValue);
        Rec.SetFilter(MyField, [|'?%1'|], MyValue);
    end;

    procedure MyProcedure(MyValue: Text)
    begin
        Rec.SetFilter(MyField, [|'*%1*'|], MyValue);
        Rec.SetFilter(MyField, [|'@%1'|], MyValue);
        Rec.SetFilter(MyField, [|'?%1'|], MyValue);
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }
}