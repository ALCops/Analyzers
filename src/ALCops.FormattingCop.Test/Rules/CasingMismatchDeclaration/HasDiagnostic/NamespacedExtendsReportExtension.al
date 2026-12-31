namespace MyNs;

table 50000 MyTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }
}

report 50000 MyReport
{
    ProcessingOnly = true;

    dataset
    {
        dataitem(MyDataItem; MyTable) { }
    }
}

reportextension 50000 MyReportExt extends [|myns|].MyReport
{
}
