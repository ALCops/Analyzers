page 50100 MyPage
{
    SourceTable = MyTable;

    procedure MyProcedure()
    begin
        SetRange(MyField, [|'Standard'|]);
        SetStyle([|'Standard'|]);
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
