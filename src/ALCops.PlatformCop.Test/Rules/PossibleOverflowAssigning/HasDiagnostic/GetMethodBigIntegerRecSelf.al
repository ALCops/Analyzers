table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure(MyParameter: BigInteger)
    begin
        Rec.Get([|MyParameter|]);
    end;
}
