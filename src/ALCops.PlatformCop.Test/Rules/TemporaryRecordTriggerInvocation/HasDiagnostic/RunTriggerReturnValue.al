codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    begin
        [|GetMyTable().Validate(MyField, 1)|];
        [|GetMyTable().Insert(true)|];
    end;

    local procedure GetMyTable() TempMyTable: Record MyTable temporary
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
