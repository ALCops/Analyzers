table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
        [|this.ReadIsolation := IsolationLevel::ReadCommitted;|]
        [|this.SetValue := 5;|]
    end;

    procedure SetValue(NewValue: Integer)
    begin
    end;
}
