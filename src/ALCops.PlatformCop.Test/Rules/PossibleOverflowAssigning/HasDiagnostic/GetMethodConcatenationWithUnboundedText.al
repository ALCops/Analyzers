codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyLongText: Text)
    var
        MyTable: Record MyTable;
    begin
        MyTable.Get([|'A' + MyLongText|]);
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[10]) { }
    }
}
