page 50100 MyPage
{
    layout
    {
        area(Content)
        {
            field(MyControl; MyTableVariable.MyField)
            {
                [|ToolTip = 'MyToolTip';|]
            }
        }
    }

    var
        MyTableVariable: Record MyTable;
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
