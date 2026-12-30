codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyParameter: BigInteger)
    var
        MySource: Record MySource;
        MyTable: Record MyTable;
        MyVariable: BigInteger;
    begin
        [|MyTable.Get(MySource."Source Ref. No.")|];
        [|MyTable.Get(MyVariable)|];
        [|MyTable.Get(MyParameter)|];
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

table 50101 MySource
{
    fields
    {
        field(1; "Entry No."; Integer) { }
        field(2; "Source Ref. No."; BigInteger) { }
    }
    keys
    {
        key(PK; "Entry No.") { }
    }
}
