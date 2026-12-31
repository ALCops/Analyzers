codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyValue: Text)
    var
        MyQuery: Query MyQuery;
    begin
        MyQuery.SetFilter(MyColumn, [|'*%1*'|], MyValue);
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }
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