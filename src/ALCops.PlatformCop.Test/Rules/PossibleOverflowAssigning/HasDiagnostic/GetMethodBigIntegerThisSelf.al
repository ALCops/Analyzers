table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure(MyParameter: BigInteger)
    begin
        this.Get([|MyParameter|]);
    end;
}
