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
        if FindSet() then
            repeat
                [|this.CalcFields(MyFlowField)|];
            until Rec.Next() = 0;
        if this.FindSet() then
            repeat
                [|CalcFields(MyFlowField)|];
            until this.Next() = 0;
    end;
}
