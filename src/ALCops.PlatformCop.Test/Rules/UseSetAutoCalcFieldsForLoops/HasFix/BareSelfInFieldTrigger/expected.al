table 50100 MyTable
{
    fields
    {
        field(1; Id; Integer)
        {
            trigger OnValidate()
            begin
                SetAutoCalcFields(MyFlowField);
                if FindSet() then
                    repeat
                    until Next() = 0;
            end;
        }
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
