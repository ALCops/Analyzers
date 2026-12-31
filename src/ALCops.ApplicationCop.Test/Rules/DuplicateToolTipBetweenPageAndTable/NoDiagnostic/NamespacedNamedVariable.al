namespace MyPublisher.MyExtension.MyAppDomain;

page 50100 MyPage
{
    SourceTable = MyPublisher.MyExtension.MyAppDomain.MyTable;

    layout
    {
        area(Content)
        {
            field(MyControl; OtherTable.MyField)
            {
                [|ToolTip = 'MyToolTip';|]
            }
        }
    }

    var
        OtherTable: Record MyPublisher.MyExtension.MyAppDomain.OtherTable;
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

table 50101 OtherTable
{
    fields
    {
        field(1; MyField; Code[20])
        {
            ToolTip = 'MyOtherToolTip';
        }
    }
}
