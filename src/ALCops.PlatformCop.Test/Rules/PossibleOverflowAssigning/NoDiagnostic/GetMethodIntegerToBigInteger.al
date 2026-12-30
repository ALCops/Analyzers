codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyInteger: Integer; MyBigInteger: BigInteger)
    var
        MyTable: Record MyTable;
    begin
        MyTable.Get([|MyInteger|]);
        MyTable.Get([|MyBigInteger|]);
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; "Entry No."; BigInteger) { }
    }
    keys
    {
        key(PK; "Entry No.") { }
    }
}
