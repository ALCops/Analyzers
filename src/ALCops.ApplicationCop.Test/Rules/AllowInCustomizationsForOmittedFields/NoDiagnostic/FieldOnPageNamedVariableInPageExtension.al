tableextension 50101 MyTableExtension extends MyTable
{
    fields
    {
        field(2; [|MyField|]; Integer) { }
    }
}

pageextension 50101 MyPageExtension extends MyPage
{
    layout
    {
        addlast(Content)
        {
            field(MyControl; MyRecord.MyField) { }
        }
    }

    var
        MyRecord: Record MyTable;
}

table 50100 MyTable { fields { field(1; "Primary Key"; Code[10]) { } } }
page 50100 MyPage { SourceTable = MyTable; }
