codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        TempMyTable: array[2] of Record MyTable temporary;
    begin
        [|TempMyTable[1].Validate(MyField, 1)|];
        [|TempMyTable[1].Insert(true)|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
