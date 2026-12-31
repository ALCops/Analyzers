codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyTable;
    begin
        SetAutoCalcFields([|MyTable.MyField|]);
        MyTable.SetAutoCalcFields([|MyTable.MyField|], true);
    end;

    local procedure SetAutoCalcFields(Value: Integer)
    begin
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

    procedure SetAutoCalcFields(Value: Integer; Enabled: Boolean)
    begin
    end;
}
