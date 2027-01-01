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
        Rec.OnBeforeLoop();
        repeat
            [|Rec.CalcFields(MyFlowField)|];
        until Rec.Next() = 0;
    end;

    [IntegrationEvent(false, false)]
    procedure OnBeforeLoop()
    begin
    end;
}
