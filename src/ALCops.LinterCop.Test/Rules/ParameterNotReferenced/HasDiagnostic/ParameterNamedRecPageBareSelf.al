table 50100 MyTable
{
    fields
    {
        field(1; "No."; Integer) { }
        field(2; Name; Text[100]) { }
    }
}

page 50100 MyPage
{
    SourceTable = MyTable;

    procedure MyProcedure([|Rec: Record MyTable|])
    begin
        SetRange(Name, 'x');
    end;
}
