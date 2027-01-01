pageextension 50101 MyPageExt extends MyPage
{
    trigger OnOpenPage()
    var
        MyRecord: Record MyTable;
    begin
        if MyRecord.FindSet() then
            repeat
                [|MyRecord.CalcFields(MyFlowField)|];
            until MyRecord.Next() = 0;
    end;
}

page 50100 MyPage
{
    SourceTable = MyTable;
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
