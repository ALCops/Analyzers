codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyRecord: Record MyTable;
    begin
        MyRecord.SetAutoCalcFields(MyFlowField);
        LoadRecords := MyRecord;
        repeat
        until MyRecord.Next() = 0;
    end;

    local procedure LoadRecords(var MyRecord: Record MyTable)
    begin
        MyRecord.FindSet();
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; Id; Integer) { }
        field(2; MyFlowField; Integer)
        {
            FieldClass = FlowField;
            CalcFormula = count(MyTable);
        }
    }

    keys
    {
        key(PK; Id) { Clustered = true; }
    }
}
