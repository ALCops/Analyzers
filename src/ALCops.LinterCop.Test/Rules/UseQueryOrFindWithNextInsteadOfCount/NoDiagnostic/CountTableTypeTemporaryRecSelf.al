table 50100 MyTable
{
    TableType = Temporary;

    fields
    {
        field(1; "Entry No."; Integer) { }
    }

    procedure MyProcedure()
    begin
        if [|Rec.Count() = 1|] then;
    end;
}
