tableextension 50101 MyTableExt extends MyTable
{
    fields
    {
        field(50100; MyExtField; Integer)
        {
            trigger OnValidate()
            begin
                if FindSet() then
                    repeat
                        [|CalcFields(MyFlowField)|];
                    until Next() = 0;
            end;
        }
    }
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
