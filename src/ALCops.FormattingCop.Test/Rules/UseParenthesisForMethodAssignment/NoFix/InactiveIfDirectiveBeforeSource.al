table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
        [|Rec.SetValue :=
#if CLEAN25
            6 +
#endif
            5;|]
    end;

    procedure SetValue(NewValue: Integer)
    begin
    end;
}
