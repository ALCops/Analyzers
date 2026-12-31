table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
#if not CLEAN25
        [|Rec.SetValue := 5;|]
#endif
        exit;
    end;

    procedure SetValue(NewValue: Integer)
    begin
    end;
}
