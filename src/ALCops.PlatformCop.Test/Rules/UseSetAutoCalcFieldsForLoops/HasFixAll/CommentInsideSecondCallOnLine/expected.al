codeunit 50100 MyCodeunit
{
    procedure MyProcedure(Process: Boolean)
    var
        MyTable: Record MyTable;
    begin
        if Process then begin
            MyTable.SetAutoCalcFields(MyFlowField, MyOtherFlowField);
            if MyTable.FindSet() then
                repeat
                    // above
                    /* why */
                    Message('');
                until MyTable.Next() = 0;
        end;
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
