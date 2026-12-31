page 50100 MyPage
{
    SourceTable = MyTable;

    trigger OnOpenPage()
    begin
        [|Rec.FindFirst|];
        if [|Rec.IsEmpty|] then
            exit;
        [|Rec.Modify|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
