table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
        if MyField = 0 then
#if not CLEAN25
            [|Rec.Delete|]
#endif
        else
            exit;
    end;
}
