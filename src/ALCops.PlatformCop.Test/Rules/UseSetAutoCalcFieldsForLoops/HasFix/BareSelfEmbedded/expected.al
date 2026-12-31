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
    begin
        if Id > 0 then begin
            SetAutoCalcFields(MyFlowField);
            if FindSet() then
                repeat
                until Next() = 0;
        end;
    end;
}
