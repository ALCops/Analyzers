table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure Caller()
    var
        MyTable: Record MyTable;
    begin
        MyTable.MyProcedure();
    end;

    internal procedure [|MyProcedure|]()
    begin
    end;
}
