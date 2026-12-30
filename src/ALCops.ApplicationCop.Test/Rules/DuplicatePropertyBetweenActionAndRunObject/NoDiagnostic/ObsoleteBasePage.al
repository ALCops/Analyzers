page 50100 MyPage
{
    ObsoleteState = Pending;
    ObsoleteReason = 'Use the new page.';
    ObsoleteTag = '29.0';

    actions
    {
        area(Processing)
        {
            action(OpenCustomerList)
            {
                RunObject = page MyCustomerList;
            }
        }
    }
}

pageextension 50100 MyPageExtension extends MyPage
{
    actions
    {
        modify(OpenCustomerList)
        {
            [|Caption = 'Customers';|]
        }
    }
}

page 50101 MyCustomerList
{
    Caption = 'Customers';
}
