table 50100 MyTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }

    procedure MyProcedure()
    begin
        Reset();
#if CLEAN25
        SetCurrentKey(MyField);
#endif
        [|SetRange(MyField, '<>%1', 'test')|];
#if CLEAN25
        Ascending(false);
#endif
        FindFirst();
    end;
}
