codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    begin
        GetRecord().SetAutoCalcFields([|MyField|]);
    end;

    local procedure GetRecord() MyTable: Record MyTable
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
