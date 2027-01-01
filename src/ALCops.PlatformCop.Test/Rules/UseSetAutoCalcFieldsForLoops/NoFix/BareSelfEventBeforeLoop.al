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
        OnBeforeLoop();
        repeat
            [|CalcFields(MyFlowField)|];
        until Next() = 0;
    end;

    [IntegrationEvent(false, false)]
    procedure OnBeforeLoop()
    begin
    end;
}
