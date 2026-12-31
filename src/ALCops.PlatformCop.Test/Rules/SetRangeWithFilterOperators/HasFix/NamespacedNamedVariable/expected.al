namespace MyPublisher.MyExtension.MyAppDomain;

codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyRecord: Record MyPublisher.MyExtension.MyAppDomain.MyTable;
    begin
        MyRecord.SetFilter(MyField, '<>%1', 'test');
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }
}
