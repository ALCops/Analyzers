table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
#if not CLEAN25
        [|Rec.SetValue := 5|]
#else
        Rec.NewValue := 5
#endif
    end;

    procedure SetValue(NewValue: Integer)
    begin
    end;

    procedure NewValue(Value: Integer)
    begin
    end;
}
