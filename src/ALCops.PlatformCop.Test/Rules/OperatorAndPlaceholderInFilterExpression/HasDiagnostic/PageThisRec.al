page 50100 MyPage
{
    SourceTable = MyTable;

    trigger OnOpenPage()
    var
        MyValue: Text;
    begin
        this.Rec.SetFilter(MyField, [|'*%1*'|], MyValue);
        this.Rec.SetFilter(MyField, [|'@%1'|], MyValue);
        this.Rec.SetFilter(MyField, [|'?%1'|], MyValue);
    end;

    procedure MyProcedure(MyValue: Text)
    begin
        this.Rec.SetFilter(MyField, [|'*%1*'|], MyValue);
        this.Rec.SetFilter(MyField, [|'@%1'|], MyValue);
        this.Rec.SetFilter(MyField, [|'?%1'|], MyValue);
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }
}