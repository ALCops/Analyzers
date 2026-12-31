codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyTable;
        OtherTable: Record OtherTable;
    begin
        MyTable.SetAutoCalcFields(MyFlowField);
        repeat
            if MyTable.FindSet() then
                repeat
                    [|MyTable.CalcFields(MyOtherFlowField)|];
                until MyTable.Next() = 0;
            Clear(OtherTable);
        until OtherTable.Next() = 0;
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
        field(3; MyOtherFlowField; Integer)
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

table 50101 OtherTable
{
    fields
    {
        field(1; Id; Integer) { }
        field(2; MyFlowField; Integer)
        {
            FieldClass = FlowField;
            CalcFormula = count(OtherTable);
        }
    }

    keys
    {
        key(PK; Id) { Clustered = true; }
    }
}
