table 50100 MyTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }

    procedure MyProcedure()
    begin
        Reset();
#region Filters
        [|SetRange(MyField, '<>%1', 'test')|];
#endregion
        FindFirst();
    end;
}
