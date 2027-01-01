page 50100 MyPage
{
    SourceTable = MyTable;
    SourceTableTemporary = true;
}

pageextension 50100 MyPageExtension extends MyPage
{
    trigger OnOpenPage()
    var
        TempMyTable: Record MyTable temporary;
    begin
        [|TempMyTable.Validate(MyField, 1)|];
        [|TempMyTable.Insert(true)|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
