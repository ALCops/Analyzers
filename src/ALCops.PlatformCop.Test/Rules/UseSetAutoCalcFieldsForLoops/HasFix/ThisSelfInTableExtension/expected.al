tableextension 50101 MyTableExt extends MyTable
{
    procedure MyProcedure()
    begin
        this.SetAutoCalcFields(MyFlowField);
        if this.FindSet() then
            repeat
            until this.Next() = 0;
    end;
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
