reportextension 50101 MyReportExtension extends MyReport
{
    dataset
    {
        addlast(MyDataItem)
        {
            dataitem(MyAddedDataItem; OtherTable)
            {
            }
        }
    }

    requestpage
    {
        layout
        {
            addlast(Content)
            {
                field([|MyControl|]; MyAddedDataItem.OtherField) { }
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

table 50101 OtherTable
{
    Caption = 'OtherTable';

    fields
    {
        field(1; OtherField; Code[20])
        {
            Caption = 'OtherTable Field';
        }
    }
}
