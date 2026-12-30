table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure(MyParameter: BigInteger)
    begin
        Get([|MyParameter|]);
    end;
}
