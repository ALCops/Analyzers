table 50100 MyTable
{
    TableType = Temporary;

    fields
    {
        field(1; "Entry No."; Integer) { }
    }

    procedure MyProcedure()
    begin
        if [|Rec.Count() = 0|] then;
    end;
}
