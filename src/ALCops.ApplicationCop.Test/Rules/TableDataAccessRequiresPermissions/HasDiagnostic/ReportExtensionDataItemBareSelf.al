reportextension 50001 MyReportExtension extends MyReport
{
    dataset
    {
        modify(MyDataItem)
        {
            trigger OnAfterAfterGetRecord()
            begin
                [|FindFirst();|]
                [|Insert();|]
                [|Modify();|]
                [|Delete();|]
                [|FindFirst;|]
                [|Insert;|]
                [|Modify;|]
                [|Delete;|]
            end;
        }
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

table 50000 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
