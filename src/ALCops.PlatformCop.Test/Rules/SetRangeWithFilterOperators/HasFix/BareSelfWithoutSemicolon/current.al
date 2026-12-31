table 50100 MyTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }

    procedure MyProcedure()
    begin
        if MyField = '' then
            [|SetRange(MyField, '<>%1', 'test')|]
        else
            Reset();
    end;
}
