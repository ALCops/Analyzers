table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
        if
#pragma warning disable AL0432
            [|Rec.IsEmpty|]
#pragma warning restore AL0432
        then
            exit;
    end;
}
