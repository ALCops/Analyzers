reportextension 50101 MyReportExtension extends MyReport
{
    requestpage
    {
        layout
        {
            addlast(Content)
            {
                field([|MyControl|]; MyDataItem.MyField) { }
            }
        }
    }
}

report 50100 MyReport
{
    Caption = 'My Report';
    ProcessingOnly = true;

    dataset
    {
        dataitem(MyDataItem; MyTable)
        {
        }
    }

    requestpage
    {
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
    Caption = 'MyTable';

    fields
    {
        field(1; MyField; Code[20])
        {
            Caption = 'MyTable Field';
        }
    }
}
