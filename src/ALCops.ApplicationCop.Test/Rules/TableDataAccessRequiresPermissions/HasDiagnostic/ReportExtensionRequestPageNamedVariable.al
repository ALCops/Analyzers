reportextension 50001 MyReportExtension extends MyReport
{
    requestpage
    {
        trigger OnOpenPage()
        var
            MyRecord: Record MyTable;
        begin
            [|MyRecord.FindFirst();|]
            [|MyRecord.Insert();|]
            [|MyRecord.Modify();|]
            [|MyRecord.Delete();|]
        end;
    }
}

report 50000 MyReport
{
    ProcessingOnly = true;

    requestpage { }
}

table 50000 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
