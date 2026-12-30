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
    ObsoleteState = Pending;
    ObsoleteReason = 'Use the new page.';
    ObsoleteTag = '15.0';
}
