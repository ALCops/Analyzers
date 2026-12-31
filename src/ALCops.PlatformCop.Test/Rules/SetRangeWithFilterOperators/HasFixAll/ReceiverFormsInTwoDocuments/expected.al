table 50100 MyTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }

    procedure MyProcedure()
    begin
        SetFilter(MyField, '<>%1', 'test');
        Rec.SetFilter(MyField, '<>%1', 'test');
    end;
}
/*EOD*/
codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyRecord: Record MyTable;
    begin
        MyRecord.SetFilter(MyField, '<>%1', 'test');
    end;
}