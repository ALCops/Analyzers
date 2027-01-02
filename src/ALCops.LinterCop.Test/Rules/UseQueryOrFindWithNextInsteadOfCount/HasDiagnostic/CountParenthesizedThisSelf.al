table 50100 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
    }

    procedure MyProcedure()
    begin
        if [|(this.Count()) = 1|] then;
    end;
}
