table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
        [|Rec.SetValue :=
#if not CLEAN25
            5
#endif
            ;|]
    end;

    procedure SetValue(NewValue: Integer)
    begin
    end;
}
