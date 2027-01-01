table 50100 MyTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }

    procedure MyProcedure()
    begin
        Reset();
#if not CLEAN25
        [|SetRange(MyField, '<>%1', 'test')|];
#endif
        FindFirst();
    end;
}
