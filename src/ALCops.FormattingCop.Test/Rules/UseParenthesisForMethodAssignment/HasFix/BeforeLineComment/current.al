table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
        [|Rec.SetValue := 5;|] // note
        exit;
    end;

    procedure SetValue(NewValue: Integer)
    begin
    end;
}
