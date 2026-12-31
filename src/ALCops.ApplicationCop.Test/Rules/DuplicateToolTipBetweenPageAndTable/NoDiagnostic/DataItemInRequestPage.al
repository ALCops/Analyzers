report 50100 MyReport
{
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
                field(MyControl; MyDataItem.MyField)
                {
                    [|ToolTip = 'MyToolTip';|]
                }
            }
        }
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Code[20])
        {
            ToolTip = 'MyToolTip';
        }
    }
}
