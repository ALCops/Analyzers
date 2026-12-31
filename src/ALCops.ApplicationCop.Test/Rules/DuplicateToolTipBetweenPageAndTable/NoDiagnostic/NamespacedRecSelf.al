namespace MyPublisher.MyExtension.MyAppDomain;

page 50100 MyPage
{
    SourceTable = MyPublisher.MyExtension.MyAppDomain.MyTable;

    layout
    {
        area(Content)
        {
            field(MyControl; Rec.MyField)
            {
                [|ToolTip = 'MyToolTip';|]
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
            ToolTip = 'MyOtherToolTip';
        }
    }
}
