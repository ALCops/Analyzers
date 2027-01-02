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
        Parent.MyProcedure := 42;
    end;

    internal procedure [|MyProcedure|](NewValue: Integer)
    begin
    end;
}
