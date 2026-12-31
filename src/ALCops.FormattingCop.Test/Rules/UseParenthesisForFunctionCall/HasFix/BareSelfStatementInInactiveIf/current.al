table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
        if MyField = 0 then
#if CLEAN25
            Error('')
#endif
            [|Delete|]
#if CLEAN25
            Error('')
#endif
        else
            exit;
    end;
}
