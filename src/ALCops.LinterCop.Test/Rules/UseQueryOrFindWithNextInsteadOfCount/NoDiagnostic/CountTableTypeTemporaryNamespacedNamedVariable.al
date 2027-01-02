namespace MyPublisher.MyExtension.MyAppDomain;

codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyPublisher.MyExtension.MyAppDomain.MyTable;
    begin
        if [|MyTable.Count() = 1|] then;
    end;
}

table 50100 MyTable
{
    TableType = Temporary;

    fields
    {
        field(1; "Entry No."; Integer) { }
    }
}
