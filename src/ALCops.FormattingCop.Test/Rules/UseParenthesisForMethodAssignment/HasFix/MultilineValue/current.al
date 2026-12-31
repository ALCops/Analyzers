table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
        [|Rec.SetValue :=
            MyField +
            1;|]
    end;

    procedure SetValue(NewValue: Integer)
    begin
    end;
}
