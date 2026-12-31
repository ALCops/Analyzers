table 50100 MyTable
{
    fields
    {
        field(1; Name; Text[100]) { }
    }

    procedure MyProcedure(MyTableParam: Record MyTable)
    begin
    end;
}

codeunit 50100 MyCodeunit
{
    var
        MyTable: Record MyTable;

    procedure CallMyProcedure()
    begin
        this.MyTable.MyProcedure([|MyTable|]);
    end;
}
