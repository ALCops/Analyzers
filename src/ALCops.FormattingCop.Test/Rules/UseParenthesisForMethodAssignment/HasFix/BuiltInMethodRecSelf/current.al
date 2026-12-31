table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
        [|Rec.ReadIsolation := IsolationLevel::ReadCommitted;|]
    end;
}
