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

    procedure MyProcedure()
    var
        MyRecord: Record MyTable;
    begin
        if FindSet() then
            repeat
                [|MyRecord.CalcFields(MyFlowField)|];
                [|xRec.CalcFields(MyFlowField)|];
            until Next() = 0;
    end;
}
