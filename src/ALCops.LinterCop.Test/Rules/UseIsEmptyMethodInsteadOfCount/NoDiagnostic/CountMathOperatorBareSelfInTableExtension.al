tableextension 50100 MyTableExt extends MyTable
{
    procedure MyProcedure()
    var
        i: Integer;
    begin
        i := [|Count() + 0|];
        i := [|Count() - 0|];
        i := [|0 - Count()|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
    }
}
