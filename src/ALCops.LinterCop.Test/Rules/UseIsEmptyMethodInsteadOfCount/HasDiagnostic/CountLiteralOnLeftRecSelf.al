table 50100 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
    }

    procedure MyProcedure()
    begin
        if [|0 = Rec.Count()|] then;
    end;
}
