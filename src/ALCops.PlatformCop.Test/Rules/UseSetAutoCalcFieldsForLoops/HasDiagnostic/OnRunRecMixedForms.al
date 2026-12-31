codeunit 50100 MyCodeunit
{
    TableNo = MyTable;

    trigger OnRun()
    begin
        if FindSet() then
            repeat
                [|Rec.CalcFields(MyFlowField)|];
            until Next() = 0;
        if Rec.FindSet() then
            repeat
                [|CalcFields(MyFlowField)|];
            until Rec.Next() = 0;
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
