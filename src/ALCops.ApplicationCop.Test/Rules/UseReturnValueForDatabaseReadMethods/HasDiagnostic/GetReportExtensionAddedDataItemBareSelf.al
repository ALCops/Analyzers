reportextension 50100 MyReportExt extends MyReport
{
    dataset
    {
        addlast(MyDataItem)
        {
            dataitem(MyAddedDataItem; MyTable)
            {
                trigger OnAfterGetRecord()
                begin
                    [|Get|]();
                    [|FindFirst|];
                end;
            }
        }
    }
}

report 50100 MyReport
{
    ProcessingOnly = true;

    dataset
    {
        dataitem(MyDataItem; MyOtherTable) { }
    }
}

table 50101 MyOtherTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }
}
