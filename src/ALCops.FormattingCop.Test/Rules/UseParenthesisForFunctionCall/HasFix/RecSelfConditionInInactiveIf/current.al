table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
        if
#if CLEAN25
            (MyField = 1) and
#endif
            [|Rec.IsEmpty|]
#if CLEAN25
            and (MyField = 1)
#endif
        then
            exit;
    end;
}
