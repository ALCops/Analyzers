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
                field(MyControl; MyField)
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
