page 50100 MyPage
{
    actions
    {
        area(Reporting)
        {
            action(RunSalesReport)
            {
                [|Caption = 'Sales Statistics';|]
                RunObject = report MySalesReport;
            }
        }
    }
}

report 50100 MySalesReport
{
    Caption = 'Sales Statistics';
    ProcessingOnly = true;
    ObsoleteState = Pending;
    ObsoleteReason = 'Use the new sales statistics report.';
    ObsoleteTag = '29.0';
}
