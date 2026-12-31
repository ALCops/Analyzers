table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    var
        TempMyTable: Record MyTable temporary;
    begin
        [|TempMyTable.Validate(MyField, 1)|];
        [|TempMyTable.Insert(true)|];
    end;
}
