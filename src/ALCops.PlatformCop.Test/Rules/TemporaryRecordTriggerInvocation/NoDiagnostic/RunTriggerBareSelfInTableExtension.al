tableextension 50100 MyTableExtension extends MyTable
{
    procedure MyProcedure()
    begin
        [|Validate(MyField, 1)|];
        [|Insert(true)|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
