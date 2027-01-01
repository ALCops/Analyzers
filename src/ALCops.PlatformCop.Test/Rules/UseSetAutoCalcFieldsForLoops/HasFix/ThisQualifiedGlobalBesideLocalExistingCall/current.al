codeunit 50100 MyCodeunit
{
    var
        MyRecord: Record MyTable;

    procedure MyProcedure()
    var
        MyRecord: Record MyTable;
    begin
        MyRecord.SetAutoCalcFields(MyFlowField);
        if this.MyRecord.FindSet() then
            repeat
                [|this.MyRecord.CalcFields(MyFlowField)|];
            until this.MyRecord.Next() = 0;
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
