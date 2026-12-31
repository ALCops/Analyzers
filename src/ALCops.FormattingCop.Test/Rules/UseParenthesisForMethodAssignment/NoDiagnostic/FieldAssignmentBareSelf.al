table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
        [|MyField := 5;|]
        [|MyField += 5;|]
    end;
}
