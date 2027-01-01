pageextension 50101 MyPageExt extends MyPage
{
    trigger OnOpenPage()
    begin
        if FindSet() then
            repeat
                [|CalcFields(MyFlowField)|];
            until Next() = 0;
    end;
}

page 50100 MyPage
{
    SourceTable = MyTable;
    SourceTableTemporary = true;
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
