codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyParameter: BigInteger)
    var
        MyTable: Record MyTable;
    begin
        MyTable.Get([|MyParameter|]);
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
    }
    keys
    {
        key(PK; "Entry No.") { }
    }
}
