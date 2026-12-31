table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
        [|Rec.SetValue :=
#pragma warning disable AL0432
            5
#pragma warning restore AL0432
            ;|]
    end;

    procedure SetValue(NewValue: Integer)
    begin
    end;
}
