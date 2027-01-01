codeunit 50100 MyCodeunit
{
    procedure Caller()
    var
        MyOtherTable: Record MyOtherTable;
    begin
        MyOtherTable.MyProcedure();
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    internal procedure [|MyProcedure|]()
    begin
    end;
}

table 50101 MyOtherTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    internal procedure MyProcedure()
    begin
    end;
}
