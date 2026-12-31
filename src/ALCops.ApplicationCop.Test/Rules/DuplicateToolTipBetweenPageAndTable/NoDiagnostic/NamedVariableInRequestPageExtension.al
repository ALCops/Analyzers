reportextension 50101 MyReportExtension extends MyReport
{
    requestpage
    {
        layout
        {
            addlast(Content)
            {
                field(MyControl; MyTableVariable.MyField)
                {
                    [|ToolTip = 'MyToolTip';|]
                }
            }
        }
    }

    var
        MyTableVariable: Record MyTable;
}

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
