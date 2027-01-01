codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyQuery: Query MyQuery;
    begin
        [|MyQuery.SetRange(MyColumn, 'A..B', '<>C')|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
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
