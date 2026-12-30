page 50100 MyPage
{
    Caption = 'My Page';

    actions
    {
        area(Processing)
        {
            action([|MyAction|])
            {
                RunObject = page MyTargetPage;
            }
        }
    }
}

page 50101 MyTargetPage
{
    Caption = 'My Target Page';
}
