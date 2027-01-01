table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    [TryFunction]
    procedure TryWork()
    begin
        [|Rec.MyProcedure()|];
    end;

    procedure MyProcedure()
    begin
    end;
}
