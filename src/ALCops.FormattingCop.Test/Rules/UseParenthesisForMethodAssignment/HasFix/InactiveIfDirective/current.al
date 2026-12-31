table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
#if CLEAN25
        exit;
#endif
        [|Rec.SetValue := 5;|]
    end;

    procedure SetValue(NewValue: Integer)
    begin
    end;
}
