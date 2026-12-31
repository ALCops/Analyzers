table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
        if
#if not CLEAN25
            [|Rec.IsEmpty|]
#endif
        then
            exit;
    end;
}
