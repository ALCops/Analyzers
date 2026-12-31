table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
        [|this.MyField := 5;|]
        [|this.MyField += 5;|]
    end;
}
