tableextension 50100 MyTableExtension extends MyTable
{
    procedure MyProcedure()
    begin
        [|this.ReadIsolation := IsolationLevel::ReadCommitted;|]
        [|this.SetValue := 5;|]
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure SetValue(NewValue: Integer)
    begin
    end;
}
