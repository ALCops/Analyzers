page 50100 MyPage
{
    Caption = 'My Page';

    actions
    {
        area(Processing)
        {
            action([|MyAction|])
            {
                RunObject = codeunit MyCodeunit;
            }
        }
    }
}

codeunit 50100 MyCodeunit
{
}
