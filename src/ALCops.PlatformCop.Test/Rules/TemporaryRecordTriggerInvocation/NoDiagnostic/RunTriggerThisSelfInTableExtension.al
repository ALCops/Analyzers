tableextension 50100 MyTableExtension extends MyTable
{
    procedure MyProcedure()
    begin
        [|this.Validate(MyField, 1)|];
        [|this.Insert(true)|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
