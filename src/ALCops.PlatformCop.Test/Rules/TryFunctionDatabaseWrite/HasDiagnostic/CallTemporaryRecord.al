codeunit 50100 MyCodeunit
{
    [TryFunction]
    procedure TryWork()
    var
        TempMyRecord: Record MyTable temporary;
        MyTempTable: Record MyTempTable;
    begin
        [|TempMyRecord.Validate(MyField, 1)|];
        [|TempMyRecord.MyProcedure()|];
        [|MyTempTable.Validate(MyField, 1)|];
        [|MyTempTable.MyProcedure()|];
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

table 50101 MyTempTable
{
    TableType = Temporary;

    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
    end;
}
