codeunit 50100 MyCodeunit
{
    [TryFunction]
    procedure TryWork()
    var
        TempMyRecord: Record MyTable temporary;
    begin
        [|TempMyRecord.Validate(MyField, 1)|];
        [|TempMyRecord.MyProcedure()|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
    end;
}
