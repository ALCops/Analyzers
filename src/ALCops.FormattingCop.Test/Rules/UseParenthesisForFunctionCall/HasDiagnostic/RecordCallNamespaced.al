namespace MyPublisher.MyExtension.MyAppDomain;

codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyPublisher.MyExtension.MyAppDomain.MyTable;
    begin
        [|MyTable.FindFirst|];
        if [|MyTable.IsEmpty|] then
            exit;
        [|MyTable.Modify|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
