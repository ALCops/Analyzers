page 50100 MyPage
{
    SourceTable = MyTable;

    trigger OnOpenPage()
    begin
        if [|Get|]() then;
        if [|FindFirst|] then;
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }
}
