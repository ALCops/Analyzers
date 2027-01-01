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
        this.SetAutoCalcFields(MyFlowField);
        this.Load := 1;
        repeat
        until this.Next() = 0;
    end;

    procedure Load(FromId: Integer)
    begin
        SetFilter(Id, '%1..', FromId);
        FindSet();
    end;
}
