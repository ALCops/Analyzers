table 50100 MyTable
{
    TableType = Temporary;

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
        if Rec.FindSet() then
            repeat
                [|Rec.CalcFields(MyFlowField)|];
            until Rec.Next() = 0;
        if FindSet() then
            repeat
                [|CalcFields(MyFlowField)|];
            until Next() = 0;
    end;
}
