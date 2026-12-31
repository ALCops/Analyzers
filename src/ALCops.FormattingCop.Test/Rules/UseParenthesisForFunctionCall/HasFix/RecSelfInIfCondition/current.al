table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
        if [|Rec.IsEmpty|] then
            exit;
    end;
}
