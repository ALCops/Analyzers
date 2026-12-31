namespace MyPublisher.MyExtension.MyAppDomain;

codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyRecord: Record MyPublisher.MyExtension.MyAppDomain.MyTable;
    begin
        if [|MyRecord.Count() = 1|] then;
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
    }
}
