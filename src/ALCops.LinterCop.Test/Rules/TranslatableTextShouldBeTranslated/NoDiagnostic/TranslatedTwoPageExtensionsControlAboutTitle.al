pageextension 50100 MyFirstPageExt extends MyPage
{
    layout
    {
        addlast(Content)
        {
            field(MyFirstExtField; Rec.MyField)
            {
                [|AboutTitle = 'About my first extension field'|];
            }
        }
    }
}

pageextension 50101 MySecondPageExt extends MyPage
{
    layout
    {
        addlast(Content)
        {
            field(MySecondExtField; Rec.MyField)
            {
                [|AboutTitle = 'About my second extension field'|];
            }
        }
    }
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
        field(1; MyField; Text[100]) { }
    }
}
