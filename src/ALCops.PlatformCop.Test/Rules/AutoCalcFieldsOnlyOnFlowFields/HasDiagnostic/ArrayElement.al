codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTables: array[2] of Record MyTable;
    begin
        MyTables[1].SetAutoCalcFields(MyFlowField, [|MyField|]);
        MyTables[1].SetAutoCalcFields([|MyTables[1].MyField|]);
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
        field(2; MyFlowField; Integer)
        {
            FieldClass = FlowField;
        }
        field(3; MyBlobField; Blob) { }
    }
}
