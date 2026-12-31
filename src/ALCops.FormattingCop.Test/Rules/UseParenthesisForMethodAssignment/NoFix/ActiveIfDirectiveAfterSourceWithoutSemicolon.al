table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
        [|SetValue := 5|]
#if not CLEAN25
            + 1
#endif
    end;

    procedure SetValue(NewValue: Integer)
    begin
    end;
}
