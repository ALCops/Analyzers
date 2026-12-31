pageextension 50100 MyPageExtension extends MyPage
{
    trigger OnOpenPage()
    begin
        [|FindFirst|];
        if [|IsEmpty|] then
            exit;
        [|Modify|];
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
        field(1; MyField; Integer) { }
    }
}
