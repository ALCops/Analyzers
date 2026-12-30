page 50100 MyPage
{
    Caption = 'My Page';

    actions
    {
        area(Processing)
        {
            action([|MyAction|])
            {
                RunObject = report MyTargetReport;
            }
        }
    }
}

report 50100 MyTargetReport
{
    Caption = 'My Target Report';
    ProcessingOnly = true;
}
