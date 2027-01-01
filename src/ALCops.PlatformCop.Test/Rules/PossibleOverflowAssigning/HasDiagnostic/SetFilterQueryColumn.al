codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyQuery: Query MyQuery;
        MyLongCode: Code[20];
    begin
        MyQuery.SetFilter(MyColumn, '<>%1', [|MyLongCode|]);
    end;
}

query 50100 MyQuery
{
    elements
    {
        dataitem(MyDataItem; MyTable)
        {
            column(MyColumn; MyField) { }
        }
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[10]) { }
        field(2; MyField; Code[10]) { }
        field(3; MyLongField; Code[20]) { }
    }
}
