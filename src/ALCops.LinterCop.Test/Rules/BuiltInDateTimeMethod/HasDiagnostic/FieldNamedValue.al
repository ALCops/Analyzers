table 50100 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
        field(2; Value; DateTime) { }
    }

    procedure MyProcedure()
    var
        MyTable: Record MyTable;
        MyDate: Date;
    begin
        MyDate := [|DT2Date(MyTable.Value)|];
        MyDate := [|DT2Date(Rec.Value)|];
        MyDate := [|DT2Date(Value)|];
    end;
}
