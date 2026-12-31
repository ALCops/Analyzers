page 50100 MyPage
{
    SourceTable = MyTable;

    trigger OnOpenPage()
    begin
        [|this.Rec.FindFirst|];
        if [|this.Rec.IsEmpty|] then
            exit;
        [|this.Rec.Modify|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
