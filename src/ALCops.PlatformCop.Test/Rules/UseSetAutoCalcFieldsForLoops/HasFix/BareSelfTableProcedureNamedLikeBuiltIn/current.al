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
        FindSet();
        FindFirst(1);
        repeat
            [|CalcFields(MyFlowField)|];
        until Next() = 0;
    end;

    procedure FindFirst(FromId: Integer)
    begin
        SetFilter(Id, '%1..', FromId);
    end;
}
