table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    internal procedure [|MyProcedure|]()
    var
        Parent: Record MyTable;
    begin
        if Parent.Get(MyField) then
            Parent.MyProcedure();
    end;
}
