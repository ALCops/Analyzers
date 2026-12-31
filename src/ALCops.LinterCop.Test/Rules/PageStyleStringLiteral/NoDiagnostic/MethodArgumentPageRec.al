page 50100 MyPage
{
    SourceTable = MyTable;

    procedure MyProcedure()
    begin
        Rec.SetRange(MyField, [|'Standard'|]);
        Rec.SetStyle([|'Standard'|]);
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }

    procedure SetStyle(NewStyle: Text)
    begin
    end;
}
