page 50100 MyPage
{
    SourceTable = MyTable;
    SourceTableTemporary = true;

    trigger OnOpenPage()
    begin
        if Rec.FindSet() then
            repeat
                [|Rec.CalcFields(MyFlowField)|];
            until Rec.Next() = 0;
        if FindSet() then
            repeat
                [|CalcFields(MyFlowField)|];
            until Next() = 0;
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
