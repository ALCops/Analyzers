codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        [SecurityFiltering([|securityfilter|]::[|filtered|])]
        MyLocalRecord: Record MyTable;
    begin
    end;

    var
        [SecurityFiltering([|SECURITYFILTER|]::[|IGNORED|])]
        MyGlobalRecord: Record MyTable;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}