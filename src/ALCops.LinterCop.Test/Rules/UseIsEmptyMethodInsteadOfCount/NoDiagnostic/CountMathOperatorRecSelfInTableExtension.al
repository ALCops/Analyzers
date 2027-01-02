tableextension 50100 MyTableExt extends MyTable
{
    procedure MyProcedure()
    var
        i: Integer;
    begin
        i := [|Rec.Count() + 0|];
        i := [|Rec.Count() - 0|];
        i := [|0 - Rec.Count()|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
    }
}
