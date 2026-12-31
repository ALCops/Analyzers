table 50100 MyTable
{
    fields
    {
        field(1; "Primary Key"; Code[10]) { }
        field(2; [|MyField|]; Integer) { }
    }
}

page 50100 MyPage
{
    SourceTable = MyTable;

    layout
    {
        area(Content)
        {
            field(MyControl; MyRecord.MyField) { }
        }
    }

    var
        MyRecord: Record MyOtherTable;
}

table 50101 MyOtherTable { fields { field(1; "Primary Key"; Code[10]) { } field(2; MyField; Integer) { } } }
