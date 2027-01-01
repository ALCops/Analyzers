reportextension 50101 MyReportExt extends MyReport
{
    [TryFunction]
    procedure TryWork()
    begin
        [|MyDataItem.Insert()|];
    end;
}

report 50100 MyReport
{
    ProcessingOnly = true;

    dataset
    {
        dataitem(MyDataItem; MyTable) { }
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
