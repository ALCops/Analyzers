tableextension 50101 MyTableExt extends MyTable
{
    [TryFunction]
    procedure TryWork()
    begin
        [|this.MyProcedure()|];
    end;

    procedure MyProcedure()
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
