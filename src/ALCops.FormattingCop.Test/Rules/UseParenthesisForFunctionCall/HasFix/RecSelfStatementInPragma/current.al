table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
        if MyField = 0 then
#pragma warning disable AL0432
            [|Rec.Delete|]
#pragma warning restore AL0432
        else
            exit;
    end;
}
