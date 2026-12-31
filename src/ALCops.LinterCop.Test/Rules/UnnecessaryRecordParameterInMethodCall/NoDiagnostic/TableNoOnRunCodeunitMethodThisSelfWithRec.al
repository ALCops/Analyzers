table 50100 MyTable
{
    fields
    {
        field(1; Name; Text[100]) { }
    }
}

codeunit 50100 MyCodeunit
{
    TableNo = MyTable;

    trigger OnRun()
    begin
        this.MyCodeunitProcedure([|Rec|]);
    end;

    local procedure MyCodeunitProcedure(MyTableParam: Record MyTable)
    begin
    end;
}
