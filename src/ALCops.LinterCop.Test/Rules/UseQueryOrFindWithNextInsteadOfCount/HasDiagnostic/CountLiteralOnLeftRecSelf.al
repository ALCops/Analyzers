table 50100 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
    }

    procedure MyProcedure()
    begin
        if [|1 = Rec.Count()|] then;
    end;
}
