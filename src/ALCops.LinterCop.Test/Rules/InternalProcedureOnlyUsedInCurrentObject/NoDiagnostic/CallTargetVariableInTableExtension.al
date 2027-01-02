tableextension 50100 MyTableExtension extends MyTable
{
    procedure Caller()
    var
        Parent: Record MyTable;
    begin
        Parent.MyProcedure();
    end;

    internal procedure [|MyProcedure|]()
    begin
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
