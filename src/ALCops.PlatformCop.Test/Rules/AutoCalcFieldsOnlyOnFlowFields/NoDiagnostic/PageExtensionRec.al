page 50100 MyPage
{
    SourceTable = MyTable;
}

pageextension 50100 MyPageExt extends MyPage
{
    trigger OnOpenPage()
    begin
        Rec.SetAutoCalcFields([|MyFlowField|], [|MyBlobField|]);
        Rec.SetAutoCalcFields([|Rec.MyFlowField|], [|Rec.MyBlobField|]);
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
        field(2; MyFlowField; Integer)
        {
            FieldClass = FlowField;
        }
        field(3; MyBlobField; Blob) { }
    }
}
