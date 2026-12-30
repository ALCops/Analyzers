page 50000 MyPage
{
    actions
    {
        area(Processing)
        {
            action(First)
            {
                RunObject = page [|MyObject|];
            }
            action(Second)
            {
                RunObject = codeunit MyObject;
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
