page 50100 MyPage
{
    SourceTable = MyTable;
    SourceTableTemporary = true;

    trigger OnOpenPage()
    begin
        if [|Rec.Count() = 0|] then;
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
    }
}
