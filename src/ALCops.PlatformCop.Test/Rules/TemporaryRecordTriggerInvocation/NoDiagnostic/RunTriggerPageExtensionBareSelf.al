page 50100 MyPage
{
    SourceTable = MyTable;
    SourceTableTemporary = true;
}

pageextension 50100 MyPageExtension extends MyPage
{
    trigger OnOpenPage()
    begin
        [|Validate(MyField, 1)|];
        [|Insert(true)|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
