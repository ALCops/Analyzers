tableextension 50100 MyTableExtension extends MyTable
{
    procedure MyProcedure()
    begin
        [|Rec.SetRange(MyField, '<>%1', 'test')|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }
}
