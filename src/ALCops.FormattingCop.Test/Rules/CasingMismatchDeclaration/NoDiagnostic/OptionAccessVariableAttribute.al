codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        [SecurityFiltering([|SecurityFilter|]::[|Filtered|])]
        MyLocalRecord: Record MyTable;
    begin
    end;

    var
        [SecurityFiltering([|SecurityFilter|]::[|Ignored|])]
        MyGlobalRecord: Record MyTable;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}