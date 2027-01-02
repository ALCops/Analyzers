table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure Caller()
    var
        Parent: Record MyTable;
    begin
        MyProcedure();
        Parent.MyProcedure();
    end;

    internal procedure [|MyProcedure|]()
    begin
    end;
}
