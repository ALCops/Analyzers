reportextension 50101 MyReportExtension extends MyReport
{
    requestpage
    {
        layout
        {
            addlast(Content)
            {
                field(MyControl; MyRecord.MyField) { }
            }
        }
    }

    var
        MyRecord: Record MyTable;
}

report 50100 MyReport
{
    ProcessingOnly = true;

    requestpage
    {
        SourceTable = MyTable;

        layout
        {
            area(Content)
            {
            }
        }
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; "Primary Key"; Code[10]) { }
        field(2; [|MyField|]; Integer) { }
    }
}

page 50100 MyPage { SourceTable = MyTable; }
