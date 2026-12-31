table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
        if [|Rec.IsEmpty|] // nothing to do
        then
            exit;
    end;
}
