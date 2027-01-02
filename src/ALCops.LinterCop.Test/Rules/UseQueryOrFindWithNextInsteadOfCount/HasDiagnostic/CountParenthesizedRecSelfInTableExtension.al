tableextension 50100 MyTableExt extends MyTable
{
    procedure MyProcedure()
    begin
        if [|(Rec.Count()) = 1|] then;
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
    }
}
