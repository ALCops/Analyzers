pageextension 50101 MyPageExtension extends MyPage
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

    var
        MyTableVariable: Record MyTable;
}

page 50100 MyPage
{
    SourceTable = MyTable;

    layout
    {
        area(Content)
        {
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
