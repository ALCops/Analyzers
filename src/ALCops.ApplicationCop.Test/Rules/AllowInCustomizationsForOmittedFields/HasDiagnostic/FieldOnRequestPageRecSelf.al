table 50100 MyTable
{
    fields
    {
        field(1; "Primary Key"; Code[10]) { }
        field(2; [|MyField|]; Integer) { }
    }
}

page 50100 MyPage { SourceTable = MyTable; }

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
                field(MyControl; Rec.MyField) { }
            }
        }
    }
}
