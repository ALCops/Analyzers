page 50100 MyPage
{
    layout
    {
        area(Content)
        {
            group(MyGroup)
            {
                field(MyField; MyVariable) { }
            }
        }
    }

    actions
    {
        area(Processing)
        {
            action(MyAction) { }
        }
    }

    var
        MyVariable: Integer;
}

pageextension 50100 MyPageExtension extends MyPage
{
    layout
    {
        modify([|myfield|])
        {
            Visible = false;
        }
        addafter([|MYFIELD|])
        {
            group(MyOtherGroup) { }
        }
        movefirst([|mygroup|]; MyField)
    }

    actions
    {
        modify([|myaction|])
        {
            Visible = false;
        }
    }
}
