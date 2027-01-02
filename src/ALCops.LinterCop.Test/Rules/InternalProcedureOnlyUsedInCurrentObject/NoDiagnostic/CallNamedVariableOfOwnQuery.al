query 50100 MyQuery
{
    elements
    {
        dataitem(MyDataItem; MyTable)
        {
            column(MyColumn; MyField) { }
        }
    }

    procedure Caller()
    var
        MyQuery: Query MyQuery;
    begin
        MyQuery.MyProcedure();
    end;

    internal procedure [|MyProcedure|]()
    begin
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
