tableextension 50100 MyTableExtension extends MyTable
{
    procedure Caller()
    begin
        this.MyProcedure();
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
