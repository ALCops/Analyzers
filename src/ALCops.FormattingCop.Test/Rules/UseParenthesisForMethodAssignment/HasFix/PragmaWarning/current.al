table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
#pragma warning disable AL0432
        [|Rec.SetValue := 5;|]
#pragma warning restore AL0432
        exit;
    end;

    procedure SetValue(NewValue: Integer)
    begin
    end;
}
