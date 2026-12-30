page 50000 MyPage
{
    actions
    {
        area(Processing)
        {
            action(First)
            {
                RunObject = codeunit [|MyObject|];
            }
            action(Second)
            {
                RunObject = page MyObject;
            }
        }
    }
}

page 50001 MyObject
{
}

codeunit 50000 myobject
{
}
