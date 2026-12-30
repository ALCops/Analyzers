pageextension 50100 MyPageExtension extends MyPage
{
    actions
    {
        addlast(Processing)
        {
            action([|MyAction|])
            {
                RunObject = page MyTargetPage;
            }
        }
    }
}

page 50100 MyPage
{
    Caption = 'My Page';

    actions
    {
        area(Processing)
        {
        }
    }
}

page 50101 MyTargetPage
{
    Caption = 'My Target Page';
}
