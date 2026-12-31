tableextension 50100 MyTableExt extends MyTable
{
    procedure MyProcedure()
    begin
        if [|this.Count() = 0|] then;
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
    }
}
