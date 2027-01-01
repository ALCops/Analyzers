codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        FirstRecord: Record MyTable;
        SecondRecord: Record MyTable;
    begin
        if FirstRecord.FindSet() and SecondRecord.FindSet() then
            repeat
                [|FirstRecord.CalcFields(MyFlowField)|];
                [|SecondRecord.CalcFields(MyFlowField)|];
            until (FirstRecord.Next() = 0) or (SecondRecord.Next() = 0);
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
