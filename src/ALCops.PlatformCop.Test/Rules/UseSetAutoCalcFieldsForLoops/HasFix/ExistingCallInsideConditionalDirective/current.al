codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyTable;
    begin
#if not CLEAN25
        MyTable.SetCurrentKey(Id);
        MyTable.SetAutoCalcFields(MyFlowField);
#endif
        MyTable.SetRange(Id, 1);
        if MyTable.FindSet() then
            repeat
                [|MyTable.CalcFields(MyOtherFlowField)|];
            until MyTable.Next() = 0;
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
