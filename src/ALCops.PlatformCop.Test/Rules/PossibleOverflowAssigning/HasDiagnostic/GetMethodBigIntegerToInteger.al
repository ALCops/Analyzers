codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyParameter: BigInteger)
    var
        MySource: Record MySource;
        MyTable: Record MyTable;
        MyLine: Record MyLine;
        MyVariable: BigInteger;
    begin
        MyTable.Get([|MySource."Source Ref. No."|]);
        MyTable.Get([|MyVariable|]);
        MyTable.Get([|MyParameter|]);
        MyTable.Get([|3000000000L|]); // Constant outside the Integer range
        MyLine.Get(MySource."Document No.", [|MySource."Source Ref. No."|]);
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

table 50101 MyLine
{
    fields
    {
        field(1; "Document No."; Code[20]) { }
        field(2; "Line No."; Integer) { }
    }
    keys
    {
        key(PK; "Document No.", "Line No.") { }
    }
}

table 50102 MySource
{
    fields
    {
        field(1; "Entry No."; Integer) { }
        field(2; "Document No."; Code[20]) { }
        field(3; "Source Ref. No."; BigInteger) { }
    }
    keys
    {
        key(PK; "Entry No.") { }
    }
}
