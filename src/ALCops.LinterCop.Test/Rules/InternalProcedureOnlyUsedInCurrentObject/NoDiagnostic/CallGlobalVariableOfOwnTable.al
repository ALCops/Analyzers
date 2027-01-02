table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    var
        Parent: Record MyTable;

    procedure Caller()
    begin
        Parent.MyProcedure();
    end;

    internal procedure [|MyProcedure|]()
    begin
    end;
}
