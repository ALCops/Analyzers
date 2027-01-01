tableextension 50100 MyTableExtension extends MyTable
{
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
