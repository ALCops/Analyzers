codeunit 50100 MyCodeunit
{
    var
        TempMyTable: Record MyTable temporary;

    procedure MyProcedure()
    begin
        [|TempMyTable.Validate(MyField, 1)|];
        [|TempMyTable.Insert(true)|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
