page 50100 MyPage
{
    SourceTable = MyTable;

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
        OtherTable: Record OtherTable;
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

table 50101 OtherTable
{
    fields
    {
        field(1; MyField; Code[20])
        {
            ToolTip = 'MyToolTip';
        }
    }
}
