codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyQuery: Query MyQuery;
        MyDate: Date;
    begin
        MyDate := [|DT2Date(MyQuery.MyColumn)|];
    end;
}

query 50100 MyQuery
{
    elements
    {
        dataitem(MyDataItem; MyTable)
        {
            column(MyColumn; "My DateTime") { }
        }
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
        field(2; "My Date"; Date) { }
        field(3; "My Time"; Time) { }
        field(4; "My DateTime"; DateTime) { }
    }
}
