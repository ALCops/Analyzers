table 50100 MyTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }

    procedure MyProcedure()
    begin
        Reset();
#pragma warning disable AL0432
        [|SetRange(MyField, '<>%1', 'test')|];
#pragma warning restore AL0432
        FindFirst();
    end;
}
