page 50100 MyPage
{
    SourceTable = MyTable;

    trigger OnOpenPage()
    begin
        Rec.MyProcedure();
    end;

    internal procedure [|MyProcedure|]()
    begin
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    internal procedure MyProcedure()
    begin
    end;
}
