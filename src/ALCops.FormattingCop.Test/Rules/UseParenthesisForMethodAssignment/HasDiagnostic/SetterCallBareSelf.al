table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
        [|ReadIsolation := IsolationLevel::ReadCommitted;|]
        [|SetValue := 5;|]
    end;

    procedure SetValue(NewValue: Integer)
    begin
    end;
}
