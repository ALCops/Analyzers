reportextension 50100 MyReportExtension extends MyReport
{
    requestpage
    {
        trigger OnOpenPage()
        begin
            [|MyRecord.SetRange(MyField, '<>%1', 'test')|];
        end;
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
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }
}
