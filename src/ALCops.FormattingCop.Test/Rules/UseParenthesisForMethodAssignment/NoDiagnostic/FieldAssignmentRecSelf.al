table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
        [|Rec.MyField := 5;|]
        [|Rec.MyField += 5;|]
    end;
}
